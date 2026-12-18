using System;
using System.Collections.Generic;
using System.Linq;

namespace OtakuJetSet.Game
{
    public enum ShowPhase
    {
        Opening, InTheRed, UpperBracketOrder, UpperBracket, LowerBracket, NextConvention,
        ChoosingOrder, ChoosingLanguages, GrandFinal, Finished
    }

    public sealed class ShowSetup
    {
        public IList<Contestant> Contestants;
        public QuestionSet Questions;
        public int ShowMinutes = Rules.LongestShowMinutes;
        public string ThirdLanguage = "Third language";
        public string NextConvention = "";
        /// <summary>The order choices A, B and C: each holds the numbers 1 to 9 once.</summary>
        public IList<int[]> Orders = DefaultOrders();
        public bool LockQuestionValue = true;
        public bool ShowTopicNames;
        /// <summary>A rehearsal saves nothing: no appearances, no results, no progress.</summary>
        public bool IsRehearsal;
        /// <summary>The past appearances were entered while the history could not be read.</summary>
        public bool CountedBlind;
        public ShowKind Kind;
        /// <summary>The Jet Set Jackpot before this show.</summary>
        public int Jackpot = Rules.StartingJackpot;
        /// <summary>Champions crowned before this show.</summary>
        public int ChampionsCrowned;

        /// <summary>No money is kept in a semifinal of the Tournament of Champions.</summary>
        public bool KeepsMoney { get { return Kind != ShowKind.Semifinal; } }

        public static IList<int[]> DefaultOrders()
        {
            return new List<int[]>
            {
                new[] { 4, 2, 1, 8, 6, 5, 7, 3, 9 },
                new[] { 2, 7, 9, 6, 8, 1, 3, 5, 4 },
                new[] { 3, 8, 5, 6, 4, 2, 9, 1, 7 }
            };
        }

        public static bool IsValidOrder(IEnumerable<int> order)
        {
            return order.OrderBy(n => n).SequenceEqual(Enumerable.Range(1, Rules.FinalTopics));
        }
    }

    /// <summary>One complete show, from the opening to the champion.</summary>
    public sealed partial class GameSession
    {
        /// <summary>The show as it was just before it moved on, so that the operator can go back.</summary>
        private sealed class Moment
        {
            public ShowPhase Phase;
            public Stage Stage;
            public TimeSpan RoundTimeLeft;
            public int[] Order;
            public Contestant UpperWinner, UpperLoser, RedInRoundThree, LowerWinner, LowerLoser;
            public int[] Eliminated, Money, MoneyCorrections;
        }

        private readonly Stack<Moment> past = new Stack<Moment>();
        private readonly SteadyTimeSource steadyTime;
        private readonly PausableTimeSource gameTime;
        private int[] order;
        private TimeSpan? finalTimeOverride;

        public GameSession(ShowSetup setup, ITimeSource time)
        {
            if (setup.Contestants.Count != Rules.Contestants) throw new ArgumentException("The show needs five contestants.");
            if (setup.ShowMinutes < Rules.ShortestShowMinutes || setup.ShowMinutes > Rules.LongestShowMinutes)
                throw new ArgumentException("The show must be 45 to 60 minutes long.");
            if (setup.Orders.Count != 3 || !setup.Orders.All(o => ShowSetup.IsValidOrder(o)))
                throw new ArgumentException("Each order choice needs the numbers 1 to 9 once.");
            if (setup.Questions.Problems().Count > 0) throw new ArgumentException("All 86 question files must be loaded.");
            if (setup.Jackpot < 0 || setup.ChampionsCrowned < 0) throw new ArgumentException("The jackpot and the number of champions cannot be negative.");
            if (setup.Kind != ShowKind.Regular && setup.Contestants.Any(c => c.IsChampion))
                throw new ArgumentException("A tournament show has no defending champion.");
            Setup = setup;
            steadyTime = new SteadyTimeSource(time);
            gameTime = new PausableTimeSource(steadyTime);
            ShowClock = new CountdownClock(steadyTime);
            ShowClock.SetRemaining(TimeSpan.FromMinutes(setup.ShowMinutes));
        }

        public event Action<SoundCue> Cue;
        public event Action<string> Logged;

        public ShowSetup Setup { get; private set; }
        public IList<Contestant> Contestants { get { return Setup.Contestants; } }
        public ShowPhase Phase { get; private set; }
        /// <summary>Counts down the whole panel. Pausing the game does not stop it.</summary>
        public CountdownClock ShowClock { get; private set; }
        /// <summary>The round, bracket final or Grand Final being played, if any.</summary>
        public Stage Stage { get; private set; }
        public InTheRedRound Red { get { return Stage as InTheRedRound; } }
        public BracketFinal Bracket { get { return Stage as BracketFinal; } }
        public GrandFinal Final { get { return Stage as GrandFinal; } }

        public Contestant UpperWinner { get; private set; }
        public Contestant UpperLoser { get; private set; }
        public Contestant RedInRoundThree { get; private set; }
        public Contestant LowerWinner { get; private set; }
        public Contestant LowerLoser { get; private set; }
        public Contestant Winner { get; private set; }
        /// <summary>The Grand Final player who did not win, once the winner is crowned.</summary>
        public Contestant FinalLoser
        {
            get { return Winner == null ? null : Winner == UpperWinner ? LowerWinner : UpperWinner; }
        }

        public bool IsPaused { get { return gameTime.IsPaused; } }
        public void Pause() { gameTime.Pause(); }
        public void Resume() { gameTime.Resume(); }

        public void Update()
        {
            if (Stage != null) Stage.Update();
        }

        private void Enter(ShowPhase phase, Stage stage)
        {
            Phase = phase;
            Stage = stage;
            if (stage == null) return;
            stage.Cue += cue =>
            {
                events++;
                if (Cue != null) Cue(cue);
            };
            stage.Logged += Log;
        }

        private void Log(string message)
        {
            events++;
            if (Logged != null) Logged(message);
        }

        // ---- Going back ----

        private void Remember()
        {
            past.Push(new Moment
            {
                Phase = Phase,
                Stage = Stage,
                RoundTimeLeft = Red == null ? TimeSpan.Zero : Red.RoundClock.Remaining,
                Order = order,
                UpperWinner = UpperWinner,
                UpperLoser = UpperLoser,
                RedInRoundThree = RedInRoundThree,
                LowerWinner = LowerWinner,
                LowerLoser = LowerLoser,
                Eliminated = Contestants.Select(c => c.EliminatedInRound).ToArray(),
                Money = Contestants.Select(c => c.Money).ToArray(),
                MoneyCorrections = Contestants.Select(c => c.MoneyCorrections).ToArray()
            });
        }

        /// <summary>True once anything has happened in the current part that going back would lose.</summary>
        public bool PartHasStarted
        {
            get
            {
                if (Red != null) return Red.QuestionsAsked > 0 || Red.State != RedState.Ready || Red.InTheRed != null;
                if (Bracket != null) return Bracket.QuestionsAsked > 0 || Bracket.Players.Any(p => Bracket.ScoreOf(p) > 0);
                return Final != null && (Final.TopicsPlayed > 0 || Final.State > FinalState.Ready ||
                    Final.Players.Any(p => Final.ScoreOf(p) > 0));
            }
        }

        /// <summary>Not possible after the champion has been crowned, because the result has then been saved.</summary>
        public bool CanGoBack { get { return past.Count > 0 && Phase != ShowPhase.Finished; } }

        /// <summary>The part of the show that GoBack returns to.</summary>
        public string PreviousPart
        {
            get
            {
                if (!CanGoBack) return "";
                Moment moment = past.Peek();
                var round = moment.Stage as InTheRedRound;
                switch (moment.Phase)
                {
                    case ShowPhase.InTheRed: return "the end of round " + round.Number;
                    case ShowPhase.UpperBracketOrder: return "the start of the Upper Bracket Final";
                    case ShowPhase.UpperBracket: return "the end of the Upper Bracket Final";
                    case ShowPhase.LowerBracket: return "the end of the Lower Bracket Final";
                    case ShowPhase.NextConvention: return "the next convention";
                    case ShowPhase.ChoosingOrder: return "the choice of the Grand Final order";
                    default: return "the choice of the sudden death languages";
                }
            }
        }

        /// <summary>
        /// Returns to the end of the previous part. Whatever was played in the current part is lost. Money won
        /// in an abandoned round is taken back; corrections made before that round started are kept.
        /// </summary>
        public bool GoBack()
        {
            if (!CanGoBack) return false;
            string part = PreviousPart;
            bool restoreMoney = Red != null && PartHasStarted; // Play only changes money in these rounds.
            // A replayed final gets its time from the show clock again.
            if (Final != null && (PartHasStarted || Final.ClockStarted)) finalTimeOverride = null;
            Moment moment = past.Pop();
            Phase = moment.Phase;
            Stage = moment.Stage;
            order = moment.Order;
            UpperWinner = moment.UpperWinner;
            UpperLoser = moment.UpperLoser;
            RedInRoundThree = moment.RedInRoundThree;
            LowerWinner = moment.LowerWinner;
            LowerLoser = moment.LowerLoser;
            for (int i = 0; i < Contestants.Count; i++)
            {
                Contestants[i].EliminatedInRound = moment.Eliminated[i];
                if (!restoreMoney) continue;
                Contestants[i].Money = moment.Money[i];
                Contestants[i].MoneyCorrections = moment.MoneyCorrections[i];
            }
            if (Red != null) Red.RoundClock.SetRemaining(moment.RoundTimeLeft);
            Log("Operator went back to " + part + ".");
            return true;
        }

        public bool CanUndo
        {
            get { return (Stage != null && Stage.CanUndo) || (CanGoBack && !PartHasStarted); }
        }

        /// <summary>Takes back the last ruling or choice, or the step into a part that has not started yet.</summary>
        public bool Undo()
        {
            if (Stage != null && Stage.CanUndo) return Stage.Undo();
            return CanUndo && GoBack();
        }

        public void StartShowClock()
        {
            if (!ShowClock.IsRunning) ShowClock.Start(ShowClock.Remaining);
        }

        public bool StartFirstRound()
        {
            if (Phase != ShowPhase.Opening) return false;
            StartShowClock();
            StartRound(1, null);
            return true;
        }

        private void StartRound(int number, Contestant lastController)
        {
            Enter(ShowPhase.InTheRed, new InTheRedRound(number, Contestants, Setup.Questions.RedRound(number),
                lastController, gameTime, Setup.LockQuestionValue, Setup.KeepsMoney));
            Log("Round " + number + ": In the Red.");
        }

        /// <summary>
        /// After rounds 1 and 2 the contestant in the red is eliminated. After round 3 they go to the
        /// Lower Bracket Final and the other two to the Upper. Not allowed while nobody is in the red.
        /// </summary>
        public bool FinishRound()
        {
            InTheRedRound round = Red;
            if (round == null || round.State != RedState.Over || round.InTheRed == null) return false;
            Remember();
            if (round.Number < Rules.RedRounds)
            {
                round.InTheRed.EliminatedInRound = round.Number;
                Log(round.InTheRed.Name + " is eliminated.");
                StartRound(round.Number + 1, round.LastController);
                return true;
            }
            RedInRoundThree = round.InTheRed;
            Enter(ShowPhase.UpperBracketOrder, null);
            return true;
        }

        public IList<Contestant> UpperBracketPlayers
        {
            get { return Contestants.Where(c => c.IsActive && c != RedInRoundThree).ToList(); }
        }

        /// <summary>
        /// The most money goes first; in a tie the challenger goes before the champion. Null means a coin toss,
        /// as always in a semifinal, where no money is kept.
        /// </summary>
        public Contestant UpperBracketFirst
        {
            get
            {
                Contestant a = UpperBracketPlayers[0], b = UpperBracketPlayers[1];
                if (a.Money != b.Money) return a.Money > b.Money ? a : b;
                if (a.IsChampion != b.IsChampion) return a.IsChampion ? b : a;
                return null;
            }
        }

        /// <param name="tossWinner">Only used when the rules call for a coin toss.</param>
        public bool StartUpperBracket(Contestant tossWinner = null)
        {
            if (Phase != ShowPhase.UpperBracketOrder) return false;
            IList<Contestant> players = UpperBracketPlayers;
            Contestant first = UpperBracketFirst ?? tossWinner;
            if (first == null || !players.Contains(first)) return false;
            Remember();
            Enter(ShowPhase.UpperBracket, new BracketFinal(true, first, players.First(p => p != first),
                Setup.Questions.Bracket(true), gameTime));
            Log("Upper Bracket Final. " + first.Name + " goes first.");
            return true;
        }

        public bool FinishBracket()
        {
            BracketFinal match = Bracket;
            if (match == null || match.Winner == null) return false;
            Remember();
            if (match.IsUpper)
            {
                UpperWinner = match.Winner;
                UpperLoser = match.Loser;
                Enter(ShowPhase.LowerBracket, new BracketFinal(false, UpperLoser, RedInRoundThree,
                    Setup.Questions.Bracket(false), gameTime));
                Log("Lower Bracket Final. " + UpperLoser.Name + " goes first.");
            }
            else
            {
                LowerWinner = match.Winner;
                LowerLoser = match.Loser;
                Enter(ShowPhase.NextConvention, null);
            }
            return true;
        }

        public bool FinishNextConvention()
        {
            if (Phase != ShowPhase.NextConvention) return false;
            Remember();
            Enter(ShowPhase.ChoosingOrder, null);
            return true;
        }

        /// <summary>A champion knocked out in round 1 or 2 chooses the order; otherwise the Lower Bracket loser does.</summary>
        public Contestant OrderChooser
        {
            get { return Contestants.FirstOrDefault(c => c.IsChampion && !c.IsActive) ?? LowerLoser; }
        }

        public bool ChooseOrder(int index)
        {
            if (Phase != ShowPhase.ChoosingOrder || index < 0 || index >= Setup.Orders.Count) return false;
            Remember();
            order = Setup.Orders[index];
            Log(OrderChooser.Name + " chooses order " + (char)('A' + index) + ".");
            Enter(ShowPhase.ChoosingLanguages, null);
            return true;
        }

        public bool ChooseLanguagePriority(IList<Language> languages)
        {
            if (Phase != ShowPhase.ChoosingLanguages || languages.Distinct().Count() != Rules.Languages) return false;
            Remember();
            Log("Sudden death languages: " + string.Join(", ", languages.Select(NameOf)) + ".");
            Enter(ShowPhase.GrandFinal, new GrandFinal(UpperWinner, LowerWinner, Setup.Questions.FinalTopics(), order,
                languages, Setup.ShowMinutes, gameTime));
            return true;
        }

        /// <summary>How long the Grand Final will get if it starts now.</summary>
        public TimeSpan FinalTime
        {
            get { return finalTimeOverride ?? Rules.FinalTime(Setup.ShowMinutes, ShowClock.Remaining); }
        }

        /// <summary>
        /// True when less of the show is left than the Grand Final clock is set to, so that the final cannot
        /// wait for its first clue any longer. Not while the game is paused.
        /// </summary>
        private bool FinalClockIsDue
        {
            get
            {
                return Final != null && Final.IsWaitingForClock && !IsPaused &&
                    ShowClock.Remaining < (finalTimeOverride ?? Rules.StandardFinalTime(Setup.ShowMinutes));
            }
        }

        /// <summary>Operator override, before the Grand Final clock has started.</summary>
        public void OverrideFinalTime(TimeSpan time)
        {
            finalTimeOverride = time;
            Log("Operator set the Grand Final clock to " + (int)time.TotalSeconds + " seconds.");
        }

        public bool FinishFinal()
        {
            if (Final == null || Final.Winner == null) return false;
            Winner = Final.Winner;
            Enter(ShowPhase.Finished, null);
            return true;
        }

        public IList<ContestantResult> Results()
        {
            return Contestants.Select(c => new ContestantResult(c, c == Winner ? Finish.Won : !c.IsActive ? Finish.OutInTheRed
                : c == LowerLoser ? Finish.LostLowerBracket : Finish.LostGrandFinal, Setup.Kind, Setup.Jackpot)).ToList();
        }

        // ---- The Jet Set Jackpot ----

        /// <summary>The jackpot no longer grows once the champions for the tournament have been crowned.</summary>
        public bool JackpotIsFrozen
        {
            get { return Setup.Kind != ShowKind.Regular || Setup.ChampionsCrowned >= Rules.ChampionsBeforeTournament; }
        }

        /// <summary>The jackpot after this show: the money of the Grand Final loser of a regular show is added.</summary>
        public int JackpotAfter
        {
            get { return Setup.Jackpot + (JackpotIsFrozen || FinalLoser == null ? 0 : FinalLoser.Money); }
        }

        /// <summary>Champions crowned after this show. A champion who wins again is not counted again.</summary>
        public int ChampionsAfter
        {
            get { return Setup.ChampionsCrowned + (Setup.Kind == ShowKind.Regular && Winner != null && !Winner.IsChampion ? 1 : 0); }
        }

        /// <summary>What the finished show means for the jackpot, for the host and the results file.</summary>
        public IList<string> JackpotNotes()
        {
            var notes = new List<string>();
            if (Winner == null) return notes;
            if (Setup.Kind == ShowKind.Semifinal) return notes;
            if (Setup.Kind == ShowKind.Championship)
            {
                notes.Add("The Jet Set Jackpot of " + Rules.Yen(Setup.Jackpot) + " goes to " + Winner.Name + ".");
                return notes;
            }
            if (JackpotIsFrozen) notes.Add("The Jet Set Jackpot is frozen at " + Rules.Yen(Setup.Jackpot) + ".");
            else
                notes.Add(Rules.Yen(FinalLoser.Money) + " from " + FinalLoser.Name + " goes into the Jet Set Jackpot: now " +
                    Rules.Yen(JackpotAfter) + ".");
            notes.Add(ChampionsAfter > Rules.ChampionsBeforeTournament ? ChampionsAfter + " champions crowned."
                : ChampionsAfter + " of " + Rules.ChampionsBeforeTournament + " champions crowned.");
            if (ChampionsAfter >= Rules.ChampionsBeforeTournament && Setup.ChampionsCrowned < Rules.ChampionsBeforeTournament)
                notes.Add("The Jet Set Jackpot is now frozen, and the semifinals take place.");
            return notes;
        }

        public string NameOf(Language language)
        {
            return language == Language.Third ? Setup.ThirdLanguage : language.ToString();
        }

        /// <summary>Operator override.</summary>
        public bool OverrideMoney(Contestant contestant, int money)
        {
            if (money < 0 || !Contestants.Contains(contestant) || !Setup.KeepsMoney) return false;
            if (contestant.Money == money) return true;
            Log("Operator changed " + contestant.Name + " from " + Rules.Yen(contestant.Money) + " to " + Rules.Yen(money) + ".");
            contestant.Money = money;
            contestant.MoneyCorrections++;
            if (past.Count > 0 && !PartHasStarted)
            {
                // Going back must not lose this.
                int index = IndexOf(contestant);
                past.Peek().Money[index] = money;
                past.Peek().MoneyCorrections[index] = contestant.MoneyCorrections;
            }
            return true;
        }
    }
}

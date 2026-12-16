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
    public sealed class GameSession
    {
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
            Setup = setup;
            gameTime = new PausableTimeSource(time);
            ShowClock = new CountdownClock(time);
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
            stage.Cue += cue => { if (Cue != null) Cue(cue); };
            stage.Logged += Log;
        }

        private void Log(string message)
        {
            if (Logged != null) Logged(message);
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
                lastController, gameTime, Setup.LockQuestionValue));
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

        /// <summary>The most money goes first; in a tie the challenger goes before the champion. Null means a coin toss.</summary>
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
            Enter(ShowPhase.UpperBracket, new BracketFinal(true, first, players.First(p => p != first),
                Setup.Questions.Bracket(true), gameTime));
            Log("Upper Bracket Final. " + first.Name + " goes first.");
            return true;
        }

        public bool FinishBracket()
        {
            BracketFinal match = Bracket;
            if (match == null || match.Winner == null) return false;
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
            order = Setup.Orders[index];
            Log(OrderChooser.Name + " chooses order " + (char)('A' + index) + ".");
            Enter(ShowPhase.ChoosingLanguages, null);
            return true;
        }

        public bool ChooseLanguagePriority(IList<Language> languages)
        {
            if (Phase != ShowPhase.ChoosingLanguages || languages.Distinct().Count() != Rules.Languages) return false;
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
            return Contestants.Select(c => new ContestantResult(c, c == Winner)).ToList();
        }

        public string NameOf(Language language)
        {
            return language == Language.Third ? Setup.ThirdLanguage : language.ToString();
        }

        /// <summary>Operator override.</summary>
        public bool OverrideMoney(Contestant contestant, int money)
        {
            if (money < 0 || !Contestants.Contains(contestant)) return false;
            if (contestant.Money == money) return true;
            Log("Operator changed " + contestant.Name + " from " + Rules.Yen(contestant.Money) + " to " + Rules.Yen(money) + ".");
            contestant.Money = money;
            return true;
        }
    }
}

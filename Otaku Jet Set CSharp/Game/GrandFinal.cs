using System;
using System.Collections.Generic;
using System.Linq;

namespace OtakuJetSet.Game
{
    public enum FinalState
    {
        ChoosingFirst, Ready, ReadingClue, Guessing, ChoosingLanguage, Reading, Answering, Revealed,
        ChoosingSuddenDeathPlayer, Won
    }

    public enum Language { English, Japanese, Third }

    /// <summary>One numbered box of the Grand Final: a clue, a topic and its question in three languages.</summary>
    public sealed class FinalTopic
    {
        private readonly IList<Question> questions;

        public FinalTopic(int number, IList<Question> questions)
        {
            Number = number;
            this.questions = questions;
            Name = questions[(int)Language.English].Topic;
            Clue = questions.Select(q => q.Clue).First(c => c.Length > 0);
        }

        public int Number { get; private set; }
        public string Name { get; private set; }
        public string Clue { get; private set; }
        public Question In(Language language) { return questions[(int)language]; }
    }

    /// <summary>The Nine Topics.</summary>
    public sealed class GrandFinal : Stage
    {
        private readonly IList<FinalTopic> topics;
        private readonly IList<int> order;
        private readonly IList<Language> suddenDeathLanguages;
        private readonly bool shortShow;
        private readonly Contestant[] players;
        private readonly int[] scores = new int[2];
        private readonly int[] languageUses = new int[Rules.Languages];
        private readonly HashSet<int> opened = new HashSet<int>();
        private bool missedGuessInFirstThree;
        private bool suddenDeathAnswered;
        /// <summary>The question an operator override cut short, so that a second correction can return to it.</summary>
        private FinalState? interrupted;

        public GrandFinal(Contestant upperWinner, Contestant lowerWinner, IList<FinalTopic> topics, IList<int> order,
            IList<Language> suddenDeathLanguages, int showMinutes, ITimeSource time) : base(time)
        {
            players = new[] { upperWinner, lowerWinner };
            this.topics = topics;
            this.order = order;
            this.suddenDeathLanguages = suddenDeathLanguages;
            shortShow = Rules.IsShortShow(showMinutes);
            PointsToWin = Rules.FinalPointsToWin(showMinutes);
            FinalClock = new CountdownClock(time);
            FinalClock.SetRemaining(Rules.StandardFinalTime(showMinutes));
        }

        public FinalState State { get; private set; }
        public CountdownClock FinalClock { get; private set; }
        public bool ClockStarted { get { return FinalClock.IsRunning; } }
        /// <summary>True before the first clue, while the clock has not been started.</summary>
        public bool IsWaitingForClock
        {
            get { return !ClockStarted && (State == FinalState.ChoosingFirst || State == FinalState.Ready); }
        }
        public int PointsToWin { get; private set; }
        public IList<Contestant> Players { get { return Array.AsReadOnly(players); } }
        public Contestant UpperWinner { get { return players[0]; } }
        public bool WhistleBlown { get; private set; }
        public bool IsSuddenDeath { get; private set; }
        /// <summary>The contestant guessing the number and answering the question.</summary>
        public Contestant Controller { get; private set; }
        public Contestant LanguageChooser { get; private set; }
        public FinalTopic Topic { get; private set; }
        public int? GuessedNumber { get; private set; }
        public bool GuessWasCorrect { get; private set; }
        public Language? QuestionLanguage { get; private set; }
        public Contestant Winner { get; private set; }
        public int TopicsPlayed { get; private set; }
        public bool OutOfTopics { get { return TopicsPlayed >= order.Count; } }

        public int ScoreOf(Contestant contestant) { return scores[Array.IndexOf(players, contestant)]; }
        public Contestant OpponentOf(Contestant contestant) { return contestant == players[0] ? players[1] : players[0]; }
        public int UsesOf(Language language) { return languageUses[(int)language]; }
        public bool IsOpened(int number) { return opened.Contains(number); }
        public FinalTopic TopicAt(int number) { return topics[number - 1]; }

        /// <summary>
        /// Each language may be used three times. In the short format the first three questions must use
        /// three different languages, unless a contestant has missed a number guess by then.
        /// </summary>
        public bool CanChoose(Language language)
        {
            if (UsesOf(language) >= Rules.MaximumUsesPerLanguage) return false;
            bool mustDiffer = shortShow && TopicsPlayed <= Rules.Languages && !missedGuessInFirstThree;
            return !mustDiffer || UsesOf(language) == 0;
        }

        public override void Update()
        {
            if (State == FinalState.Won) return;
            if (!WhistleBlown && FinalClock.HasExpired)
            {
                WhistleBlown = true;
                Play(SoundCue.SteamWhistle);
                Log("The steam whistle blows.");
            }
            if (State == FinalState.Guessing && TurnClock.HasExpired)
            {
                Play(SoundCue.TimeUp);
                OpenTopic(null);
            }
            else if (State == FinalState.Answering && TurnClock.HasExpired) Rule(null);

            if (State == FinalState.Ready || State == FinalState.Revealed) CheckForEnd();
        }

        /// <summary>The Upper Bracket winner decides who goes first.</summary>
        public bool ChooseFirst(Contestant contestant)
        {
            if (State != FinalState.ChoosingFirst || !players.Contains(contestant)) return false;
            Controller = contestant;
            State = FinalState.Ready;
            RememberForUndo(() =>
            {
                Controller = null;
                IsSuddenDeath = false; // The whistle may have blown before the first clue.
                Winner = null;
                State = FinalState.ChoosingFirst;
            });
            Log(contestant.Name + " will go first in the Grand Final.");
            return true;
        }

        /// <summary>Starts the clock before the first clue, because the show is running out of time.</summary>
        public bool StartClock(TimeSpan finalTime)
        {
            if (!IsWaitingForClock) return false;
            FinalClock.Start(finalTime);
            Log("The Grand Final clock starts by itself, because little show time is left.");
            return true;
        }

        /// <summary>Shows the next clue. The first one starts the clock, unless it already runs. From here the question counts as in play.</summary>
        public bool NextClue(TimeSpan finalTime)
        {
            Update();
            if ((State != FinalState.Ready && State != FinalState.Revealed) || OutOfTopics) return false;
            if (!ClockStarted) FinalClock.Start(finalTime);
            if (State == FinalState.Revealed) Controller = OpponentOf(Controller);
            BeginTopic();
            State = FinalState.ReadingClue;
            Log("Clue " + TopicsPlayed + " for " + Controller.Name + ": " + Topic.Clue);
            return true;
        }

        private void BeginTopic()
        {
            ForgetUndo();
            ClearRuling();
            interrupted = null;
            Question = null;
            GuessedNumber = null;
            GuessWasCorrect = false;
            LanguageChooser = null;
            QuestionLanguage = null;
            Topic = TopicAt(order[TopicsPlayed++]);
        }

        public bool Guess(int number)
        {
            Update();
            if (State != FinalState.ReadingClue && State != FinalState.Guessing) return false;
            if (number < 1 || number > topics.Count || IsOpened(number)) return false;
            OpenTopic(number);
            return true;
        }

        private void OpenTopic(int? guess)
        {
            bool missedBefore = missedGuessInFirstThree;
            TurnClock.Stop();
            GuessedNumber = guess;
            GuessWasCorrect = guess == Topic.Number;
            if (!GuessWasCorrect && TopicsPlayed <= Rules.Languages) missedGuessInFirstThree = true;
            LanguageChooser = GuessWasCorrect ? Controller : OpponentOf(Controller);
            opened.Add(Topic.Number);
            State = FinalState.ChoosingLanguage;
            RememberForUndo(() =>
            {
                missedGuessInFirstThree = missedBefore;
                GuessedNumber = null;
                GuessWasCorrect = false;
                LanguageChooser = null;
                opened.Remove(Topic.Number);
                State = FinalState.ReadingClue;
            });
            Log(Controller.Name + (guess.HasValue ? " picks " + guess : " ran out of time") +
                (GuessWasCorrect ? ", correct. " : ", missed (it was " + Topic.Number + "). ") +
                LanguageChooser.Name + " chooses the language.");
        }

        public bool ChooseLanguage(Language language)
        {
            Update();
            if (State != FinalState.ChoosingLanguage || !CanChoose(language)) return false;
            AskIn(language);
            RememberForUndo(() =>
            {
                languageUses[(int)language]--;
                QuestionLanguage = null;
                Question = null;
                State = FinalState.ChoosingLanguage;
            });
            return true;
        }

        private void AskIn(Language language)
        {
            languageUses[(int)language]++;
            QuestionLanguage = language;
            Question = Topic.In(language);
            State = FinalState.Reading;
        }

        /// <summary>Starts the guess clock after a clue, or the answer clock after a question.</summary>
        public bool FinishedReading()
        {
            Update();
            if (State == FinalState.ReadingClue)
            {
                State = FinalState.Guessing;
                TurnClock.Start(Rules.NumberGuessTime);
                return true;
            }
            if (State != FinalState.Reading) return false;
            State = FinalState.Answering;
            TurnClock.Start(Rules.FinalAnswerTime);
            return true;
        }

        public bool Answer(int choice)
        {
            Update();
            if (State != FinalState.Reading && State != FinalState.Answering) return false;
            if (choice < 0 || choice >= Question.Choices.Count) return false;
            Rule(choice);
            return true;
        }

        private void Rule(int? choice)
        {
            TurnClock.Stop();
            interrupted = null;
            SetRuling(choice);
            Contestant scorer = WasCorrect.Value ? Controller : OpponentOf(Controller);
            int index = Array.IndexOf(players, scorer);
            bool suddenDeathBefore = IsSuddenDeath;
            scores[index]++;
            if (IsSuddenDeath) suddenDeathAnswered = true;
            RememberForUndo(() =>
            {
                scores[index]--;
                IsSuddenDeath = suddenDeathBefore;
                suddenDeathAnswered = false;
                Winner = null;
                ClearRuling();
                State = FinalState.Reading;
            });
            Log(Controller.Name + (TimedOut ? " ran out of time" : WasCorrect.Value ? " is correct" : " is incorrect") +
                "; point to " + scorer.Name + ".");
            State = FinalState.Revealed;
            CheckForEnd();
        }

        /// <summary>Only called between questions.</summary>
        private void CheckForEnd()
        {
            Contestant leader = scores[0] == scores[1] ? null : scores[0] > scores[1] ? players[0] : players[1];
            bool pointsReached = Math.Max(scores[0], scores[1]) >= PointsToWin;
            bool timeToStop = WhistleBlown || OutOfTopics || suddenDeathAnswered;

            if (leader != null && (pointsReached || timeToStop)) Win(leader);
            else if (leader == null && (timeToStop || scores[0] == PointsToWin - 1))
            {
                IsSuddenDeath = true;
                State = FinalState.ChoosingSuddenDeathPlayer;
                Log("Tied at " + scores[0] + "-" + scores[1] + ". Sudden death.");
            }
        }

        /// <summary>Ends the final by an override rather than by a ruling.</summary>
        private void WinByOverride(Contestant contestant)
        {
            if (State != FinalState.Won && State != FinalState.Revealed && State != FinalState.ChoosingSuddenDeathPlayer)
                interrupted = State == FinalState.Guessing ? FinalState.ReadingClue
                    : State == FinalState.Answering ? FinalState.Reading : State;
            Win(contestant);
        }

        private void Reopen()
        {
            Winner = null;
            State = interrupted ?? (TopicsPlayed > 0 ? FinalState.Revealed : FinalState.Ready);
            interrupted = null;
        }

        /// <summary>After a correction, sudden death only continues if the rules still call for it.</summary>
        private void RecheckSuddenDeath()
        {
            suddenDeathAnswered = false;
            IsSuddenDeath = IsSuddenDeath && scores[0] == scores[1] &&
                (WhistleBlown || OutOfTopics || scores[0] == PointsToWin - 1);
        }

        private void Win(Contestant contestant)
        {
            TurnClock.Stop();
            Winner = contestant;
            State = FinalState.Won;
            Log(contestant.Name + " wins the Grand Final " + ScoreOf(contestant) + "-" + ScoreOf(OpponentOf(contestant)) + ".");
        }

        /// <summary>The first language in the chosen priority that can still be used.</summary>
        public Language SuddenDeathLanguage
        {
            get { return suddenDeathLanguages.First(l => UsesOf(l) < Rules.MaximumUsesPerLanguage); }
        }

        /// <summary>The Upper Bracket winner decides who answers the sudden death question.</summary>
        public bool ChooseSuddenDeathPlayer(Contestant contestant)
        {
            Update();
            if (State != FinalState.ChoosingSuddenDeathPlayer || OutOfTopics || !players.Contains(contestant)) return false;
            Contestant previousController = Controller;
            Controller = contestant;
            suddenDeathAnswered = false;
            BeginTopic();
            opened.Add(Topic.Number);
            Language language = SuddenDeathLanguage;
            AskIn(language);
            RememberForUndo(() =>
            {
                languageUses[(int)language]--;
                opened.Remove(Topic.Number);
                TopicsPlayed--;
                Controller = previousController;
                QuestionLanguage = null;
                Topic = null;
                Question = null;
                State = FinalState.ChoosingSuddenDeathPlayer;
            });
            Log(contestant.Name + " answers the sudden death question.");
            return true;
        }

        /// <summary>Operator override. Ends or reopens the final to fit the corrected score.</summary>
        public bool OverrideScores(int upperWinnerScore, int lowerWinnerScore)
        {
            if (upperWinnerScore < 0 || lowerWinnerScore < 0 || upperWinnerScore > PointsToWin ||
                lowerWinnerScore > PointsToWin || (upperWinnerScore == PointsToWin && lowerWinnerScore == PointsToWin)) return false;
            if (scores[0] == upperWinnerScore && scores[1] == lowerWinnerScore) return true;
            scores[0] = upperWinnerScore;
            scores[1] = lowerWinnerScore;
            ForgetUndo();
            Log("Operator set the score to " + upperWinnerScore + "-" + lowerWinnerScore + ".");

            if (Math.Max(upperWinnerScore, lowerWinnerScore) >= PointsToWin)
            {
                WinByOverride(upperWinnerScore > lowerWinnerScore ? players[0] : players[1]);
                return true;
            }
            if (State == FinalState.Won || State == FinalState.ChoosingSuddenDeathPlayer) Reopen();
            RecheckSuddenDeath();
            Update();
            return true;
        }

        /// <summary>Operator override. Giving time back after the whistle lets the final go on.</summary>
        public void OverrideClock(TimeSpan remaining)
        {
            FinalClock.SetRemaining(remaining);
            Log("Operator set the Grand Final clock to " + (int)remaining.TotalSeconds + " seconds.");
            if (!WhistleBlown || remaining <= TimeSpan.Zero) return;
            bool wasSuddenDeath = IsSuddenDeath;
            WhistleBlown = false;
            bool wonOnPoints = State == FinalState.Won && Math.Max(scores[0], scores[1]) >= PointsToWin;
            if (State == FinalState.ChoosingSuddenDeathPlayer || (State == FinalState.Won && !wonOnPoints))
            {
                ForgetUndo();
                Reopen();
            }
            RecheckSuddenDeath();
            // Taking back the choice of a sudden death player would force a sudden death that is no longer due.
            if (wasSuddenDeath && !IsSuddenDeath && State != FinalState.Won) ForgetUndo();
            Update();
        }

        /// <summary>Operator override for anything the rules cannot settle.</summary>
        public bool DeclareWinner(Contestant contestant)
        {
            if (!players.Contains(contestant)) return false;
            Contestant previousWinner = Winner;
            FinalState previousState = State;
            FinalState? previouslyInterrupted = interrupted;
            Log("Operator declared the winner.");
            WinByOverride(contestant);
            bool wasWon = previousState == FinalState.Won;
            FinalState restored = wasWon ? previousState : interrupted ?? previousState;
            RememberForUndo(() =>
            {
                Winner = previousWinner;
                State = restored;
                interrupted = wasWon ? previouslyInterrupted : null;
            });
            return true;
        }
    }
}

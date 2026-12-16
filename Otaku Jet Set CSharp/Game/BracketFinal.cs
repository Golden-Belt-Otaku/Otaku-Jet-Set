using System;
using System.Collections.Generic;

namespace OtakuJetSet.Game
{
    public enum BracketState { Ready, Deciding, Reading, Answering, Revealed, Won }

    /// <summary>Play or Pass: the Upper and Lower Bracket Finals.</summary>
    public sealed class BracketFinal : Stage
    {
        private readonly IList<Question> questions;
        private readonly Contestant[] players;
        private readonly int[] scores = new int[2];
        /// <summary>The question an operator override cut short, so that a second correction can return to it.</summary>
        private BracketState? interrupted;

        /// <param name="first">Takes the first question; control then alternates.</param>
        public BracketFinal(bool isUpper, Contestant first, Contestant second, IList<Question> questions, ITimeSource time)
            : base(time)
        {
            IsUpper = isUpper;
            players = new[] { first, second };
            this.questions = questions;
        }

        public bool IsUpper { get; private set; }
        public BracketState State { get; private set; }
        public IList<Contestant> Players { get { return Array.AsReadOnly(players); } }
        public int QuestionsAsked { get; private set; }
        public Contestant Controller { get { return players[Math.Max(0, QuestionsAsked - 1) % 2]; } }
        public Contestant NextController { get { return players[QuestionsAsked % 2]; } }
        public Contestant Answerer { get; private set; }
        public Contestant Winner { get; private set; }
        public Contestant Loser { get { return Winner == null ? null : OpponentOf(Winner); } }
        /// <summary>Only possible after an override has lowered the scores.</summary>
        public bool OutOfQuestions { get { return State == BracketState.Revealed && QuestionsAsked >= questions.Count; } }

        public int ScoreOf(Contestant contestant) { return scores[Array.IndexOf(players, contestant)]; }
        public Contestant OpponentOf(Contestant contestant) { return contestant == players[0] ? players[1] : players[0]; }

        public override void Update()
        {
            if (State == BracketState.Answering && TurnClock.HasExpired) Rule(null);
        }

        public bool NextQuestion()
        {
            Update();
            if (State != BracketState.Ready && State != BracketState.Revealed) return false;
            if (QuestionsAsked >= questions.Count) return false;
            ForgetUndo();
            ClearRuling();
            interrupted = null;
            Answerer = null;
            Question = questions[QuestionsAsked++];
            State = BracketState.Deciding;
            Log("Question " + QuestionsAsked + " offered to " + Controller.Name + ".");
            return true;
        }

        public bool PlayQuestion() { return Decide(Controller); }
        public bool PassQuestion() { return Decide(OpponentOf(Controller)); }

        private bool Decide(Contestant answerer)
        {
            if (State != BracketState.Deciding) return false;
            RememberForUndo(() => { Answerer = null; State = BracketState.Deciding; });
            Answerer = answerer;
            State = BracketState.Reading;
            Log(Controller.Name + (answerer == Controller ? " plays." : " passes to " + answerer.Name + "."));
            return true;
        }

        public bool FinishedReading()
        {
            if (State != BracketState.Reading) return false;
            State = BracketState.Answering;
            TurnClock.Start(Rules.BracketAnswerTime);
            return true;
        }

        public bool Answer(int choice)
        {
            Update();
            if (State != BracketState.Reading && State != BracketState.Answering) return false;
            if (choice < 0 || choice >= Question.Choices.Count) return false;
            Rule(choice);
            return true;
        }

        private void Rule(int? choice)
        {
            TurnClock.Stop();
            interrupted = null;
            SetRuling(choice);
            Contestant scorer = WasCorrect.Value ? Answerer : OpponentOf(Answerer);
            int index = Array.IndexOf(players, scorer);
            scores[index]++;
            RememberForUndo(() =>
            {
                scores[index]--;
                Winner = null;
                ClearRuling();
                State = BracketState.Reading;
            });
            Log(Answerer.Name + (TimedOut ? " ran out of time" : WasCorrect.Value ? " is correct" : " is incorrect") +
                "; point to " + scorer.Name + ".");
            State = BracketState.Revealed;
            CheckForWinner();
        }

        private void CheckForWinner()
        {
            Winner = scores[0] >= Rules.BracketPointsToWin ? players[0]
                : scores[1] >= Rules.BracketPointsToWin ? players[1] : null;
            if (Winner != null)
            {
                TurnClock.Stop();
                State = BracketState.Won;
                Log(Winner.Name + " wins the " + (IsUpper ? "Upper" : "Lower") + " Bracket Final.");
            }
            else if (State == BracketState.Won)
            {
                State = interrupted ?? BracketState.Revealed;
                interrupted = null;
            }
        }

        /// <summary>Operator override. Ends or reopens the match to fit the corrected score.</summary>
        public bool OverrideScores(int first, int second)
        {
            int limit = Rules.BracketPointsToWin;
            if (first < 0 || second < 0 || first > limit || second > limit || (first == limit && second == limit)) return false;
            if (scores[0] == first && scores[1] == second) return true;
            scores[0] = first;
            scores[1] = second;
            ForgetUndo();
            if (State != BracketState.Won && State != BracketState.Revealed)
                interrupted = State == BracketState.Answering ? BracketState.Reading : State;
            Log("Operator set the score to " + first + "-" + second + ".");
            CheckForWinner();
            return true;
        }
    }
}

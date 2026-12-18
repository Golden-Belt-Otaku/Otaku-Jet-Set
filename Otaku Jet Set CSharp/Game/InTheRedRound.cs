using System;
using System.Collections.Generic;
using System.Linq;

namespace OtakuJetSet.Game
{
    public enum RedState { Ready, Deciding, Reading, Answering, Revealed, Over }

    public sealed class InTheRedRound : Stage
    {
        private readonly IList<Contestant> podiums;
        private readonly IList<Question> questions;
        private readonly bool lockValue;
        private readonly bool keepsMoney;
        /// <summary>What the question was worth when it was first ruled on, so that a correction pays the same.</summary>
        private int? ruledValue;

        /// <param name="podiums">All five contestants in podium order.</param>
        /// <param name="lastController">Play continues after this contestant; null starts at podium 1.</param>
        /// <param name="lockValue">True: a question is worth what the host announced. False: what the clock says when it is answered.</param>
        /// <param name="keepsMoney">False in a semifinal of the Tournament of Champions: the questions have no value.</param>
        public InTheRedRound(int number, IList<Contestant> podiums, IList<Question> questions,
            Contestant lastController, ITimeSource time, bool lockValue = true, bool keepsMoney = true) : base(time)
        {
            this.keepsMoney = keepsMoney;
            Number = number;
            this.podiums = podiums;
            this.questions = questions;
            this.lockValue = lockValue;
            LastController = lastController;
            RoundClock = new CountdownClock(time);
            RoundClock.SetRemaining(Rules.RedRoundTime);
        }

        public int Number { get; private set; }
        public RedState State { get; private set; }
        public CountdownClock RoundClock { get; private set; }
        public int QuestionsAsked { get; private set; }
        public int QuestionsLeft { get { return questions.Count - QuestionsAsked; } }
        /// <summary>The question that the next announcement offers, so that the host can name its topic first.</summary>
        public Question NextQuestion { get { return QuestionsLeft > 0 ? questions[QuestionsAsked] : null; } }
        /// <summary>The contestant who was offered the question.</summary>
        public Contestant Controller { get; private set; }
        /// <summary>The contestant who has to answer it.</summary>
        public Contestant Answerer { get; private set; }
        public bool WasPassed { get { return Answerer != null && Answerer != Controller; } }
        public bool ForcedToPlay { get; private set; }
        public Contestant InTheRed { get; private set; }
        public Contestant LastController { get; private set; }
        public int AnnouncedValue { get; private set; }
        /// <summary>False when the questions have no value.</summary>
        public bool KeepsMoney { get { return keepsMoney; } }

        public int CurrentValue
        {
            get { return keepsMoney ? Rules.QuestionValue(Number, Rules.RedRoundTime - RoundClock.Remaining) : 0; }
        }

        public int ValueAtStake { get { return ruledValue ?? (lockValue ? AnnouncedValue : CurrentValue); } }

        public IEnumerable<Contestant> PassTargets
        {
            get { return podiums.Where(c => c.IsActive && c != Controller); }
        }

        /// <summary>The next contestant in podium order, skipping whoever is in the red.</summary>
        public Contestant NextController
        {
            get
            {
                int start = LastController == null ? 0 : podiums.IndexOf(LastController) + 1;
                for (int i = 0; i < podiums.Count; i++)
                {
                    Contestant candidate = podiums[(start + i) % podiums.Count];
                    if (candidate.IsActive && candidate != InTheRed) return candidate;
                }
                throw new InvalidOperationException("No contestant can be offered a question.");
            }
        }

        public override void Update()
        {
            if (State == RedState.Deciding && TurnClock.HasExpired)
            {
                Play(SoundCue.TimeUp);
                Decide(Controller, true);
            }
            else if (State == RedState.Answering && TurnClock.HasExpired) Rule(null);

            bool betweenQuestions = State == RedState.Ready || State == RedState.Revealed;
            if (betweenQuestions && (RoundClock.HasExpired || QuestionsLeft == 0))
            {
                State = RedState.Over;
                Play(SoundCue.RoundOver);
                Log("Round " + Number + " is over. In the red: " + (InTheRed == null ? "nobody" : InTheRed.Name) + ".");
            }
        }

        /// <summary>Announces the value and the topic. From here the question counts as started, even if the round clock runs out.</summary>
        public bool Announce()
        {
            Update();
            if (State != RedState.Ready && State != RedState.Revealed) return false;
            if (!RoundClock.IsRunning) RoundClock.Start(RoundClock.Remaining);
            ForgetUndo();
            ClearRuling();
            Controller = NextController;
            LastController = Controller;
            Answerer = null;
            ForcedToPlay = false;
            ruledValue = null;
            Question = questions[QuestionsAsked++];
            AnnouncedValue = CurrentValue;
            State = RedState.Deciding;
            TurnClock.Start(Rules.PlayOrPassTime);
            Log("Question " + QuestionsAsked + (keepsMoney ? " for " + Rules.Yen(AnnouncedValue) : "") + " offered to " + Controller.Name + ".");
            return true;
        }

        public bool PlayQuestion()
        {
            Update();
            if (State != RedState.Deciding) return false;
            Decide(Controller, false);
            return true;
        }

        public bool PassTo(Contestant opponent)
        {
            Update();
            if (State != RedState.Deciding || !PassTargets.Contains(opponent)) return false;
            Decide(opponent, false);
            return true;
        }

        private void Decide(Contestant answerer, bool forced)
        {
            RememberForUndo(() =>
            {
                Answerer = null;
                ForcedToPlay = false;
                ruledValue = null;
                State = RedState.Deciding;
            });
            TurnClock.Stop();
            Answerer = answerer;
            ForcedToPlay = forced;
            State = RedState.Reading;
            Log(answerer != Controller ? Controller.Name + " passes to " + answerer.Name + "."
                : Controller.Name + (forced ? " ran out of time and must play." : " plays."));
        }

        public bool FinishedReading()
        {
            Update();
            if (State != RedState.Reading) return false;
            State = RedState.Answering;
            TurnClock.Start(Rules.RedAnswerTime);
            return true;
        }

        public bool Answer(int choice)
        {
            Update();
            if (State != RedState.Reading && State != RedState.Answering) return false;
            if (choice < 0 || choice >= Question.Choices.Count) return false;
            Rule(choice);
            Update();
            return true;
        }

        private void Rule(int? choice)
        {
            Contestant answerer = Answerer;
            Contestant previousRed = InTheRed;
            int award = 0;
            int corrections = answerer.MoneyCorrections;
            ruledValue = ValueAtStake;
            TurnClock.Stop();
            SetRuling(choice);

            if (WasCorrect.Value)
            {
                award = ValueAtStake;
                answerer.Money += award;
                if (WasPassed) InTheRed = Controller;
            }
            else InTheRed = answerer;

            Contestant newRed = InTheRed;
            RememberForUndo(() =>
            {
                // Keep the corrections the operator made after the ruling.
                if (answerer.MoneyCorrections == corrections) answerer.Money -= award;
                else if (award > 0) Log(answerer.Name + " keeps the corrected amount, " + Rules.Yen(answerer.Money) + ".");
                if (InTheRed == newRed) InTheRed = previousRed;
                ClearRuling();
                State = RedState.Reading;
            });
            State = RedState.Revealed;
            Log(answerer.Name + (TimedOut ? " ran out of time." : WasCorrect.Value
                ? " is correct" + (keepsMoney ? " for " + Rules.Yen(award) : "") + "." : " is incorrect.") +
                (InTheRed == null ? "" : " In the red: " + InTheRed.Name + "."));
        }

        /// <summary>The host's choice when a round ends with nobody in the red. Unlike an override, it can be undone.</summary>
        public bool ChooseInTheRed(Contestant contestant)
        {
            Update();
            if (State != RedState.Over || InTheRed != null || contestant == null || !contestant.IsActive) return false;
            InTheRed = contestant;
            RememberForUndo(() => { if (InTheRed == contestant) InTheRed = null; });
            Log(contestant.Name + " is chosen to be in the red.");
            return true;
        }

        /// <summary>Operator override.</summary>
        public bool OverrideInTheRed(Contestant contestant)
        {
            if (contestant != null && !contestant.IsActive) return false;
            if (contestant == InTheRed) return true;
            InTheRed = contestant;
            Log("Operator put " + (contestant == null ? "nobody" : contestant.Name) + " in the red.");
            return true;
        }
    }
}

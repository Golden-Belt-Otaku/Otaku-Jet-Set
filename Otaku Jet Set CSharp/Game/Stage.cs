using System;
using System.Collections.Generic;

namespace OtakuJetSet.Game
{
    public enum SoundCue { TimeUp, Correct, Incorrect, RoundOver, SteamWhistle }

    /// <summary>
    /// One part of the show. Host actions call Update first, so a clock that has already reached
    /// zero always beats a late click. Actions return false when they are not allowed.
    /// </summary>
    public abstract class Stage
    {
        private readonly Stack<Action> undo = new Stack<Action>();

        protected Stage(ITimeSource time) { TurnClock = new CountdownClock(time); }

        public event Action<SoundCue> Cue;
        public event Action<string> Logged;

        /// <summary>The short clock for the decision, guess or answer in progress.</summary>
        public CountdownClock TurnClock { get; private set; }
        public Question Question { get; protected set; }
        public int? ChosenAnswer { get; private set; }
        /// <summary>Null until the answer has been ruled on.</summary>
        public bool? WasCorrect { get; private set; }
        public bool TimedOut { get; private set; }

        public abstract void Update();

        public bool CanUndo { get { return undo.Count > 0; } }

        /// <summary>Takes back the last ruling or choice made on the question in progress.</summary>
        public bool Undo()
        {
            if (!CanUndo) return false;
            TurnClock.Stop();
            undo.Pop()();
            Log("Operator took back the last action.");
            return true;
        }

        protected void RememberForUndo(Action restore) { undo.Push(restore); }
        protected void ForgetUndo() { undo.Clear(); }

        protected void ClearRuling()
        {
            ChosenAnswer = null;
            WasCorrect = null;
            TimedOut = false;
        }

        protected void SetRuling(int? choice)
        {
            ChosenAnswer = choice;
            TimedOut = !choice.HasValue;
            WasCorrect = choice.HasValue && choice.Value == Question.CorrectIndex;
            Play(TimedOut ? SoundCue.TimeUp : WasCorrect.Value ? SoundCue.Correct : SoundCue.Incorrect);
        }

        protected void Play(SoundCue cue)
        {
            Action<SoundCue> handler = Cue;
            if (handler != null) handler(cue);
        }

        protected void Log(string message)
        {
            Action<string> handler = Logged;
            if (handler != null) handler(message);
        }
    }
}

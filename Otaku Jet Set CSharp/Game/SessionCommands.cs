using System;
using System.Linq;

namespace OtakuJetSet.Game
{
    /// <summary>
    /// Everything the host can do, as a name and some numbers. The screens change the game only through
    /// Do and Tick, so a list of these commands and their times is enough to rebuild a show.
    /// </summary>
    public sealed partial class GameSession
    {
        private const string StartFinalClock = "start-final-clock";

        /// <summary>Changes whenever the game reports something. Used to notice that a clock has acted.</summary>
        private int events;

        /// <summary>Raised after each command that did something, with the moment it happened.</summary>
        public event Action<TimeSpan, string> CommandDone;

        /// <summary>Lets the clocks act. Called many times a second.</summary>
        public void Tick()
        {
            steadyTime.Hold();
            try
            {
                TickNow();
                // A command of its own, so that a show that was cut off is rebuilt with the same start.
                if (FinalClockIsDue && Run(StartFinalClock, new int[0])) Report(StartFinalClock);
            }
            finally { steadyTime.Release(); }
        }

        private void TickNow()
        {
            int before = events;
            Update();
            if (events != before) Report("tick");
        }

        /// <summary>Returns false, and changes nothing, when the command is not allowed now.</summary>
        public bool Do(string command, params int[] values)
        {
            steadyTime.Hold();
            try
            {
                TickNow(); // A clock that has already reached zero beats a late click.
                if (command == "tick") return true;
                if (!Run(command, values)) return false;
                Report(string.Join(" ", new[] { command }.Concat(values.Select(v => v.ToString(System.Globalization.CultureInfo.InvariantCulture)))));
                return true;
            }
            finally { steadyTime.Release(); }
        }

        private void Report(string command)
        {
            if (CommandDone != null) CommandDone(steadyTime.Now, command);
        }

        /// <summary>The number that stands for a contestant in a command; -1 for nobody.</summary>
        public int IndexOf(Contestant contestant) { return Contestants.IndexOf(contestant); }

        private Contestant At(int index) { return index < 0 ? null : Contestants[index]; }

        private bool Run(string command, int[] v)
        {
            switch (command)
            {
                case "start-show":
                    if (ShowClock.IsRunning) return false;
                    StartShowClock();
                    return true;
                case "first-round": return StartFirstRound();

                case "announce": return Red != null && Red.Announce();
                case "play": return Red != null ? Red.PlayQuestion() : Bracket != null && Bracket.PlayQuestion();
                case "pass": return Red != null ? Red.PassTo(At(v[0])) : Bracket != null && Bracket.PassQuestion();
                case "finished-reading":
                    return Red != null ? Red.FinishedReading() : Bracket != null ? Bracket.FinishedReading()
                        : Final != null && Final.FinishedReading();
                case "answer":
                    return Red != null ? Red.Answer(v[0]) : Bracket != null ? Bracket.Answer(v[0]) : Final != null && Final.Answer(v[0]);
                case "choose-red": return Red != null && Red.ChooseInTheRed(At(v[0]));
                case "finish-round": return FinishRound();

                case "start-upper": return StartUpperBracket(At(v[0]));
                case "offer": return Bracket != null && Bracket.NextQuestion();
                case "finish-bracket": return FinishBracket();
                case "finish-convention": return FinishNextConvention();
                case "order": return ChooseOrder(v[0]);
                case "languages": return ChooseLanguagePriority(v.Select(l => (Language)l).ToList());

                case "first-player": return Final != null && Final.ChooseFirst(At(v[0]));
                case StartFinalClock: return Final != null && Final.StartClock(FinalTime);
                case "clue": return Final != null && Final.NextClue(FinalTime);
                case "guess": return Final != null && Final.Guess(v[0]);
                case "language": return Final != null && Final.ChooseLanguage((Language)v[0]);
                case "sudden-death-player": return Final != null && Final.ChooseSuddenDeathPlayer(At(v[0]));
                case "crown": return FinishFinal();

                case "undo": return Undo();
                case "go-back": return GoBack();
                case "pause":
                    if (IsPaused) return false;
                    Pause();
                    return true;
                case "resume":
                    if (!IsPaused) return false;
                    Resume();
                    return true;

                case "set-money": return OverrideMoney(At(v[0]), v[1]);
                case "set-red": return Red != null && Red.OverrideInTheRed(At(v[0]));
                case "set-scores":
                    return Bracket != null ? Bracket.OverrideScores(v[0], v[1]) : Final != null && Final.OverrideScores(v[0], v[1]);
                case "set-winner": return Final != null && Final.DeclareWinner(At(v[0]));
                case "set-show-clock":
                    ShowClock.SetRemaining(TimeSpan.FromSeconds(v[0]));
                    return true;
                case "set-main-clock":
                    TimeSpan time = TimeSpan.FromSeconds(v[0]);
                    if (Red != null) Red.RoundClock.SetRemaining(time);
                    else if (Final == null) return false;
                    else if (Final.ClockStarted) Final.OverrideClock(time);
                    else OverrideFinalTime(time);
                    return true;

                default: throw new ArgumentException("Unknown command: " + command);
            }
        }
    }
}

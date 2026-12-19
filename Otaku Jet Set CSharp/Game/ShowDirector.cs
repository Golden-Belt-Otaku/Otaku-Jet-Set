using System;
using System.Collections.Generic;
using System.Linq;

namespace OtakuJetSet.Game
{
    /// <summary>One button the host can press.</summary>
    public sealed class HostAction
    {
        public HostAction(string text, Action run, bool enabled = true, string confirm = null)
        {
            Text = text;
            Run = run;
            Enabled = enabled;
            Confirm = confirm;
        }

        public string Text { get; private set; }
        public Action Run { get; private set; }
        public bool Enabled { get; private set; }
        /// <summary>A question to answer with Yes first, for a step that cannot be taken back.</summary>
        public string Confirm { get; private set; }
    }

    /// <summary>What the host sees at this moment: what to say, the main button, and the choices.</summary>
    public sealed class HostStep
    {
        public string Title = "";
        public string Prompt = "";
        /// <summary>Longer text for the large box, when there is no question in it.</summary>
        public string Details = "";
        public HostAction Main;
        public List<HostAction> Options = new List<HostAction>();
        /// <summary>True while the contestant may answer; the answer buttons are live.</summary>
        public bool CanAnswer;
        /// <summary>True once the answer clock runs. Before that only a mouse click can accept an early answer.</summary>
        public bool AnswerKeysWork;
    }

    /// <summary>Turns the state of the game into the next step for the host. Contains no rules of its own.</summary>
    public sealed class ShowDirector
    {
        private readonly GameSession session;
        private readonly Random random = new Random();

        public ShowDirector(GameSession session) { this.session = session; }

        /// <summary>Raised when the host starts the show, so that the theme can be played.</summary>
        public event Action OpeningStarted;
        /// <summary>Raised when the host ends the finished show, so that the program can close.</summary>
        public event Action EndRequested;

        /// <summary>Starts the show clock and the theme. Does nothing when the clock already runs, as in a resumed show.</summary>
        public void StartShow()
        {
            if (session.Do("start-show") && OpeningStarted != null) OpeningStarted();
        }

        public HostStep CurrentStep()
        {
            switch (session.Phase)
            {
                case ShowPhase.Opening: return Opening();
                case ShowPhase.InTheRed: return InTheRed(session.Red);
                case ShowPhase.UpperBracketOrder: return UpperOrder();
                case ShowPhase.UpperBracket:
                case ShowPhase.LowerBracket: return Bracket(session.Bracket);
                case ShowPhase.NextConvention: return NextConvention();
                case ShowPhase.ChoosingOrder: return ChoosingOrder();
                case ShowPhase.ChoosingLanguages: return ChoosingLanguages();
                case ShowPhase.GrandFinal: return Final(session.Final);
                default: return Finished();
            }
        }

        public bool Answer(int choice)
        {
            return session.Do("answer", choice);
        }

        private HostStep Opening()
        {
            var step = new HostStep { Title = "Opening" };
            if (!session.ShowClock.IsRunning)
            {
                step.Prompt = "Ready. Starting the show plays the theme and starts the " + session.Setup.ShowMinutes + "-minute show clock.";
                step.Main = new HostAction("Start the show", StartShow);
            }
            else
            {
                step.Prompt = "Introduce the contestants.";
                step.Main = new HostAction("Go to round 1", () => session.Do("first-round"));
            }
            return step;
        }

        private HostStep InTheRed(InTheRedRound round)
        {
            var step = new HostStep { Title = "Round " + round.Number + ": In the Red" };
            switch (round.State)
            {
                case RedState.Ready:
                case RedState.Revealed:
                    step.Prompt = (round.State == RedState.Ready
                        ? "The first question starts the 90-second clock. "
                        : RulingText(round, round.Answerer) + RedText(round)) + "Next: " + round.NextController.Name +
                        (round.NextQuestion == null ? "." : ". Say the topic, " + round.NextQuestion.Topic +
                            (round.KeepsMoney ? ", and the value" : "") + ", then press: the 5 seconds to play or pass start at once.");
                    step.Main = new HostAction(round.KeepsMoney
                        ? "Announce " + Rules.Yen(round.CurrentValue) + " to " + round.NextController.Name
                        : "Announce the topic to " + round.NextController.Name, () => session.Do("announce"));
                    break;
                case RedState.Deciding:
                    step.Prompt = round.Controller.Name + ", the topic is " + round.Question.Topic +
                        (round.KeepsMoney ? ", for " + Rules.Yen(round.AnnouncedValue) : "") + ": play or pass?";
                    step.Options.Add(new HostAction("Play", () => session.Do("play")));
                    foreach (Contestant target in round.PassTargets)
                    {
                        Contestant opponent = target;
                        step.Options.Add(new HostAction("Pass to " + opponent.Name, () => session.Do("pass", session.IndexOf(opponent))));
                    }
                    break;
                case RedState.Reading:
                    step.Prompt = (round.ForcedToPlay ? "Time is up, so " + round.Controller.Name + " must play. " : "") +
                        "Read the question to " + round.Answerer.Name + ", then start the 5 seconds.";
                    step.Main = new HostAction("Finished reading", () => session.Do("finished-reading"));
                    step.CanAnswer = true;
                    break;
                case RedState.Answering:
                    step.Prompt = "Select " + round.Answerer.Name + "'s answer.";
                    step.CanAnswer = step.AnswerKeysWork = true;
                    break;
                case RedState.Over:
                    OverStep(step, round);
                    break;
            }
            return step;
        }

        private void OverStep(HostStep step, InTheRedRound round)
        {
            string ruling = round.WasCorrect.HasValue ? RulingText(round, round.Answerer) : "";
            if (round.InTheRed == null)
            {
                step.Prompt = ruling + "The round is over but nobody is in the red. Choose who it is:";
                foreach (Contestant contestant in session.Contestants.Where(c => c.IsActive))
                {
                    Contestant chosen = contestant;
                    step.Options.Add(new HostAction(chosen.Name, () => session.Do("choose-red", session.IndexOf(chosen))));
                }
                return;
            }
            string name = round.InTheRed.Name;
            bool last = round.Number == Rules.RedRounds;
            step.Prompt = ruling + "The round is over. " + name + (last
                ? " is in the red and goes to the Lower Bracket Final."
                : " is in the red and is eliminated.");
            step.Main = new HostAction(last ? "Go to the Upper Bracket Final" : "Eliminate " + name + " and go to round " + (round.Number + 1),
                () => session.Do("finish-round"));
        }

        private static string RedText(InTheRedRound round)
        {
            return round.InTheRed == null ? "" : "In the red: " + round.InTheRed.Name + ". ";
        }

        private static string RulingText(Stage stage, Contestant answerer)
        {
            if (!stage.WasCorrect.HasValue) return "";
            string correct = stage.Question.Choices[stage.Question.CorrectIndex];
            if (stage.WasCorrect.Value) return "Correct, " + answerer.Name + "! ";
            return (stage.TimedOut ? answerer.Name + " ran out of time. " : "Incorrect, " + answerer.Name + ". ") +
                "The answer is " + correct + ". ";
        }

        private HostStep UpperOrder()
        {
            IList<Contestant> players = session.UpperBracketPlayers;
            Contestant first = session.UpperBracketFirst;
            var step = new HostStep { Title = "Upper Bracket Final" };
            bool money = session.Setup.KeepsMoney;
            string match = money ? players[0].Name + " (" + Rules.Yen(players[0].Money) + ") against " +
                players[1].Name + " (" + Rules.Yen(players[1].Money) + "). " : players[0].Name + " against " + players[1].Name + ". ";
            if (first != null)
            {
                step.Prompt = match + first.Name + (players[0].Money == players[1].Money
                    ? " goes first: in a tie, the challenger goes before the champion."
                    : " has the most money and goes first.");
                step.Main = new HostAction("Start the Upper Bracket Final", () => session.Do("start-upper", -1));
                return step;
            }
            step.Prompt = match + (money ? "They are tied, so toss a coin." : "No money is kept in a semifinal, so toss a coin.") + " Who won the toss?";
            foreach (Contestant player in players)
            {
                Contestant winner = player;
                step.Options.Add(new HostAction(winner.Name, () => session.Do("start-upper", session.IndexOf(winner))));
            }
            step.Options.Add(new HostAction("Toss a coin for me", () => session.Do("start-upper", session.IndexOf(players[random.Next(2)]))));
            return step;
        }

        private HostStep Bracket(BracketFinal match)
        {
            var step = new HostStep { Title = (match.IsUpper ? "Upper" : "Lower") + " Bracket Final: Play or Pass" };
            switch (match.State)
            {
                case BracketState.Ready:
                case BracketState.Revealed:
                    step.Prompt = match.State == BracketState.Ready
                        ? "First to four points. " + match.NextController.Name + " goes first."
                        : RulingText(match, match.Answerer);
                    if (match.OutOfQuestions) step.Prompt += "All seven questions are used. Set the final score with Override.";
                    else step.Main = new HostAction("Offer the choices to " + match.NextController.Name, () => session.Do("offer"));
                    break;
                case BracketState.Deciding:
                    step.Prompt = match.Controller.Name + ", your choices are " + match.Question.Choices[0] + " or " +
                        match.Question.Choices[1] + ". Play or pass?";
                    step.Options.Add(new HostAction("Play", () => session.Do("play")));
                    step.Options.Add(new HostAction("Pass to " + match.OpponentOf(match.Controller).Name, () => session.Do("pass", session.IndexOf(match.OpponentOf(match.Controller)))));
                    break;
                case BracketState.Reading:
                    step.Prompt = "Read the question to " + match.Answerer.Name + ", then start the 10 seconds.";
                    step.Main = new HostAction("Finished reading", () => session.Do("finished-reading"));
                    step.CanAnswer = true;
                    break;
                case BracketState.Answering:
                    step.Prompt = "Select " + match.Answerer.Name + "'s answer.";
                    step.CanAnswer = step.AnswerKeysWork = true;
                    break;
                case BracketState.Won:
                    step.Prompt = (match.Answerer == null ? "" : RulingText(match, match.Answerer)) + match.Winner.Name +
                        " wins and goes to the Grand Final. " + match.Loser.Name +
                        (match.IsUpper ? " goes to the Lower Bracket Final." : " is out: the Jet Set life is over.");
                    step.Main = new HostAction(match.IsUpper ? "Go to the Lower Bracket Final" : "Reveal the next convention",
                        () => session.Do("finish-bracket"));
                    break;
            }
            return step;
        }

        private HostStep NextConvention()
        {
            string where = session.Setup.NextConvention;
            return new HostStep
            {
                Title = "The next Otaku Jet Set",
                Prompt = (where.Length == 0 ? "Announce where the next episode takes place. " : "The next episode takes place at " + where + ". ") +
                    (session.Setup.Kind == ShowKind.Regular ? "The winner and their supporter get in free, but find their own travel and a place to stay." : ""),
                Main = new HostAction("Choose the Grand Final order", () => session.Do("finish-convention"))
            };
        }

        private HostStep ChoosingOrder()
        {
            var step = new HostStep
            {
                Title = "Grand Final order",
                Prompt = session.OrderChooser.Name + " chooses the order: A, B or C. (The finalists wait outside the panel room.)"
            };
            for (int i = 0; i < session.Setup.Orders.Count; i++)
            {
                int index = i;
                step.Options.Add(new HostAction(((char)('A' + i)).ToString(), () => session.Do("order", index)));
            }
            return step;
        }

        private HostStep ChoosingLanguages()
        {
            var step = new HostStep
            {
                Title = "Sudden death languages",
                Prompt = session.OrderChooser.Name + " chooses the language priority for a sudden death question."
            };
            foreach (Language first in QuestionSet.AllLanguages)
                foreach (Language second in QuestionSet.AllLanguages.Where(l => l != first))
                {
                    var priority = new[] { first, second, QuestionSet.AllLanguages.First(l => l != first && l != second) };
                    step.Options.Add(new HostAction(string.Join(", ", priority.Select(session.NameOf)),
                        () => session.Do("languages", priority.Select(l => (int)l).ToArray())));
                }
            return step;
        }

        private const string ClockRuns = "The clock is already running, because little show time is left. ";

        private HostStep Final(GrandFinal final)
        {
            var step = new HostStep { Title = final.IsSuddenDeath ? "Grand Final: sudden death" : "Grand Final: The Nine Topics" };
            switch (final.State)
            {
                case FinalState.ChoosingFirst:
                    step.Prompt = (final.WhistleBlown ? "The whistle has blown: no time is left. " : final.ClockStarted ? ClockRuns : "") + "Bring the finalists back. " + final.UpperWinner.Name + " decides who goes first:";
                    AddPlayers(step, final, player => session.Do("first-player", session.IndexOf(player)));
                    break;
                case FinalState.Ready:
                    TimeSpan time = session.FinalTime;
                    TimeSpan standard = Rules.StandardFinalTime(session.Setup.ShowMinutes);
                    step.Prompt = "First to " + final.PointsToWin + " points. ";
                    if (final.ClockStarted) step.Prompt = ClockRuns + step.Prompt;
                    else step.Prompt += "The first clue starts the " + Clock(time) + " clock" + (time < standard ? " (shortened from " + Clock(standard) + " because the show is running late)." : ".");
                    step.Main = new HostAction("Give " + final.Controller.Name + " the first clue", () => session.Do("clue"));
                    break;
                case FinalState.Revealed:
                    Contestant next = final.OpponentOf(final.Controller);
                    step.Prompt = RulingText(final, final.Controller) + "Next: " + next.Name + ".";
                    step.Main = new HostAction("Give " + next.Name + " the next clue", () => session.Do("clue"));
                    break;
                case FinalState.ReadingClue:
                case FinalState.Guessing:
                    step.Prompt = final.Controller.Name + ", the clue is: " + final.Topic.Clue +
                        (final.State == FinalState.Guessing ? "" : "\nRead it, then start the 5 seconds.");
                    if (final.State == FinalState.ReadingClue) step.Main = new HostAction("Finished reading", () => session.Do("finished-reading"));
                    for (int i = 1; i <= Rules.FinalTopics; i++)
                    {
                        int number = i;
                        step.Options.Add(new HostAction(number.ToString(), () => session.Do("guess", number), !final.IsOpened(number)));
                    }
                    break;
                case FinalState.ChoosingLanguage:
                    step.Prompt = (final.GuessWasCorrect ? "Correct! " : final.GuessedNumber.HasValue ? "Missed. " : "Out of time. ") +
                        "Number " + final.Topic.Number + " is " + final.Topic.Name + ". " +
                        final.LanguageChooser.Name + " chooses the language for " + final.Controller.Name + ":";
                    foreach (Language item in QuestionSet.AllLanguages)
                    {
                        Language language = item;
                        step.Options.Add(new HostAction(session.NameOf(language) + " (" + final.UsesOf(language) + " of " +
                            Rules.MaximumUsesPerLanguage + " used)", () => session.Do("language", (int)language), final.CanChoose(language)));
                    }
                    break;
                case FinalState.Reading:
                    step.Prompt = "Read the " + session.NameOf(final.QuestionLanguage.Value) + " question to " +
                        final.Controller.Name + ", then start the 15 seconds. The answer must be in that language, unless the question says otherwise.";
                    step.Main = new HostAction("Finished reading", () => session.Do("finished-reading"));
                    step.CanAnswer = true;
                    break;
                case FinalState.Answering:
                    step.Prompt = "Select " + final.Controller.Name + "'s answer.";
                    step.CanAnswer = step.AnswerKeysWork = true;
                    break;
                case FinalState.ChoosingSuddenDeathPlayer:
                    step.Prompt = RulingText(final, final.Controller) + "The score is tied. ";
                    if (final.OutOfTopics) step.Prompt += "All nine topics are used. Declare the winner with Override.";
                    else
                    {
                        step.Prompt += final.UpperWinner.Name + " decides who answers the sudden death question, in " +
                            session.NameOf(final.SuddenDeathLanguage) + ":";
                        AddPlayers(step, final, player => session.Do("sudden-death-player", session.IndexOf(player)));
                    }
                    break;
                case FinalState.Won:
                    step.Prompt = RulingText(final, final.Controller) + final.Winner.Name + " wins the Grand Final!";
                    string crown = (session.Setup.Kind == ShowKind.Semifinal ? "Confirm " : "Crown ") + final.Winner.Name;
                    step.Main = new HostAction(crown, () => session.Do("crown"),
                        confirm: crown + "?\n\nThis ends the show. The result can no longer be corrected here.");
                    break;
            }
            return step;
        }

        private static void AddPlayers(HostStep step, GrandFinal final, Action<Contestant> choose)
        {
            foreach (Contestant item in final.Players)
            {
                Contestant player = item;
                step.Options.Add(new HostAction(player.Name, () => choose(player)));
            }
        }

        private HostStep Finished()
        {
            return new HostStep
            {
                Title = WinnerTitle(session.Setup.Kind) + ": " + session.Winner.Name,
                Prompt = (session.Setup.IsRehearsal ? "REHEARSAL: nothing is saved. " : "") +
                    "Thank everyone for coming. " + (session.Setup.Kind == ShowKind.Regular ? "Prizes and next appearances" : "The prizes") + " are listed below.",
                Details = string.Join("\n", session.Results().OrderByDescending(r => r.IsWinner)
                    .Select(r => r.Contestant.Name + ": " + r.Describe() + ".").Concat(session.JackpotNotes())),
                Main = new HostAction("End Show", () => { if (EndRequested != null) EndRequested(); })
            };
        }

        /// <summary>What the winner of a show of this kind is called.</summary>
        public static string WinnerTitle(ShowKind kind)
        {
            return kind == ShowKind.Semifinal ? "Semifinal winner"
                : kind == ShowKind.Championship ? "Tournament of Champions winner" : "Otaku Jet Set champion";
        }

        public static string Clock(TimeSpan time)
        {
            int seconds = (int)Math.Ceiling(time.TotalSeconds);
            return seconds / 60 + ":" + (seconds % 60).ToString("00");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OtakuJetSet.Game
{
    /// <summary>
    /// Keeps a show in progress on the disk: how it was set up, then every command as it happens. After a
    /// crash or a power cut the commands are carried out again, at the same moments, to rebuild the show.
    /// </summary>
    public sealed class ShowJournal : IDisposable
    {
        private const string FirstLine = "Otaku Jet Set show in progress, version 1";
        private const string EndOfSetup = "show";
        private const string EndOfCommand = "ok"; // A line without it was cut off.

        private readonly string path;
        private FileStream stream;

        private ShowJournal(string path, string text)
        {
            this.path = path;
            SafeFile.WriteAllText(path, text); // Throws while another window has the file open.
            File.Delete(path + ".bak");
            stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read);
        }

        public static string DefaultPath
        {
            get { return Path.Combine(Path.GetDirectoryName(ContestantHistory.DefaultPath), "show-in-progress.txt"); }
        }

        /// <summary>Raised once, when progress can no longer be saved. The show itself goes on.</summary>
        public event Action<string> Failed;

        /// <summary>Starts a new file. Throws when it is in use by another window.</summary>
        public static ShowJournal Start(string path, ShowSetup setup) { return new ShowJournal(path, Describe(setup)); }

        public void Follow(GameSession session)
        {
            session.CommandDone += (time, command) => Append(new SavedCommand(time, DateTime.UtcNow, command));
        }

        private void Append(SavedCommand command)
        {
            if (stream == null) return;
            try { Write(command.ToLine()); }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Dispose();
                if (Failed != null) Failed(error.Message);
            }
        }

        private void Write(string text)
        {
            byte[] bytes = new UTF8Encoding(false).GetBytes(text);
            stream.Write(bytes, 0, bytes.Length);
            stream.Flush(true);
        }

        public void Dispose()
        {
            if (stream == null) return;
            FileStream closing = stream;
            stream = null;
            try { closing.Dispose(); }
            catch (IOException) { }
        }

        /// <summary>The show is finished and saved elsewhere.</summary>
        public void Delete()
        {
            Dispose();
            try { File.Delete(path); }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException) { }
        }

        // ---- The setup ----

        private static string Describe(ShowSetup setup)
        {
            var text = new StringBuilder(FirstLine + "\n");
            Action<string[]> line = parts => text.Append(string.Join("\t", parts.Select(Escape))).Append('\n');
            line(new[] { "minutes", Number(setup.ShowMinutes) });
            line(new[] { "third", setup.ThirdLanguage });
            line(new[] { "next", setup.NextConvention });
            line(new[] { "lock", YesNo(setup.LockQuestionValue) });
            line(new[] { "blind", YesNo(setup.CountedBlind) });
            line(new[] { "topics", YesNo(setup.ShowTopicNames) });
            line(new[] { "kind", setup.Kind.ToString() });
            line(new[] { "jackpot", Number(setup.Jackpot) });
            line(new[] { "champions", Number(setup.ChampionsCrowned) });
            foreach (int[] order in setup.Orders) line(new[] { "order" }.Concat(order.Select(Number)).ToArray());
            foreach (Contestant c in setup.Contestants)
                line(new[] { "contestant", c.Name, Number(c.PreviousAppearances), YesNo(c.IsChampion), YesNo(c.HadLastAppearance),
                    Number(c.PreviousWins), Number(c.PreviousWinnings) });
            foreach (QuestionSlot slot in setup.Questions.Slots)
            {
                Question q = slot.Question;
                line(new[] { "question", slot.FileName, q.Topic, q.Text, q.Clue, Number(q.CorrectIndex) }.Concat(q.Choices).ToArray());
            }
            line(new[] { EndOfSetup });
            return text.ToString();
        }

        private static string Number(int number) { return number.ToString(CultureInfo.InvariantCulture); }
        private static string YesNo(bool value) { return value ? "yes" : "no"; }
        private static string Escape(string text)
        {
            return text.Replace("\\", "\\\\").Replace("\t", "\\t").Replace("\r", "\\r").Replace("\n", "\\n");
        }

        private static string Unescape(string text)
        {
            var result = new StringBuilder();
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] != '\\' || i + 1 == text.Length) { result.Append(text[i]); continue; }
                char next = text[++i];
                result.Append(next == 't' ? '\t' : next == 'r' ? '\r' : next == 'n' ? '\n' : next);
            }
            return result.ToString();
        }

        /// <summary>Returns null when there is no file. Throws FormatException when it cannot be used.</summary>
        public static SavedShow Read(string path)
        {
            if (!File.Exists(path)) return null;
            string[] lines;
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = new StreamReader(stream, Encoding.UTF8)) lines = reader.ReadToEnd().Split('\n');
            if (lines[0] != FirstLine) throw new FormatException("The saved show cannot be read.");

            var setup = new ShowSetup { Contestants = new List<Contestant>(), Orders = new List<int[]>(), Questions = new QuestionSet() };
            int index = 1;
            for (; index < lines.Length && lines[index] != EndOfSetup; index++) ReadSetupLine(setup, lines[index].Split('\t').Select(Unescape).ToArray());
            if (index >= lines.Length) throw new FormatException("The saved show is not complete.");

            var commands = new List<SavedCommand>();
            foreach (string line in lines.Skip(index + 1))
            {
                SavedCommand command = SavedCommand.FromLine(line);
                if (command == null) break; // Cut off by the crash, so nothing after it can be trusted.
                commands.Add(command);
            }
            return new SavedShow(path, setup, commands);
        }

        private static void ReadSetupLine(ShowSetup setup, string[] parts)
        {
            try
            {
                switch (parts[0])
                {
                    case "minutes": setup.ShowMinutes = int.Parse(parts[1], CultureInfo.InvariantCulture); break;
                    case "third": setup.ThirdLanguage = parts[1]; break;
                    case "next": setup.NextConvention = parts[1]; break;
                    case "lock": setup.LockQuestionValue = parts[1] == "yes"; break;
                    case "blind": setup.CountedBlind = parts[1] == "yes"; break;
                    case "topics": setup.ShowTopicNames = parts[1] == "yes"; break;
                    case "kind":
                        setup.Kind = (ShowKind)Enum.Parse(typeof(ShowKind), parts[1]);
                        if (!Enum.IsDefined(typeof(ShowKind), setup.Kind)) throw new FormatException();
                        break;
                    case "jackpot": setup.Jackpot = int.Parse(parts[1], CultureInfo.InvariantCulture); break;
                    case "champions": setup.ChampionsCrowned = int.Parse(parts[1], CultureInfo.InvariantCulture); break;
                    case "order": setup.Orders.Add(parts.Skip(1).Select(p => int.Parse(p, CultureInfo.InvariantCulture)).ToArray()); break;
                    case "contestant":
                        // A show saved by an older version has no wins or winnings.
                        setup.Contestants.Add(new Contestant(parts[1], setup.Contestants.Count + 1,
                            int.Parse(parts[2], CultureInfo.InvariantCulture), parts[3] == "yes", parts[4] == "yes",
                            parts.Length > 5 ? int.Parse(parts[5], CultureInfo.InvariantCulture) : 0,
                            parts.Length > 6 ? int.Parse(parts[6], CultureInfo.InvariantCulture) : 0));
                        break;
                    case "question":
                        setup.Questions.Slots.First(s => s.FileName == parts[1]).Question = new Question(parts[2], parts[3],
                            parts.Skip(6).ToArray(), int.Parse(parts[5], CultureInfo.InvariantCulture), parts[4]);
                        break;
                    default: throw new FormatException();
                }
            }
            catch (Exception error) when (error is FormatException || error is IndexOutOfRangeException ||
                error is InvalidOperationException || error is OverflowException || error is ArgumentException)
            {
                throw new FormatException("The saved show is damaged.");
            }
        }

        /// <summary>Continues the file of a saved show, without anything that was cut off at its end.</summary>
        internal static ShowJournal Continue(SavedShow show)
        {
            return new ShowJournal(show.Path, Describe(show.Setup) + string.Concat(show.Commands.Select(c => c.ToLine())));
        }

        public sealed class SavedCommand
        {
            public SavedCommand(TimeSpan time, DateTime savedUtc, string command)
            {
                Time = time;
                SavedUtc = savedUtc;
                Command = command;
            }

            /// <summary>On the clock of the show.</summary>
            public TimeSpan Time { get; private set; }
            /// <summary>On the clock of the PC.</summary>
            public DateTime SavedUtc { get; private set; }
            public string Command { get; private set; }

            public string ToLine()
            {
                return string.Join("\t", Time.Ticks.ToString(CultureInfo.InvariantCulture),
                    SavedUtc.Ticks.ToString(CultureInfo.InvariantCulture), Command, EndOfCommand) + "\n";
            }

            public static SavedCommand FromLine(string line)
            {
                string[] parts = line.Split('\t');
                long time, saved;
                if (parts.Length != 4 || parts[3] != EndOfCommand ||
                    !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out time) ||
                    !long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out saved) ||
                    saved > DateTime.MaxValue.Ticks) return null;
                return new SavedCommand(new TimeSpan(time), new DateTime(saved, DateTimeKind.Utc), parts[2]);
            }
        }
    }

    /// <summary>A show that stopped before it was finished.</summary>
    public sealed class SavedShow
    {
        internal SavedShow(string path, ShowSetup setup, IList<ShowJournal.SavedCommand> commands)
        {
            Path = path;
            Setup = setup;
            Commands = commands;
        }

        public string Path { get; private set; }
        public ShowSetup Setup { get; private set; }
        public IList<ShowJournal.SavedCommand> Commands { get; private set; }
        public bool HasStarted { get { return Commands.Count > 0; } }
        public DateTime LastSavedUtc { get { return Commands.Count == 0 ? DateTime.MinValue : Commands[Commands.Count - 1].SavedUtc; } }

        /// <summary>
        /// Rebuilds the show and lets it carry on. The panel did not wait for the PC, so the show clock has
        /// moved on; the game clocks are paused. Throws FormatException when the commands do not fit the game.
        /// </summary>
        /// <param name="log">Gets the messages of the part that was already played.</param>
        public GameSession Resume(DateTime nowUtc, out ShowJournal journal, Action<string, TimeSpan> log = null)
        {
            journal = null;
            var time = new ResumableTimeSource();
            GameSession session;
            TimeSpan last = TimeSpan.Zero;
            try
            {
                session = new GameSession(Setup, time);
                Action<string> replayed = message => { if (log != null) log(message, session.ShowClock.Remaining); };
                session.Logged += replayed;
                foreach (ShowJournal.SavedCommand saved in Commands)
                {
                    last = saved.Time;
                    time.Set(last);
                    string[] parts = saved.Command.Split(' ');
                    int[] values = parts.Skip(1).Select(p => int.Parse(p, CultureInfo.InvariantCulture)).ToArray();
                    if (!session.Do(parts[0], values)) throw new FormatException();
                }
                session.Logged -= replayed;
            }
            catch (Exception error) when (error is FormatException || error is ArgumentException ||
                error is InvalidOperationException || error is IndexOutOfRangeException || error is OverflowException)
            {
                throw new FormatException("The saved show cannot be rebuilt.");
            }

            // With the old time of the PC, so that resuming twice still counts the first interruption.
            if (session.Stage != null && !session.IsPaused && session.Do("pause"))
                Commands.Add(new ShowJournal.SavedCommand(last, LastSavedUtc, "pause"));
            journal = ShowJournal.Continue(this);
            journal.Follow(session);
            TimeSpan away = nowUtc - LastSavedUtc;
            if (away < TimeSpan.Zero || !HasStarted) away = TimeSpan.Zero;
            time.RunFrom(last + (away < TimeSpan.FromDays(1) ? away : TimeSpan.FromDays(1)));
            return session;
        }
    }
}

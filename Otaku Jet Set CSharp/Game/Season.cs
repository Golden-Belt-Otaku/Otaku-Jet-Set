using System;
using System.Globalization;
using System.IO;

namespace OtakuJetSet.Game
{
    /// <summary>
    /// What carries over from episode to episode besides the contestants: the Jet Set Jackpot and the number
    /// of champions crowned. Two lines in a text file, each a word, a tab and a number.
    /// </summary>
    public sealed class Season
    {
        private readonly string path;

        private Season(string path)
        {
            this.path = path;
            Jackpot = Rules.StartingJackpot;
        }

        public string FilePath { get { return path; } }
        public int Jackpot { get; private set; }
        /// <summary>Champions crowned so far. A champion who wins again is not counted again.</summary>
        public int Champions { get; private set; }
        /// <summary>The jackpot no longer grows, and the semifinals take place.</summary>
        public bool IsFrozen { get { return Champions >= Rules.ChampionsBeforeTournament; } }
        /// <summary>The file could not be read, so these are the numbers of a new season. They are not saved over the file.</summary>
        public bool IsUnread { get; private set; }

        public static string DefaultPath
        {
            get { return Path.Combine(Path.GetDirectoryName(ContestantHistory.DefaultPath), "season.txt"); }
        }

        /// <summary>A new season when there is no file. Throws FormatException when the file cannot be understood.</summary>
        public static Season Load(string path)
        {
            var season = new Season(path);
            season.Refresh();
            return season;
        }

        /// <summary>The numbers of a new season, for a file that cannot be read now.</summary>
        public static Season Unread(string path) { return new Season(path) { IsUnread = true }; }

        /// <summary>Reads the file again, because it may have been corrected or written by another window.</summary>
        public void Refresh()
        {
            int jackpot = Rules.StartingJackpot, champions = 0;
            if (File.Exists(path))
            {
                bool hasJackpot = false, hasChampions = false;
                foreach (string line in QuestionFile.Decode(File.ReadAllBytes(path), Language.English).Split('\n'))
                {
                    if (line.Trim('\0', ' ', '\t', '\r').Length == 0) continue;
                    string[] parts = line.Split('\t');
                    int number;
                    string word = parts[0].Trim().ToLowerInvariant();
                    if (parts.Length != 2 || !int.TryParse(parts[1].Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out number) ||
                        (word != "jackpot" && word != "champions"))
                        throw new FormatException("This line cannot be read: " + line.TrimEnd('\r'));
                    if (word == "jackpot") { jackpot = number; hasJackpot = true; }
                    else { champions = number; hasChampions = true; }
                }
                // A line that was deleted by mistake must not start a new season without a word.
                if (!hasJackpot || !hasChampions)
                    throw new FormatException("The file needs a jackpot line and a champions line.");
            }
            Jackpot = jackpot;
            Champions = champions;
            IsUnread = false;
        }

        /// <summary>
        /// Adds one finished regular show: the Grand Final loser's money goes into the jackpot, and a new
        /// champion is counted. Recording the same show twice changes nothing. Throws when the file cannot be
        /// read or written; nothing is lost then.
        /// </summary>
        public void Record(GameSession session)
        {
            Refresh();
            if (session.Setup.Kind != ShowKind.Regular || session.Winner == null) return;
            int jackpotAdded = session.JackpotAfter - session.Setup.Jackpot;
            int championsAdded = session.ChampionsAfter - session.Setup.ChampionsCrowned;
            bool unchanged = Jackpot == session.Setup.Jackpot && Champions == session.Setup.ChampionsCrowned;
            // The file already has this show, from before the program was stopped and the show resumed.
            if (!unchanged && Jackpot == session.JackpotAfter && Champions == session.ChampionsAfter) return;
            int jackpot = Jackpot + jackpotAdded, champions = Champions + championsAdded;
            SafeFile.WriteAllText(path, "jackpot\t" + jackpot.ToString(CultureInfo.InvariantCulture) + "\r\n" +
                "champions\t" + champions.ToString(CultureInfo.InvariantCulture) + "\r\n");
            Jackpot = jackpot;
            Champions = champions;
        }

        public string Describe()
        {
            return "Jet Set Jackpot: " + Rules.Yen(Jackpot) + ", " + Champions + " of " + Rules.ChampionsBeforeTournament +
                " champions crowned" + (IsFrozen ? " (frozen)" : "");
        }
    }
}

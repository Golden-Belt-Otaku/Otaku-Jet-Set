using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace OtakuJetSet.Game
{
    public sealed class HistoryEntry
    {
        public string Name;
        public int Appearances;
        public bool CanReturn;
        public bool IsChampion;
    }

    /// <summary>
    /// Remembers who has played before, so the three-appearance rule can be checked at the next show.
    /// A show that cannot be saved to the file goes into a side file (contestants.txt.[time].txt), which is
    /// added to the history as soon as both can be read.
    /// </summary>
    public sealed class ContestantHistory
    {
        /// <summary>In the name of a side file whose counts were entered with the history in view.</summary>
        private const string CheckedMark = "-checked";

        private readonly string path;
        private Dictionary<string, HistoryEntry> entries = NewEntries();
        private List<string> damagedLines = new List<string>();

        private ContestantHistory(string path) { this.path = path; }

        public string FilePath { get { return path; } }
        /// <summary>Lines that could not be understood. They stay in the file, for the operator to repair.</summary>
        public IList<string> DamagedLines { get { return damagedLines.AsReadOnly(); } }
        /// <summary>The file could not be read, so past appearances were entered without its help.</summary>
        public bool IsUnread { get; private set; }

        public static string DefaultPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Otaku Jet Set", "contestants.txt");
            }
        }

        private static Dictionary<string, HistoryEntry> NewEntries()
        {
            return new Dictionary<string, HistoryEntry>(StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Tabs and double spaces, for example from a spreadsheet, must not make a different person.</summary>
        public static string CleanName(string name) { return Regex.Replace(name, @"\s+", " ").Trim(); }

        public HistoryEntry Find(string name)
        {
            HistoryEntry entry;
            return entries.TryGetValue(CleanName(name), out entry) ? entry : null;
        }

        /// <summary>False after a last appearance: a lost bracket final or Grand Final, a lost championship, or a third show.</summary>
        public bool MayPlay(string name)
        {
            HistoryEntry entry = Find(name);
            return entry == null || entry.CanReturn;
        }

        public static ContestantHistory Load(string path)
        {
            var history = new ContestantHistory(path);
            history.Refresh();
            return history;
        }

        /// <summary>An empty history for a file that cannot be read now. The show is still added to that file if it can be at the end.</summary>
        public static ContestantHistory Unread(string path) { return new ContestantHistory(path) { IsUnread = true }; }

        /// <summary>Reads the file again, because it may have been corrected or written by another window.</summary>
        public void Refresh()
        {
            var read = NewEntries();
            var damaged = new List<string>();
            Read(path, read, damaged);
            entries = read;
            damagedLines = damaged;
            AddSideFiles();
        }

        /// <summary>Tab-separated: name, appearances, can return (yes/no), champion (yes/no).</summary>
        private static void Read(string path, Dictionary<string, HistoryEntry> entries, List<string> damaged)
        {
            if (!File.Exists(path)) return;
            foreach (string line in QuestionFile.Decode(File.ReadAllBytes(path), Language.English).Split('\n'))
            {
                if (line.Trim('\0', ' ', '\t', '\r').Length == 0) continue;
                string[] parts = line.Split('\t').Select(p => p.Trim()).ToArray();
                int appearances;
                if (parts.Length != 4 || parts[0].Length == 0 || !IsYesOrNo(parts[2]) || !IsYesOrNo(parts[3]) ||
                    !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out appearances))
                {
                    damaged.Add(line.TrimEnd('\r'));
                    continue;
                }
                string name = CleanName(parts[0]);
                HistoryEntry recorded;
                if (entries.TryGetValue(name, out recorded))
                {
                    // Damaged lines are kept at the end, so this is an old line that was repaired after a later show.
                    recorded.Appearances = Math.Max(recorded.Appearances, appearances);
                    if (!recorded.IsChampion) recorded.CanReturn = recorded.CanReturn && IsYes(parts[2]);
                    continue;
                }
                entries[name] = new HistoryEntry
                {
                    Name = name, Appearances = appearances, CanReturn = IsYes(parts[2]), IsChampion = IsYes(parts[3])
                };
            }
        }

        private static bool IsYes(string text) { return string.Equals(text, "yes", StringComparison.OrdinalIgnoreCase); }
        private static bool IsYesOrNo(string text) { return IsYes(text) || string.Equals(text, "no", StringComparison.OrdinalIgnoreCase); }

        private static string Write(IEnumerable<HistoryEntry> entries, IEnumerable<string> damaged)
        {
            return string.Concat(entries.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).Select(e =>
                string.Join("\t", e.Name, e.Appearances.ToString(CultureInfo.InvariantCulture),
                    e.CanReturn ? "yes" : "no", e.IsChampion ? "yes" : "no")).Concat(damaged).Select(line => line + "\r\n"));
        }

        private void Save() { SafeFile.WriteAllText(path, Write(entries.Values, damagedLines)); }

        /// <summary>Adds one finished show. Throws when the file cannot be read or written; nothing is lost then.</summary>
        public void Record(IEnumerable<ContestantResult> results, bool countedBlind = false)
        {
            Refresh();
            AddAndSave(results.Select(EntryFor), countedBlind, new string[0]);
            IsUnread = false;
        }

        /// <summary>Leaves the entries as they were when saving fails, so that the show is not added twice.</summary>
        private void AddAndSave(IEnumerable<HistoryEntry> show, bool countedBlind, IEnumerable<string> damaged)
        {
            Dictionary<string, HistoryEntry> previous = NewEntries();
            foreach (HistoryEntry e in entries.Values)
                previous[e.Name] = new HistoryEntry { Name = e.Name, Appearances = e.Appearances, CanReturn = e.CanReturn, IsChampion = e.IsChampion };
            List<string> previousDamaged = damagedLines;
            damagedLines = previousDamaged.Concat(damaged).ToList();
            Add(show, countedBlind);
            try { Save(); }
            catch
            {
                entries = previous;
                damagedLines = previousDamaged;
                throw;
            }
        }

        /// <summary>Keeps a show that Record could not save. Returns the path of the side file.</summary>
        public string RecordAside(IEnumerable<ContestantResult> results, bool countedBlind = false)
        {
            List<HistoryEntry> show = results.Select(EntryFor).ToList();
            string side = path + "." + DateTime.Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture) +
                (countedBlind ? "" : CheckedMark) + ".txt";
            SafeFile.WriteAllText(side, Write(show, new string[0]));
            Add(show, countedBlind);
            return side;
        }

        private static HistoryEntry EntryFor(ContestantResult result)
        {
            return new HistoryEntry
            {
                Name = CleanName(result.Contestant.Name),
                Appearances = result.Contestant.Appearances,
                CanReturn = result.CanReturn,
                IsChampion = result.IsWinner
            };
        }

        /// <param name="countedBlind">
        /// The operator entered the counts without seeing the history, so this show is at least one more
        /// appearance than the history knows of.
        /// </param>
        private void Add(IEnumerable<HistoryEntry> show, bool countedBlind)
        {
            foreach (HistoryEntry entry in entries.Values) entry.IsChampion = false;
            foreach (HistoryEntry item in show)
            {
                HistoryEntry known;
                var entry = new HistoryEntry
                {
                    Name = item.Name, Appearances = item.Appearances, CanReturn = item.CanReturn,
                    IsChampion = item.IsChampion
                };
                if (entries.TryGetValue(item.Name, out known))
                {
                    if (countedBlind) entry.Appearances = Math.Max(known.Appearances + 1, item.Appearances);
                    // Only winning lifts a last appearance.
                    if (!item.IsChampion)
                        entry.CanReturn = item.CanReturn && known.CanReturn && entry.Appearances < Rules.MaximumAppearances;
                }
                entries[item.Name] = entry;
            }
        }

        private void AddSideFiles()
        {
            string folder = Path.GetDirectoryName(path);
            if (!Directory.Exists(folder)) return;
            foreach (string side in Directory.GetFiles(folder, Path.GetFileName(path) + ".*.txt").OrderBy(f => f, StringComparer.OrdinalIgnoreCase))
            {
                string merged = Path.ChangeExtension(side, ".merged");
                try
                {
                    var show = NewEntries();
                    var damaged = new List<string>();
                    Read(side, show, damaged);
                    // Renamed first, so that the same show can never be added twice.
                    File.Move(side, merged);
                    // The show is newer than the history, because every later show would have added it first.
                    bool countedBlind = !Path.GetFileNameWithoutExtension(side).EndsWith(CheckedMark, StringComparison.OrdinalIgnoreCase);
                    try { AddAndSave(show.Values, countedBlind, damaged); }
                    catch
                    {
                        File.Move(merged, side);
                        throw;
                    }
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException) { } // Tried again next time.
            }
        }
    }
}

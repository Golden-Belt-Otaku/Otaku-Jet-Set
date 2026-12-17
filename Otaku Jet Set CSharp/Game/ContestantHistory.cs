using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace OtakuJetSet.Game
{
    public sealed class HistoryEntry
    {
        public string Name;
        public int Appearances;
        public bool CanReturn;
        public bool IsChampion;
    }

    /// <summary>Remembers who has played before, so the three-appearance rule can be checked at the next show.</summary>
    public sealed class ContestantHistory
    {
        private readonly string path;
        public string FilePath { get { return path; } }

        private readonly Dictionary<string, HistoryEntry> entries =
            new Dictionary<string, HistoryEntry>(StringComparer.OrdinalIgnoreCase);

        private ContestantHistory(string path) { this.path = path; }

        public static string DefaultPath
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Otaku Jet Set", "contestants.txt");
            }
        }

        public HistoryEntry Find(string name)
        {
            HistoryEntry entry;
            return entries.TryGetValue(name.Trim(), out entry) ? entry : null;
        }

        /// <summary>Tab-separated: name, appearances, can return (yes/no), champion (yes/no). Damaged lines are skipped.</summary>
        public static ContestantHistory Load(string path)
        {
            var history = new ContestantHistory(path);
            if (!File.Exists(path)) return history;
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                string[] parts = line.Split('\t');
                int appearances;
                if (parts.Length < 4 || parts[0].Trim().Length == 0 ||
                    !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out appearances)) continue;
                string name = parts[0].Trim();
                history.entries[name] = new HistoryEntry
                {
                    Name = name,
                    Appearances = appearances,
                    CanReturn = parts[2] == "yes",
                    IsChampion = parts[3] == "yes"
                };
            }
            return history;
        }

        public void Record(IEnumerable<ContestantResult> results)
        {
            foreach (HistoryEntry entry in entries.Values) entry.IsChampion = false;
            foreach (ContestantResult result in results)
            {
                string name = result.Contestant.Name.Replace('\t', ' ').Trim();
                entries[name] = new HistoryEntry
                {
                    Name = name,
                    Appearances = result.Contestant.Appearances,
                    CanReturn = result.CanReturn,
                    IsChampion = result.IsWinner
                };
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllLines(path, entries.Values.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).Select(e =>
                string.Join("\t", e.Name, e.Appearances.ToString(CultureInfo.InvariantCulture),
                    e.CanReturn ? "yes" : "no", e.IsChampion ? "yes" : "no")), Encoding.UTF8);
        }
    }
}

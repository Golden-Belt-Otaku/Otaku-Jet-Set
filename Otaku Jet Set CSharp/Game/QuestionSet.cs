using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace OtakuJetSet.Game
{
    /// <summary>The place of one text file in the show.</summary>
    public sealed class QuestionSlot
    {
        internal QuestionSlot(QuestionKind kind, int round, int number, Language language, string fileName, string description)
        {
            Kind = kind;
            Round = round;
            Number = number;
            Language = language;
            FileName = fileName;
            Description = description;
        }

        public QuestionKind Kind { get; private set; }
        /// <summary>1 to 3 for In the Red, otherwise 0.</summary>
        public int Round { get; private set; }
        /// <summary>The question number, or the box number in the Grand Final.</summary>
        public int Number { get; private set; }
        public Language Language { get; private set; }
        public string FileName { get; private set; }
        public string Description { get; private set; }

        public string Path { get; internal set; }
        public Question Question { get; internal set; }
        public string Error { get; internal set; }
        public bool IsReady { get { return Question != null; } }
    }

    public sealed class ImportReport
    {
        public int Loaded { get; internal set; }
        public bool UsedFileOrder { get; internal set; }
        public List<string> Problems { get; private set; }
        public ImportReport() { Problems = new List<string>(); }
    }

    /// <summary>
    /// The 86 question files: 45 for In the Red (3 rounds of 15), 7 for each bracket final, and 27 for
    /// the Grand Final (9 topics in 3 languages).
    /// </summary>
    public sealed class QuestionSet
    {
        private readonly List<QuestionSlot> slots = new List<QuestionSlot>();

        public QuestionSet()
        {
            for (int round = 1; round <= Rules.RedRounds; round++)
                for (int number = 1; number <= Rules.QuestionsPerRedRound; number++)
                    Add(QuestionKind.InTheRed, round, number, Language.English,
                        "R" + round + "-Q" + number.ToString("00", CultureInfo.InvariantCulture),
                        "In the Red, round " + round + ", question " + number);
            for (int number = 1; number <= Rules.QuestionsPerBracketFinal; number++)
                Add(QuestionKind.UpperBracket, 0, number, Language.English, "Upper-Q" + number, "Upper Bracket Final, question " + number);
            for (int number = 1; number <= Rules.QuestionsPerBracketFinal; number++)
                Add(QuestionKind.LowerBracket, 0, number, Language.English, "Lower-Q" + number, "Lower Bracket Final, question " + number);
            for (int number = 1; number <= Rules.FinalTopics; number++)
                foreach (Language language in AllLanguages)
                    Add(QuestionKind.GrandFinal, 0, number, language, "Final-T" + number + "-" + language,
                        "Grand Final, topic " + number + ", " + (language == Language.Third ? "third language" : language.ToString()));
        }

        public static readonly Language[] AllLanguages = { Language.English, Language.Japanese, Language.Third };

        public IList<QuestionSlot> Slots { get { return slots.AsReadOnly(); } }
        public int ReadyCount { get { return slots.Count(s => s.IsReady); } }

        private void Add(QuestionKind kind, int round, int number, Language language, string name, string description)
        {
            slots.Add(new QuestionSlot(kind, round, number, language, name + ".txt", description));
        }

        private QuestionSlot Find(QuestionKind kind, int round, int number, Language language = Language.English)
        {
            return slots.FirstOrDefault(s => s.Kind == kind && s.Round == round && s.Number == number && s.Language == language);
        }

        public IList<Question> RedRound(int round)
        {
            return slots.Where(s => s.Kind == QuestionKind.InTheRed && s.Round == round).Select(s => s.Question).ToList();
        }

        public IList<Question> Bracket(bool upper)
        {
            QuestionKind kind = upper ? QuestionKind.UpperBracket : QuestionKind.LowerBracket;
            return slots.Where(s => s.Kind == kind).Select(s => s.Question).ToList();
        }

        public IList<FinalTopic> FinalTopics()
        {
            return Enumerable.Range(1, Rules.FinalTopics).Select(number => new FinalTopic(number,
                AllLanguages.Select(l => Find(QuestionKind.GrandFinal, 0, number, l).Question).ToList())).ToList();
        }

        /// <summary>Everything that still stops the show from starting.</summary>
        public IList<string> Problems()
        {
            var problems = new List<string>();
            foreach (QuestionSlot slot in slots.Where(s => !s.IsReady))
                problems.Add(slot.Description + ": " + (slot.Error ?? "no file yet"));
            for (int number = 1; number <= Rules.FinalTopics; number++)
            {
                Question[] questions = AllLanguages.Select(l => Find(QuestionKind.GrandFinal, 0, number, l).Question).ToArray();
                if (questions.All(q => q != null && q.Clue.Length == 0))
                    problems.Add("Grand Final, topic " + number + ": no clue. Add it on line 10 of the English file.");
            }
            return problems;
        }

        /// <summary>Loads one file into one place. A file that cannot be used keeps its error on the slot.</summary>
        public bool Load(QuestionSlot slot, string path)
        {
            slot.Path = path;
            slot.Question = null;
            slot.Error = null;
            try
            {
                slot.Question = QuestionFile.Read(path, slot.Kind, slot.Language);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException ||
                error is FormatException || error is NotSupportedException || error is ArgumentException ||
                error is System.Security.SecurityException)
            {
                slot.Error = error.Message;
            }
            return slot.IsReady;
        }

        /// <summary>
        /// Places files by name. If none of the names is recognised and there are exactly 86 files,
        /// they are taken in name order instead, in the order of <see cref="Slots"/>.
        /// </summary>
        /// <param name="replaceAll">True empties the places that get no file, so that no older question is left behind.</param>
        public ImportReport Import(IEnumerable<string> paths, string thirdLanguage = "", bool replaceAll = false)
        {
            var report = new ImportReport();
            List<string> files = paths
                // macOS leaves hidden "._" companions beside copied files.
                .Where(p => !System.IO.Path.GetFileName(p).StartsWith("._", StringComparison.Ordinal))
                .OrderBy(p => System.IO.Path.GetFileName(p), NaturalOrder.Instance).ToList();
            var placed = new Dictionary<QuestionSlot, string>();
            var unknown = new List<string>();

            foreach (string path in files)
            {
                QuestionSlot slot = Match(System.IO.Path.GetFileNameWithoutExtension(path), thirdLanguage);
                if (slot == null) unknown.Add(path);
                else if (placed.ContainsKey(slot))
                    report.Problems.Add(System.IO.Path.GetFileName(path) + ": skipped, because " +
                        System.IO.Path.GetFileName(placed[slot]) + " is already used for " + slot.Description + ".");
                else placed.Add(slot, path);
            }

            if (placed.Count == 0 && files.Count == slots.Count)
            {
                report.UsedFileOrder = true;
                for (int i = 0; i < slots.Count; i++) placed.Add(slots[i], files[i]);
            }
            else
            {
                foreach (string path in unknown)
                    report.Problems.Add(System.IO.Path.GetFileName(path) + ": the name does not say which question it is.");
            }

            if (replaceAll && placed.Count > 0)
            {
                foreach (QuestionSlot slot in slots.Where(s => !placed.ContainsKey(s)))
                {
                    slot.Path = null;
                    slot.Question = null;
                    slot.Error = null;
                }
            }
            foreach (KeyValuePair<QuestionSlot, string> pair in placed)
            {
                if (Load(pair.Key, pair.Value)) report.Loaded++;
                else report.Problems.Add(System.IO.Path.GetFileName(pair.Value) + ": " + pair.Key.Error);
            }
            return report;
        }

        private static readonly Regex RedName = new Regex(@"^(?:intheredround|inthered|round|r)([123])\|?(?:question|q)?0*([1-9]\d?)$");
        private static readonly Regex BracketName = new Regex(@"^(upper|ub|u|lower|lb|l)(?:bracket)?(?:final)?(?:question|q)?0*([1-7])$");
        private static readonly Regex FinalName = new Regex(@"^(?:grandfinal|final|gf)(?:topic|t|question|q)?0*([1-9])(\D+)$");

        /// <summary>Accepts the standard names and close variations such as "Round 1 Question 5" or "GF3 Japanese".</summary>
        public QuestionSlot Match(string name, string thirdLanguage = "")
        {
            string key = Simplify(name);
            Match match = RedName.Match(key);
            if (match.Success) return Find(QuestionKind.InTheRed, Number(match, 1), Number(match, 2));
            match = BracketName.Match(key);
            if (match.Success)
                return Find(key[0] == 'u' ? QuestionKind.UpperBracket : QuestionKind.LowerBracket, 0, Number(match, 2));
            match = FinalName.Match(key);
            if (!match.Success) return null;

            Language language;
            string word = match.Groups[2].Value;
            string third = Simplify(thirdLanguage ?? "");
            if (word == "english" || word == "eng" || word == "en") language = Language.English;
            else if (word == "japanese" || word == "jpn" || word == "jp" || word == "ja") language = Language.Japanese;
            else if (word == "third" || word == "thirdlanguage" || (third.Length > 0 && word == third)) language = Language.Third;
            else return null;
            return Find(QuestionKind.GrandFinal, 0, Number(match, 1), language);
        }

        private static int Number(Match match, int group)
        {
            return int.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);
        }

        private static string Simplify(string name)
        {
            // Numbers that were apart stay apart: "R1-Q01 (1)" must not become question 11.
            string marked = Regex.Replace(name, @"(?<=\d)[\W_]+(?=\d)", "|");
            return new string(marked.Where(c => char.IsLetterOrDigit(c) || c == '|').ToArray()).ToLowerInvariant();
        }

        /// <summary>Writes 86 correctly named files to fill in. Never overwrites a file.</summary>
        public int WriteBlankFiles(string folder)
        {
            int written = 0;
            foreach (QuestionSlot slot in slots)
            {
                string path = System.IO.Path.Combine(folder, slot.FileName);
                if (File.Exists(path)) continue;
                File.WriteAllLines(path, BlankLines(slot), new UTF8Encoding(true));
                written++;
            }
            return written;
        }

        private static IEnumerable<string> BlankLines(QuestionSlot slot)
        {
            yield return slot.Kind == QuestionKind.GrandFinal ? "Topic " + slot.Number : "Topic";
            yield return "Question, first line";
            yield return "";
            yield return "";
            if (slot.Kind == QuestionKind.UpperBracket)
            {
                yield return "Before";
                yield return "After";
            }
            else
            {
                for (int i = 0; i < QuestionFile.ChoiceCount(slot.Kind); i++)
                    yield return (slot.Kind == QuestionKind.LowerBracket ? "Date " : "Answer ") + (char)('A' + i);
            }
            // Deliberately not one of the choices, so an unfinished file is reported on import.
            yield return "(copy the correct answer here)";
            if (slot.Kind == QuestionKind.GrandFinal)
                yield return ""; // The clue. Blank, so that a forgotten one is reported.
        }
    }

    /// <summary>Sorts Q2 before Q10.</summary>
    public sealed class NaturalOrder : IComparer<string>
    {
        public static readonly NaturalOrder Instance = new NaturalOrder();

        public int Compare(string x, string y)
        {
            int result = string.Compare(Pad(x), Pad(y), StringComparison.OrdinalIgnoreCase);
            return result != 0 ? result : string.CompareOrdinal(x, y);
        }

        private static string Pad(string text)
        {
            return Regex.Replace(text, "[0-9]+", m => m.Value.PadLeft(12, '0'));
        }
    }
}

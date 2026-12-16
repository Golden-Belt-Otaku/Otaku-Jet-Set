using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace OtakuJetSet.Game
{
    public enum QuestionKind { InTheRed, UpperBracket, LowerBracket, GrandFinal }

    public sealed class Question
    {
        public Question(string topic, string text, IList<string> choices, int correctIndex, string clue = "")
        {
            Topic = topic;
            Text = text;
            Choices = choices;
            CorrectIndex = correctIndex;
            Clue = clue;
        }

        public string Topic { get; private set; }
        public string Text { get; private set; }
        public IList<string> Choices { get; private set; }
        public int CorrectIndex { get; private set; }
        /// <summary>Grand Final only; empty when the file does not have one.</summary>
        public string Clue { get; private set; }
    }

    /// <summary>
    /// Reads a question file. Every line has a fixed position:
    ///   1      topic
    ///   2-4    question text (unused lines stay blank)
    ///   5-8    four answers, or 5-6 two choices for a bracket final
    ///   next   the correct answer, copied exactly (a letter A to D also works)
    ///   next   Grand Final only: the clue to the topic
    /// </summary>
    public static class QuestionFile
    {
        private const int FirstChoiceLine = 4;

        public static Question Read(string path, QuestionKind kind, Language language = Language.English)
        {
            return Parse(Decode(File.ReadAllBytes(path), language), kind);
        }

        public static int ChoiceCount(QuestionKind kind)
        {
            return kind == QuestionKind.UpperBracket || kind == QuestionKind.LowerBracket ? 2 : 4;
        }

        public static Question Parse(string content, QuestionKind kind)
        {
            string[] lines = content.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n').Select(l => l.Trim()).ToArray();
            int choiceCount = ChoiceCount(kind);
            int correctLine = FirstChoiceLine + choiceCount;
            if (lines.Length <= correctLine)
                throw new FormatException("Needs at least " + (correctLine + 1) + " lines; found " + lines.Length + ".");

            string topic = lines[0];
            if (topic.Length == 0) throw new FormatException("Line 1 (topic) is blank.");
            string text = string.Join("\n", lines.Skip(1).Take(3).Where(l => l.Length > 0));
            if (text.Length == 0) throw new FormatException("Lines 2-4 (question) are blank.");

            string[] choices = lines.Skip(FirstChoiceLine).Take(choiceCount).ToArray();
            for (int i = 0; i < choiceCount; i++)
            {
                if (choices[i].Length == 0)
                    throw new FormatException("Line " + (FirstChoiceLine + i + 1) + " (choice " + (char)('A' + i) + ") is blank.");
                if (Array.IndexOf(choices, choices[i]) != i)
                    throw new FormatException("The choice \"" + choices[i] + "\" appears twice.");
            }
            if (kind == QuestionKind.UpperBracket &&
                !new[] { "after", "before" }.SequenceEqual(choices.Select(c => c.ToLowerInvariant()).OrderBy(c => c, StringComparer.Ordinal)))
                throw new FormatException("Lines 5-6 must be Before and After in the Upper Bracket Final.");

            int correct = FindCorrect(choices, lines[correctLine]);
            if (correct < 0)
                throw new FormatException("Line " + (correctLine + 1) + " (correct answer) does not match any of the choices.");
            string clue = kind == QuestionKind.GrandFinal && lines.Length > correctLine + 1 ? lines[correctLine + 1] : "";
            return new Question(topic, text, choices, correct, clue);
        }

        private static int FindCorrect(string[] choices, string answer)
        {
            if (answer.Length == 0) return -1;
            int index = Array.IndexOf(choices, answer);
            if (index < 0) index = Array.FindIndex(choices, c => string.Equals(c, answer, StringComparison.OrdinalIgnoreCase));
            if (index < 0 && answer.Length == 1)
            {
                int letter = char.ToUpperInvariant(answer[0]) - 'A';
                if (letter >= 0 && letter < choices.Length) index = letter;
            }
            return index;
        }

        /// <summary>UTF-8 and UTF-16 are recognised; older files are read as Shift-JIS (Japanese) or the Windows code page.</summary>
        public static string Decode(byte[] bytes, Language language)
        {
            if (StartsWith(bytes, 0xFF, 0xFE)) return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
            if (StartsWith(bytes, 0xFE, 0xFF)) return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
            int skip = StartsWith(bytes, 0xEF, 0xBB, 0xBF) ? 3 : 0;
            try
            {
                return new UTF8Encoding(false, true).GetString(bytes, skip, bytes.Length - skip);
            }
            catch (DecoderFallbackException)
            {
                return (language == Language.Japanese ? Encoding.GetEncoding(932) : Encoding.Default).GetString(bytes);
            }
        }

        private static bool StartsWith(byte[] bytes, params byte[] mark)
        {
            return bytes.Length >= mark.Length && !mark.Where((b, i) => bytes[i] != b).Any();
        }
    }
}

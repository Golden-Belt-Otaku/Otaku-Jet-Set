using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using OtakuJetSet.Game;

namespace OtakuJetSet.Tests
{
    internal sealed class FakeTime : ITimeSource
    {
        public TimeSpan Now { get; private set; }
        public void Add(double seconds) { Now += TimeSpan.FromSeconds(seconds); }
    }

    /// <summary>
    /// No arguments: runs every test. "--samples folder": writes the sample question files.
    /// "--screens folder": saves a picture of every screen.
    /// </summary>
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            if (args.Length == 2 && args[0] == "--samples") { Samples.Write(args[1]); return 0; }
            if (args.Length == 2 && args[0] == "--screens") { ScreenPictures.Save(args[1]); return 0; }

            int failed = 0;
            MethodInfo[] tests = typeof(RuleTests).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
            foreach (MethodInfo test in tests)
            {
                try
                {
                    test.Invoke(null, null);
                    Console.WriteLine("pass  " + test.Name);
                }
                catch (TargetInvocationException error)
                {
                    failed++;
                    Console.WriteLine("FAIL  " + test.Name + ": " + error.InnerException);
                }
            }
            Console.WriteLine(tests.Length - failed + " passed, " + failed + " failed");
            return failed == 0 ? 0 : 1;
        }
    }

    internal static class Samples
    {
        private static readonly string[] Topics =
            { "Mecha", "Magical girls", "Sports", "Voice actors", "Theme songs", "Manga", "Studios", "Conventions", "Food" };

        /// <summary>Placeholder questions. The correct answer moves around so that mistakes are noticed.</summary>
        public static void Write(string folder)
        {
            Directory.CreateDirectory(folder);
            int index = 0;
            foreach (QuestionSlot slot in new QuestionSet().Slots)
            {
                var lines = new List<string>();
                int correct = index++ % QuestionFile.ChoiceCount(slot.Kind);
                string[] choices;
                if (slot.Kind == QuestionKind.InTheRed)
                {
                    lines.AddRange(new[] { "Sample topic", "Sample question " + slot.Number + " of round " + slot.Round + ".", "Which answer is marked correct?", "" });
                    choices = new[] { "First", "Second", "Third", "Fourth" };
                }
                else if (slot.Kind == QuestionKind.UpperBracket)
                {
                    lines.AddRange(new[] { "Sample topic", "Sample question " + slot.Number + ".", "Did it happen before or after January 1, 2000?", "" });
                    choices = new[] { "Before", "After" };
                }
                else if (slot.Kind == QuestionKind.LowerBracket)
                {
                    lines.AddRange(new[] { "Sample topic", "Sample question " + slot.Number + ".", "On which of these dates did it happen?", "" });
                    choices = new[] { "April " + slot.Number + ", 1995", "October " + slot.Number + ", 2004" };
                }
                else if (slot.Language == Language.Japanese)
                {
                    lines.AddRange(new[] { Topics[slot.Number - 1], "これは見本の問題です。番号は" + slot.Number + "です。", "正しい答えはどれですか。", "" });
                    choices = new[] { "一番目", "二番目", "三番目", "四番目" };
                }
                else if (slot.Language == Language.Third)
                {
                    lines.AddRange(new[] { Topics[slot.Number - 1], "Esta es la pregunta de ejemplo número " + slot.Number + ".", "¿Cuál es la respuesta correcta?", "" });
                    choices = new[] { "Primera", "Segunda", "Tercera", "Cuarta" };
                }
                else
                {
                    lines.AddRange(new[] { Topics[slot.Number - 1], "This is sample question number " + slot.Number + ".", "Which answer is marked correct?", "" });
                    choices = new[] { "First", "Second", "Third", "Fourth" };
                }
                lines.AddRange(choices);
                lines.Add(choices[correct]);
                if (slot.Kind == QuestionKind.GrandFinal && slot.Language == Language.English)
                    lines.Add("Sample clue that points to number " + slot.Number);
                File.WriteAllLines(Path.Combine(folder, slot.FileName), lines, new UTF8Encoding(true));
            }
        }
    }
}

using System;
using System.Globalization;

namespace OtakuJetSet.Game
{
    /// <summary>Every number in the Otaku Jet Set rules, in one place.</summary>
    public static class Rules
    {
        public const int Contestants = 5;
        public const int MaximumAppearances = 3;

        public const int RedRounds = 3;
        public const int QuestionsPerRedRound = 15;
        public static readonly TimeSpan RedRoundTime = TimeSpan.FromSeconds(90);
        public static readonly TimeSpan ValueChangesEvery = TimeSpan.FromSeconds(30);
        public static readonly TimeSpan PlayOrPassTime = TimeSpan.FromSeconds(5);
        public static readonly TimeSpan RedAnswerTime = TimeSpan.FromSeconds(5);

        private static readonly int[][] RoundValues =
        {
            new[] { 250, 500, 750 },
            new[] { 500, 1000, 1500 },
            new[] { 1000, 2000, 3000 }
        };

        public const int BracketPointsToWin = 4;
        public const int QuestionsPerBracketFinal = 7;
        public static readonly TimeSpan BracketAnswerTime = TimeSpan.FromSeconds(10);

        public const int FinalTopics = 9;
        public const int Languages = 3;
        public const int MaximumUsesPerLanguage = 3;
        public static readonly TimeSpan NumberGuessTime = TimeSpan.FromSeconds(5);
        public static readonly TimeSpan FinalAnswerTime = TimeSpan.FromSeconds(15);

        public const int ShortestShowMinutes = 45;
        public const int LongestShowMinutes = 60;
        /// <summary>The steam whistle blows with this much of the panel left.</summary>
        public static readonly TimeSpan PanelTimeAfterWhistle = TimeSpan.FromMinutes(5);

        public static int QuestionValue(int round, TimeSpan elapsed)
        {
            int step = (int)(elapsed.Ticks / ValueChangesEvery.Ticks);
            int[] values = RoundValues[round - 1];
            return values[Math.Max(0, Math.Min(step, values.Length - 1))];
        }

        /// <summary>Panels of this length or longer play the long Grand Final.</summary>
        public const int LongFinalFromMinutes = 55;

        /// <summary>The short Grand Final has less time and fewer points, and starts with three different languages.</summary>
        public static bool IsShortShow(int showMinutes) { return showMinutes < LongFinalFromMinutes; }

        public static int FinalPointsToWin(int showMinutes) { return IsShortShow(showMinutes) ? 3 : 5; }

        public static TimeSpan StandardFinalTime(int showMinutes)
        {
            return TimeSpan.FromMinutes(IsShortShow(showMinutes) ? 8 : 12);
        }

        /// <summary>
        /// The standard Grand Final time, shortened when the show is running late so that the
        /// whistle still blows with five minutes of the panel left.
        /// </summary>
        public static TimeSpan FinalTime(int showMinutes, TimeSpan showTimeLeft)
        {
            TimeSpan standard = StandardFinalTime(showMinutes);
            TimeSpan available = showTimeLeft - PanelTimeAfterWhistle;
            if (available >= standard) return standard;
            TimeSpan minimum = TimeSpan.FromMinutes(1);
            return available > minimum ? available : minimum;
        }

        public static string Yen(int amount)
        {
            return "¥" + amount.ToString("N0", CultureInfo.InvariantCulture);
        }
    }
}

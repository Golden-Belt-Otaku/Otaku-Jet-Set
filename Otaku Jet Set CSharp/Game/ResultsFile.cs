using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace OtakuJetSet.Game
{
    /// <summary>A record of one finished show: what each contestant is owed, and how the show went.</summary>
    public static class ResultsFile
    {
        public static string DefaultFolder
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Otaku Jet Set results"); }
        }

        /// <param name="log">The messages of the show, oldest first.</param>
        public static string Write(string folder, GameSession session, DateTime finished, IEnumerable<string> log)
        {
            var lines = new List<string>
            {
                "Otaku Jet Set results, " + finished.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                "Champion: " + session.Winner.Name,
                "",
                "Prizes and next appearances"
            };
            lines.AddRange(session.Results().OrderByDescending(r => r.IsWinner).Select(r => r.Contestant.Name + ": " + r.Describe() + "."));
            lines.AddRange(new[] { "", "Money at the end of the game (only the champion wins it)" });
            lines.AddRange(session.Contestants.Select(c => c.Name + ": " + Rules.Yen(c.Money)));
            lines.AddRange(new[] { "", "The show, with the time left on the show clock" });
            lines.AddRange(log);
            string path = Path.Combine(folder, finished.ToString("yyyy-MM-dd HHmmss", CultureInfo.InvariantCulture) + ".txt");
            SafeFile.WriteAllText(path, string.Join("\r\n", lines) + "\r\n");
            return path;
        }
    }
}

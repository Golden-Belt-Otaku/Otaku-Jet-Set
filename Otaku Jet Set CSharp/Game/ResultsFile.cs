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
                (session.Setup.Kind == ShowKind.Regular ? "Champion" : ShowDirector.WinnerTitle(session.Setup.Kind)) + ": " + session.Winner.Name,
                "",
                session.Setup.Kind == ShowKind.Regular ? "Prizes and next appearances" : "Prizes"
            };
            lines.AddRange(session.Results().OrderByDescending(r => r.IsWinner).Select(r => r.Contestant.Name + ": " + r.Describe() + "."));
            IList<string> jackpot = session.JackpotNotes();
            if (jackpot.Count > 0)
            {
                lines.AddRange(new[] { "", "The Jet Set Jackpot" });
                lines.AddRange(jackpot);
            }
            if (session.Setup.KeepsMoney)
            {
                lines.AddRange(new[] { "", "Money at the end of the game (" + (session.Setup.Kind == ShowKind.Championship
                    ? "the two Grand Final players win theirs)"
                    : session.JackpotIsFrozen ? "only the champion wins it; the Jet Set Jackpot is frozen)"
                    : "the champion wins theirs; the Grand Final loser's goes into the Jet Set Jackpot)") });
                lines.AddRange(session.Contestants.Select(c => c.Name + ": " + Rules.Yen(c.Money)));
            }
            lines.AddRange(new[] { "", "The show, with the time left on the show clock" });
            lines.AddRange(log);
            string path = Path.Combine(folder, finished.ToString("yyyy-MM-dd HHmmss", CultureInfo.InvariantCulture) + ".txt");
            SafeFile.WriteAllText(path, string.Join("\r\n", lines) + "\r\n");
            return path;
        }
    }
}

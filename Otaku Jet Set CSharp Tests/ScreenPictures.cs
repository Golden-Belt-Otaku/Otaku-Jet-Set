using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OtakuJetSet.Game;
using OtakuJetSet.Screens;

namespace OtakuJetSet.Tests
{
    /// <summary>Plays a show and saves pictures of the screens, to check the layout by eye.</summary>
    internal static class ScreenPictures
    {
        private static string folder;

        public static void Save(string target)
        {
            folder = target;
            Directory.CreateDirectory(folder);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string samples = Path.Combine(folder, "samples");
            Samples.Write(samples);
            var questions = new QuestionSet();
            questions.Import(Directory.GetFiles(samples));
            Form(new SetupForm(), "setup");
            Form(new QuestionsForm(questions, "Spanish"), "questions");

            var time = new FakeTime();
            var session = new GameSession(new ShowSetup
            {
                Contestants = new[] { "Sakura", "Alexandria Featherstone", "桜木花道", "Max", "Jo & Sam" }
                    .Select((n, i) => new Contestant(n, i + 1, 0, i == 1)).ToList(),
                Questions = questions, NextConvention = "Sample Con, Kansas City", ThirdLanguage = "Spanish"
            }, time);
            string historyFile = Path.Combine(folder, "history.txt");
            using (var host = new HostForm(session, ContestantHistory.Load(historyFile)))
            {
                host.StartPosition = FormStartPosition.Manual;
                host.Location = new Point(-3000, -3000);
                host.Audience.StartPosition = FormStartPosition.Manual;
                host.Audience.Location = new Point(-3000, -3000);
                Shot(host, "01-opening");
                session.StartFirstRound();
                session.Red.Announce(); time.Add(1.5); Shot(host, "02-play-or-pass");
                session.Red.PassTo(session.Contestants[2]); session.Red.FinishedReading(); time.Add(2); Shot(host, "03-answering");
                session.Red.Answer(session.Red.Question.CorrectIndex); Shot(host, "04-correct");
                session.Red.Announce(); session.Red.PlayQuestion(); session.Red.Answer((session.Red.Question.CorrectIndex + 1) % 4); Shot(host, "05-incorrect");
                Form(new OverrideForm(session), "override");
                for (int loser = 0; loser < 3; loser++)
                {
                    if (session.Red.State == RedState.Ready) session.Red.Announce();
                    if (session.Red.State == RedState.Deciding) { session.Red.PlayQuestion(); session.Red.Answer(0); }
                    session.Red.OverrideInTheRed(session.Contestants[new[] { 0, 3, 4 }[loser]]);
                    time.Add(91); session.Update();
                    if (loser == 0) Shot(host, "06-round-over");
                    session.FinishRound();
                }
                Shot(host, "07-upper-order");
                session.StartUpperBracket(session.Contestants[1]);
                session.Bracket.NextQuestion(); Shot(host, "08-bracket-choices");
                session.Bracket.PlayQuestion(); session.Bracket.FinishedReading(); Shot(host, "09-bracket-question");
                session.Bracket.OverrideScores(3, 2); session.Bracket.Answer(session.Bracket.Question.CorrectIndex); Shot(host, "10-bracket-won"); session.FinishBracket();
                session.Bracket.OverrideScores(1, 4); session.FinishBracket();
                Shot(host, "11-next-convention"); session.FinishNextConvention();
                Shot(host, "12-order"); session.ChooseOrder(0);
                Shot(host, "13-languages"); session.ChooseLanguagePriority(QuestionSet.AllLanguages);
                Shot(host, "14-final-first"); session.Final.ChooseFirst(session.Final.Players[0]);
                Shot(host, "15-final-ready");
                session.Final.NextClue(session.FinalTime); session.Final.FinishedReading(); time.Add(1); Shot(host, "16-final-guess");
                session.Final.Guess(4); Shot(host, "17-final-language");
                session.Final.ChooseLanguage(Language.Japanese); session.Final.FinishedReading(); Shot(host, "18-final-japanese");
                session.Final.Answer((session.Final.Question.CorrectIndex + 1) % 4); Shot(host, "19-final-incorrect");
                session.Final.OverrideScores(4, 4); Shot(host, "20-sudden-death");
                session.Final.ChooseSuddenDeathPlayer(session.Final.Players[1]);
                session.Final.Answer(session.Final.Question.CorrectIndex); Shot(host, "21-final-won");
                session.FinishFinal(); Shot(host, "22-champion");
            }
            Console.WriteLine("Saved to " + folder);
        }

        private static void Shot(HostForm host, string name)
        {
            host.RefreshView();
            Picture(host, name + "-host");
            Picture(host.Audience, name + "-audience");
        }

        private static void Form(Form form, string name)
        {
            using (form) Picture(form, name);
        }

        private static void Picture(Form form, string name)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-5000, -5000);
            form.ShowInTaskbar = false;
            if (!form.Visible) form.Show();
            form.Location = new Point(-5000, -5000);
            Application.DoEvents();
            using (var bitmap = new Bitmap(form.Width, form.Height))
            {
                form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
                bitmap.Save(Path.Combine(folder, name + ".png"), ImageFormat.Png);
            }
        }
    }
}

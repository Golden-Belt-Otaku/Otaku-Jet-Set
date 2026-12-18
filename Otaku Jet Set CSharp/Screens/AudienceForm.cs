using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Linq;
using System.Windows.Forms;
using OtakuJetSet.Game;

namespace OtakuJetSet.Screens
{
    /// <summary>The big screen. It only draws the game; it never changes it.</summary>
    [DesignerCategory("")]
    internal sealed class AudienceForm : Form
    {
        // Everything is laid out on a 1600 x 900 canvas and scaled to the window.
        private const float CanvasWidth = 1600;
        private const float CanvasHeight = 900;

        private static readonly Color Gold = Color.FromArgb(255, 215, 0);
        private static readonly Color Night = Color.FromArgb(16, 18, 32);
        private static readonly Color Panel = Color.FromArgb(38, 42, 68);
        private static readonly Color Green = Color.FromArgb(0, 128, 60);
        private static readonly Color Orange = Color.FromArgb(214, 108, 0);
        private static readonly Color Red = Color.FromArgb(196, 24, 36);
        private static readonly Color Dim = Color.FromArgb(150, 154, 178);

        private readonly GameSession session;
        private readonly Image logo = EmbeddedFiles.Logo();
        private Graphics g;

        public AudienceForm(GameSession session)
        {
            this.session = session;
            Text = "Otaku Jet Set: audience screen (F11 for full screen)";
            BackColor = Night;
            DoubleBuffered = true;
            ResizeRedraw = true;
            KeyPreview = true;
            ClientSize = new Size(1120, 630);
            MinimumSize = new Size(480, 300);
            StartPosition = FormStartPosition.Manual;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        /// <summary>Fills the second screen if there is one; otherwise opens as a window.</summary>
        public void Place(Form host)
        {
            Screen hostScreen = Screen.FromControl(host);
            Screen other = Screen.AllScreens.FirstOrDefault(s => !s.Equals(hostScreen));
            SetFullScreen(false);
            Location = (other ?? hostScreen).WorkingArea.Location;
            if (other != null) SetFullScreen(true);
        }

        /// <summary>Moves to a projector that was connected late, and stops covering the host's screen when it is gone.</summary>
        public void FollowDisplays(Form host)
        {
            bool onHostScreen = Screen.FromControl(this).Equals(Screen.FromControl(host));
            if (onHostScreen && (Screen.AllScreens.Length > 1 || IsFullScreen)) Place(host);
        }

        /// <summary>Gets the keys pressed while this window is active, so that a click on it does not disable the host's keys.</summary>
        internal Func<Keys, bool, bool> HostKeys;

        internal static bool IsRepeat(Message message) { return ((long)message.LParam & 0x40000000) != 0; }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F11 && IsRepeat(msg)) return true;
            if (keyData != Keys.F11 && HostKeys != null && HostKeys(keyData, IsRepeat(msg))) return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        public bool IsFullScreen { get { return FormBorderStyle == FormBorderStyle.None; } }

        public void SetFullScreen(bool fullScreen)
        {
            WindowState = FormWindowState.Normal;
            FormBorderStyle = fullScreen ? FormBorderStyle.None : FormBorderStyle.Sizable;
            if (fullScreen) WindowState = FormWindowState.Maximized;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F11) SetFullScreen(!IsFullScreen);
            else if (e.KeyCode == Keys.Escape && IsFullScreen) SetFullScreen(false);
            base.OnKeyDown(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            SetFullScreen(!IsFullScreen);
            base.OnDoubleClick(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Closing the window only hides it, so the host can bring it back.
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) logo.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            g = e.Graphics;
            float scale = Math.Min(ClientSize.Width / CanvasWidth, ClientSize.Height / CanvasHeight);
            if (scale <= 0) return;
            g.TranslateTransform((ClientSize.Width - CanvasWidth * scale) / 2, (ClientSize.Height - CanvasHeight * scale) / 2);
            g.ScaleTransform(scale, scale);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            switch (session.Phase)
            {
                case ShowPhase.InTheRed: DrawRed(session.Red); break;
                case ShowPhase.UpperBracketOrder:
                    DrawTitle("Upper Bracket Final", "Play or Pass", "");
                    DrawPlayers(session.UpperBracketPlayers, c => null, c => Panel);
                    break;
                case ShowPhase.UpperBracket:
                case ShowPhase.LowerBracket: DrawBracket(session.Bracket); break;
                case ShowPhase.NextConvention:
                    DrawTitle("The next Otaku Jet Set", session.Setup.NextConvention, "");
                    DrawPlayers(new[] { session.UpperWinner, session.LowerWinner }, c => null, c => Panel);
                    break;
                case ShowPhase.ChoosingOrder:
                    DrawTitle("Grand Final order", "A   B   C", session.OrderChooser.Name + " chooses");
                    break;
                case ShowPhase.ChoosingLanguages:
                    DrawTitle("Sudden death languages", session.OrderChooser.Name + " chooses",
                        string.Join("   ", QuestionSet.AllLanguages.Select(session.NameOf)));
                    break;
                case ShowPhase.GrandFinal: DrawFinal(session.Final); break;
                case ShowPhase.Finished:
                    DrawTitle(ShowDirector.WinnerTitle(session.Setup.Kind), session.Winner.Name, WinnerPrize());
                    break;
                default:
                    g.Clear(Gold);
                    g.DrawImage(logo, FitInside(logo.Size, new RectangleF(200, 200, 1200, 500)));
                    break;
            }
        }

        private string WinnerPrize()
        {
            ContestantResult winner = session.Results().First(r => r.IsWinner);
            if (session.Setup.Kind == ShowKind.Semifinal) return "Goes to the championship";
            if (session.Setup.Kind == ShowKind.Championship) return "The Jet Set Jackpot and their score: " + Rules.Yen(winner.Cash);
            return "Convention admission and " + Rules.Yen(winner.ScoreCash) + (winner.Retires ? ". Retires undefeated" : "");
        }

        private static RectangleF FitInside(Size size, RectangleF area)
        {
            float scale = Math.Min(area.Width / size.Width, area.Height / size.Height);
            float width = size.Width * scale, height = size.Height * scale;
            return new RectangleF(area.X + (area.Width - width) / 2, area.Y + (area.Height - height) / 2, width, height);
        }

        private void DrawTitle(string heading, string main, string footer)
        {
            g.DrawImage(logo, FitInside(logo.Size, new RectangleF(600, 40, 400, 110)));
            Write(heading, new RectangleF(100, 190, 1400, 90), 52, Gold);
            Write(main, new RectangleF(100, 290, 1400, 210), 110, Color.White);
            Write(footer, new RectangleF(100, 510, 1400, 90), 46, Color.White);
        }

        // ---- In the Red ----

        private void DrawRed(InTheRedRound round)
        {
            Fact("Round", round.Number.ToString(), 40);
            if (round.KeepsMoney)
                Fact("Question value", Rules.Yen(round.State == RedState.Deciding || round.State == RedState.Reading ||
                    round.State == RedState.Answering ? round.ValueAtStake : round.CurrentValue), 430);
            else Fact("Tournament of Champions", "Semifinal", 430);
            Fact("Time", ShowDirector.Clock(round.RoundClock.Remaining), 820);
            Fact("Questions left", round.QuestionsLeft.ToString(), 1210);

            bool showQuestion = round.Answerer != null && round.Question != null;
            string waiting = round.State == RedState.Deciding ? round.Question.Topic + "\n" + round.Controller.Name + ": play or pass?"
                : round.State == RedState.Over ? "Round over" : "In the Red";
            DrawQuestionArea(round, showQuestion, waiting, new RectangleF(40, 170, 1520, 490));

            DrawPlayers(session.Contestants, c => null, c =>
                !c.IsActive ? Night
                : IsAsking(round.State) && c == round.Answerer && round.WasPassed ? Orange
                : IsAsking(round.State) && c == round.Controller ? Green
                : c == round.InTheRed ? Red : Panel);
        }

        private static bool IsAsking(RedState state)
        {
            return state == RedState.Deciding || state == RedState.Reading || state == RedState.Answering;
        }

        // ---- Bracket finals ----

        private void DrawBracket(BracketFinal match)
        {
            Write((match.IsUpper ? "Upper" : "Lower") + " Bracket Final: first to " + Rules.BracketPointsToWin,
                new RectangleF(40, 40, 1520, 90), 52, Gold);
            var area = new RectangleF(40, 170, 1520, 490);
            if (match.State == BracketState.Won) DrawOutcome(match, match.Winner.Name + " wins!", area);
            else if (match.State == BracketState.Deciding)
            {
                Write(match.Controller.Name + ": play or pass?", new RectangleF(40, 190, 1520, 150), 70, Color.White);
                DrawChoices(match, new RectangleF(40, 400, 1520, 150));
            }
            else DrawQuestionArea(match, match.Answerer != null && match.Question != null, "Play or Pass", area);

            bool asking = match.State == BracketState.Deciding || match.State == BracketState.Reading || match.State == BracketState.Answering;
            DrawPlayers(match.Players, c => match.ScoreOf(c), c => !asking ? Panel
                : c == match.Answerer && c != match.Controller ? Orange : c == match.Controller ? Green : Panel);
        }

        // ---- Grand Final ----

        private void DrawFinal(GrandFinal final)
        {
            TimeSpan time = final.ClockStarted ? final.FinalClock.Remaining : session.FinalTime;
            Fact(final.WhistleBlown ? "Steam whistle" : "Time", ShowDirector.Clock(time), 40);
            for (int i = 0; i < Rules.Languages; i++)
            {
                Language language = QuestionSet.AllLanguages[i];
                Fact(session.NameOf(language), final.UsesOf(language) + " of " + Rules.MaximumUsesPerLanguage, 430 + i * 390);
            }

            const float boxWidth = 210, boxHeight = 154, gap = 14;
            for (int number = 1; number <= Rules.FinalTopics; number++)
            {
                int row = (number - 1) / 3, column = (number - 1) % 3;
                var box = new RectangleF(40 + column * (boxWidth + gap), 170 + row * (boxHeight + gap), boxWidth, boxHeight);
                bool open = final.IsOpened(number);
                bool current = open && final.Topic != null && final.Topic.Number == number && final.State != FinalState.Revealed;
                Fill(box, open ? current ? Green : Night : Panel, Gold);
                if (open) Write(final.TopicAt(number).Name, Shrink(box, 10), 32, current ? Color.White : Dim);
                else if (session.Setup.ShowTopicNames)
                {
                    Write(number.ToString(), new RectangleF(box.X, box.Y + 6, box.Width, 64), 44, Gold);
                    Write(final.TopicAt(number).Name, new RectangleF(box.X + 10, box.Y + 72, box.Width - 20, 74), 26, Color.White);
                }
                else Write(number.ToString(), box, 84, Gold);
            }

            var side = new RectangleF(730, 170, 830, 490);
            switch (final.State)
            {
                case FinalState.ReadingClue:
                case FinalState.Guessing:
                    Write(final.Controller.Name + ", pick the number", new RectangleF(side.X, side.Y, side.Width, 80), 44, Gold);
                    Write(final.Topic.Clue, new RectangleF(side.X, side.Y + 90, side.Width, 260), 56, Color.White);
                    DrawTurnClock(final, new RectangleF(side.X, side.Y + 370, side.Width, 110));
                    break;
                case FinalState.ChoosingLanguage:
                    Write(final.GuessWasCorrect ? "Correct!" : "It was number " + final.Topic.Number,
                        new RectangleF(side.X, side.Y, side.Width, 110), 60, final.GuessWasCorrect ? Color.LightGreen : Gold);
                    Write(final.Topic.Name, new RectangleF(side.X, side.Y + 130, side.Width, 160), 64, Color.White);
                    Write(final.LanguageChooser.Name + " chooses the language", new RectangleF(side.X, side.Y + 320, side.Width, 110), 44, Color.White);
                    break;
                case FinalState.Reading:
                case FinalState.Answering:
                case FinalState.Revealed:
                    DrawQuestionArea(final, final.Question != null, "The Nine Topics", side);
                    break;
                case FinalState.ChoosingSuddenDeathPlayer:
                    DrawOutcome(final, "Sudden death", side);
                    break;
                case FinalState.Won:
                    DrawOutcome(final, final.Winner.Name + " wins!", side);
                    break;
                default:
                    Write("The Nine Topics\nFirst to " + final.PointsToWin, side, 80, Color.White);
                    break;
            }

            bool playing = final.State >= FinalState.ReadingClue && final.State <= FinalState.Answering;
            DrawPlayers(final.Players, c => final.ScoreOf(c), c => playing && c == final.Controller ? Green : Panel);
        }

        // ---- Shared pieces ----

        private void DrawQuestionArea(Stage stage, bool showQuestion, string waiting, RectangleF area)
        {
            if (!showQuestion)
            {
                Write(waiting, new RectangleF(area.X, area.Y, area.Width, area.Height - 120), 84, Color.White);
                DrawTurnClock(stage, new RectangleF(area.X, area.Bottom - 120, area.Width, 110));
                return;
            }
            Question question = stage.Question;
            Write(question.Topic, new RectangleF(area.X, area.Y, area.Width - 130, 56), 34, Gold);
            DrawTurnClock(stage, new RectangleF(area.Right - 120, area.Y - 8, 120, 76));
            Write(question.Text, new RectangleF(area.X, area.Y + 66, area.Width, 200), 46, Color.White);
            DrawChoices(stage, new RectangleF(area.X, area.Y + 280, area.Width, area.Height - 280));
        }

        /// <summary>Announces how a match ended, above the answer that decided it.</summary>
        private void DrawOutcome(Stage stage, string outcome, RectangleF area)
        {
            if (!stage.WasCorrect.HasValue)
            {
                Write(outcome, area, 90, Gold);
                return;
            }
            Write(outcome, new RectangleF(area.X, area.Y - 8, area.Width, 110), 80, Gold);
            Write(stage.Question.Text, new RectangleF(area.X, area.Y + 112, area.Width, 156), 40, Color.White);
            DrawChoices(stage, new RectangleF(area.X, area.Y + 280, area.Width, area.Height - 280));
        }

        private void DrawTurnClock(Stage stage, RectangleF area)
        {
            if (stage.TurnClock.IsRunning)
                Write(((int)Math.Ceiling(stage.TurnClock.Remaining.TotalSeconds)).ToString(), area, 64, Gold);
            else if (stage.TimedOut) Write("Time!", area, 44, Color.FromArgb(255, 120, 120));
        }

        private void DrawChoices(Stage stage, RectangleF area)
        {
            IList<string> choices = stage.Question.Choices;
            int rows = (choices.Count + 1) / 2;
            const float gap = 14;
            float width = (area.Width - gap) / 2;
            float height = Math.Min(150, (area.Height - gap * (rows - 1)) / rows);
            for (int i = 0; i < choices.Count; i++)
            {
                var box = new RectangleF(area.X + i % 2 * (width + gap), area.Y + i / 2 * (height + gap), width, height);
                Color color = !stage.WasCorrect.HasValue ? Panel
                    : i == stage.Question.CorrectIndex ? Green : i == stage.ChosenAnswer ? Red : Panel;
                Fill(box, color, Gold);
                string prefix = choices.Count == 4 ? (char)('A' + i) + ". " : "";
                Write(prefix + choices[i], Shrink(box, 12), 40, Color.White);
            }
        }

        private void DrawPlayers(IEnumerable<Contestant> contestants, Func<Contestant, int?> points, Func<Contestant, Color> color)
        {
            List<Contestant> list = contestants.ToList();
            const float gap = 20;
            float width = Math.Min(600, (1520 - gap * (list.Count - 1)) / list.Count);
            float x = (CanvasWidth - width * list.Count - gap * (list.Count - 1)) / 2;
            foreach (Contestant contestant in list)
            {
                var box = new RectangleF(x, 690, width, 180);
                Fill(box, color(contestant), contestant.IsActive ? Gold : Dim);
                Color text = contestant.IsActive ? Color.White : Dim;
                Write(contestant.Name + (contestant.IsChampion ? " ★" : ""), new RectangleF(box.X + 10, box.Y + 8, box.Width - 20, 78), 42, text);
                int? score = points(contestant);
                string money = !contestant.IsActive ? "Eliminated" : session.Setup.KeepsMoney ? Rules.Yen(contestant.Money) : "";
                if (score.HasValue)
                {
                    Write(score.Value.ToString(), new RectangleF(box.X, box.Y + 82, box.Width / 2, 94), 72, Gold);
                    Write(money, new RectangleF(box.X + box.Width / 2, box.Y + 88, box.Width / 2 - 10, 80), 40, text);
                }
                else Write(money, new RectangleF(box.X + 10, box.Y + 88, box.Width - 20, 80), 46, contestant.IsActive ? Gold : Dim);
                x += width + gap;
            }
        }

        private void Fact(string caption, string value, float x)
        {
            var box = new RectangleF(x, 24, 350, 122);
            Fill(box, Panel, Gold);
            Write(caption, new RectangleF(box.X + 8, box.Y + 6, box.Width - 16, 38), 24, Dim);
            Write(value, new RectangleF(box.X + 8, box.Y + 42, box.Width - 16, 78), 56, Color.White);
        }

        private void Fill(RectangleF box, Color fill, Color border)
        {
            using (var brush = new SolidBrush(fill)) g.FillRectangle(brush, box);
            using (var pen = new Pen(border, 3)) g.DrawRectangle(pen, box.X, box.Y, box.Width, box.Height);
        }

        private static RectangleF Shrink(RectangleF box, float by)
        {
            return new RectangleF(box.X + by, box.Y + by / 2, box.Width - 2 * by, box.Height - by);
        }

        /// <summary>Centres the text, reducing its size until it fits the box without splitting a word.</summary>
        private void Write(string text, RectangleF box, float largest, Color color)
        {
            if (string.IsNullOrEmpty(text)) return;
            using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (var brush = new SolidBrush(color))
            {
                string longestWord = text.Split(' ', '\n').OrderByDescending(w => w.Length).First();
                bool spaced = longestWord.All(c => c < 0x2E80); // Japanese text may wrap anywhere.
                for (float size = largest; ; size *= 0.92f)
                {
                    using (var font = new Font("Segoe UI", size, FontStyle.Bold, GraphicsUnit.Pixel))
                    {
                        SizeF needed = g.MeasureString(text, font, new SizeF(box.Width, 100000), format);
                        bool fits = needed.Height <= box.Height &&
                            (!spaced || g.MeasureString(longestWord, font).Width <= box.Width);
                        if (!fits && size > 12) continue;
                        g.DrawString(text, font, brush, box, format);
                        return;
                    }
                }
            }
        }
    }
}

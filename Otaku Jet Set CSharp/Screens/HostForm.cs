using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OtakuJetSet.Game;

namespace OtakuJetSet.Screens
{
    internal sealed partial class HostForm : Form
    {
        private static readonly Color UpColor = Color.FromArgb(0, 128, 60);
        private static readonly Color PassedColor = Color.FromArgb(214, 108, 0);
        private static readonly Color RedColor = Color.FromArgb(196, 24, 36);
        private static readonly Color CorrectColor = Color.FromArgb(200, 240, 208);
        private static readonly TimeSpan ClickGuard = TimeSpan.FromMilliseconds(350);

        private readonly GameSession session;
        private readonly ShowDirector director;
        private readonly ContestantHistory history;
        private readonly AudienceForm audience;
        private readonly GameAudio audio = new GameAudio();
        private readonly Button[] options;
        private readonly Button[] answers;
        private HostStep step = new HostStep();
        private string stepKey;
        private readonly Stopwatch sinceStepChanged = Stopwatch.StartNew();
        private bool resultsSaved;

        public HostForm(GameSession session, ContestantHistory history)
        {
            InitializeComponent();
            this.session = session;
            this.history = history;
            options = new[] { btnOption1, btnOption2, btnOption3, btnOption4, btnOption5, btnOption6, btnOption7, btnOption8, btnOption9 };
            answers = new[] { btnAnswer1, btnAnswer2, btnAnswer3, btnAnswer4 };
            for (int i = 0; i < options.Length; i++)
            {
                int index = i;
                options[i].Click += (s, e) => RunOption(index);
            }
            for (int i = 0; i < answers.Length; i++)
            {
                int index = i;
                answers[i].Click += (s, e) => RunAnswer(index);
            }
            foreach (Contestant contestant in session.Contestants)
                playersView.Items.Add(new ListViewItem(new[] { contestant.Name + (contestant.IsChampion ? " ★" : ""), "", "", "" }) { Tag = contestant });

            director = new ShowDirector(session);
            director.OpeningStarted += audio.PlayTheme;
            session.Cue += audio.Play;
            session.Logged += AddToLog;
            audience = new AudienceForm(session);
            RefreshView();
        }

        internal AudienceForm Audience { get { return audience; } }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ScreenFit.KeepOnScreen(this);
            // List columns are the one thing that WinForms does not scale with the display.
            foreach (ColumnHeader column in playersView.Columns) column.Width = column.Width * DeviceDpi / 96;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            audience.Place(this);
            audience.Show();
            Activate();
            gameTimer.Start();
        }

        private void AddToLog(string message)
        {
            logList.Items.Insert(0, ShowDirector.Clock(session.ShowClock.Remaining) + "  " + message);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            session.Update();
            RefreshView();
        }

        // ---- Host actions ----

        /// <summary>
        /// When a clock changes the step at the same moment as a click, the button under the mouse may
        /// suddenly mean something else. Clicks right after a change are therefore ignored; this also
        /// stops an accidental double click from doing two things.
        /// </summary>
        private bool IsGuarded { get { return sinceStepChanged.Elapsed < ClickGuard; } }

        private void Run(HostAction action)
        {
            if (action == null || !action.Enabled || IsGuarded) return;
            action.Run();
            RefreshView();
            if (session.Phase == ShowPhase.Finished) FinishShow();
        }

        private void RunOption(int index)
        {
            if (index < step.Options.Count) Run(step.Options[index]);
        }

        private void RunAnswer(int index)
        {
            if (!step.CanAnswer) return;
            director.Answer(index);
            RefreshView();
        }

        private void btnMain_Click(object sender, EventArgs e) { Run(step.Main); }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (session.IsPaused) session.Resume(); else session.Pause();
            RefreshView();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            if (session.Stage != null) session.Stage.Undo();
            RefreshView();
        }

        private void btnOverride_Click(object sender, EventArgs e)
        {
            // The game clocks wait while the operator makes a correction.
            bool wasPaused = session.IsPaused;
            session.Pause();
            session.Update(); // Rule on a clock that has just run out before the dialog copies the scores.
            RefreshView();
            using (var dialog = new OverrideForm(session)) dialog.ShowDialog(this);
            if (!wasPaused) session.Resume();
            session.Update();
            RefreshView();
        }

        private void btnAudience_Click(object sender, EventArgs e)
        {
            if (audience.Visible) audience.SetFullScreen(!audience.IsFullScreen);
            else audience.Show();
            Activate();
        }

        private void btnStopSound_Click(object sender, EventArgs e) { audio.Stop(); }
        private void btnWhistle_Click(object sender, EventArgs e) { audio.Play(SoundCue.SteamWhistle); }

        private void FinishShow()
        {
            if (resultsSaved) return;
            resultsSaved = true;
            audio.PlayTheme();
            try
            {
                history.Record(session.Results());
                AddToLog("Saved the contestants' appearances to " + history.FilePath + ".");
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "The contestants' appearances could not be saved. Please write them down.\n\n" + error.Message,
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // A key held down repeats; only the first press counts.
            bool isRepeat = ((long)msg.LParam & 0x40000000) != 0;
            if (isRepeat && (keyData == Keys.Space || keyData == Keys.Enter || keyData == Keys.F11 || keyData == (Keys.Control | Keys.Z) ||
                (keyData >= Keys.A && keyData <= Keys.Z) || (keyData >= Keys.D0 && keyData <= Keys.D9) ||
                (keyData >= Keys.NumPad0 && keyData <= Keys.NumPad9))) return true;
            if (keyData == Keys.Space) { Run(step.Main); return true; }
            if (keyData == Keys.F11) { btnAudience_Click(this, EventArgs.Empty); return true; }
            if (keyData == Keys.P) { btnPause_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Control | Keys.Z)) { btnUndo_Click(this, EventArgs.Empty); return true; }
            if (keyData >= Keys.A && keyData <= Keys.D) { RunAnswer(keyData - Keys.A); return true; }
            if (keyData >= Keys.D1 && keyData <= Keys.D9) { RunOption(keyData - Keys.D1); return true; }
            if (keyData >= Keys.NumPad1 && keyData <= Keys.NumPad9) { RunOption(keyData - Keys.NumPad1); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && session.ShowClock.IsRunning && session.Phase != ShowPhase.Finished &&
                MessageBox.Show(this, "The show is still running. End it without a winner?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            gameTimer.Stop();
            audience.Dispose();
            audio.Dispose();
            base.OnFormClosed(e);
        }

        // ---- Display ----

        internal void RefreshView()
        {
            step = director.CurrentStep();
            string key = step.Title + "|" + (step.Main == null ? "" : step.Main.Text) + "|" +
                string.Join("|", step.Options.Select(o => o.Text));
            if (key != stepKey)
            {
                stepKey = key;
                sinceStepChanged.Restart();
            }

            lblTitle.Text = step.Title;
            ScreenFit.SetText(lblPrompt, step.Prompt, 12.5f);
            ShowButton(btnMain, step.Main);
            for (int i = 0; i < options.Length; i++)
                ShowButton(options[i], i < step.Options.Count ? step.Options[i] : null);

            Stage stage = session.Stage;
            ShowQuestion(stage);
            ShowClocks(stage);
            ShowPlayers();

            btnPause.Text = session.IsPaused ? "Resume clocks (P)" : "Pause clocks (P)";
            btnPause.BackColor = session.IsPaused ? Color.Gold : SystemColors.Control;
            btnPause.Enabled = stage != null;
            btnUndo.Enabled = stage != null && stage.CanUndo;
            btnOverride.Enabled = session.Phase != ShowPhase.Finished;
            audience.Invalidate();
        }

        private static void ShowButton(Button button, HostAction action)
        {
            button.Visible = action != null;
            button.Text = action == null ? "" : action.Text.Replace("&", "&&");
            button.Enabled = action != null && action.Enabled;
        }

        private void ShowQuestion(Stage stage)
        {
            Question question = stage == null ? null : stage.Question;
            lblTopic.Text = question == null ? "" : question.Topic;
            ScreenFit.SetText(lblQuestion, question == null ? step.Details : question.Text, 15);
            for (int i = 0; i < answers.Length; i++)
            {
                Button button = answers[i];
                bool used = question != null && i < question.Choices.Count;
                button.Visible = used;
                if (!used) continue;
                bool isCorrect = i == question.CorrectIndex;
                button.Text = ((char)('A' + i) + ". " + question.Choices[i] + (isCorrect ? "  ✔" : "")).Replace("&", "&&");
                button.Enabled = step.CanAnswer;
                button.BackColor = isCorrect ? CorrectColor
                    : stage.WasCorrect.HasValue && stage.ChosenAnswer == i ? Color.MistyRose : SystemColors.Control;
            }
        }

        private void ShowClocks(Stage stage)
        {
            TimeSpan showLeft = session.ShowClock.Remaining;
            lblShowClock.Text = "Show " + ShowDirector.Clock(showLeft);
            lblShowClock.ForeColor = showLeft <= Rules.PanelTimeAfterWhistle ? RedColor : SystemColors.ControlText;

            string main = "";
            if (session.Red != null) main = "Round " + ShowDirector.Clock(session.Red.RoundClock.Remaining);
            else if (session.Final != null)
                main = "Final " + ShowDirector.Clock(session.Final.ClockStarted ? session.Final.FinalClock.Remaining : session.FinalTime);
            lblMainClock.Text = session.IsPaused ? "PAUSED " + main : main;

            lblTurnClock.Text = stage == null ? "" : stage.TurnClock.IsRunning
                ? Math.Ceiling(stage.TurnClock.Remaining.TotalSeconds).ToString("0")
                : stage.TimedOut ? "Time!" : "";
        }

        private void ShowPlayers()
        {
            foreach (ListViewItem item in playersView.Items)
            {
                var contestant = (Contestant)item.Tag;
                string status = "";
                Color back = playersView.BackColor;
                InTheRedRound red = session.Red;
                if (!contestant.IsActive) status = "Out, round " + contestant.EliminatedInRound;
                else if (red != null)
                {
                    bool asking = red.State == RedState.Deciding || red.State == RedState.Reading || red.State == RedState.Answering;
                    if (contestant == red.InTheRed) { status = "In the red"; back = RedColor; }
                    if (asking && contestant == red.Controller) { status = "Up"; back = UpColor; }
                    if (asking && red.WasPassed && contestant == red.Answerer) { status = "Passed to"; back = PassedColor; }
                }
                else
                {
                    Contestant controller = session.Bracket != null ? session.Bracket.Answerer ?? session.Bracket.Controller
                        : session.Final != null ? session.Final.Controller : null;
                    if (contestant == controller) { status = "Up"; back = UpColor; }
                }

                SetCell(item, 1, Rules.Yen(contestant.Money));
                SetCell(item, 2, PointsOf(contestant));
                SetCell(item, 3, status);
                Color fore = back == playersView.BackColor ? (contestant.IsActive ? SystemColors.WindowText : SystemColors.GrayText) : Color.White;
                if (item.BackColor != back) item.BackColor = back;
                if (item.ForeColor != fore) item.ForeColor = fore;
            }
        }

        private string PointsOf(Contestant contestant)
        {
            if (session.Bracket != null && session.Bracket.Players.Contains(contestant)) return session.Bracket.ScoreOf(contestant).ToString();
            if (session.Final != null && session.Final.Players.Contains(contestant)) return session.Final.ScoreOf(contestant).ToString();
            return "";
        }

        private static void SetCell(ListViewItem item, int column, string text)
        {
            if (item.SubItems[column].Text != text) item.SubItems[column].Text = text;
        }
    }
}

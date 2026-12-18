using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Win32;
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
        /// <summary>For keys that were meant for the step before, when a clock has just brought up a choice.</summary>
        private static readonly TimeSpan LateKeyGuard = TimeSpan.FromMilliseconds(1200);

        private readonly GameSession session;
        private readonly ShowDirector director;
        private readonly ContestantHistory history;
        private readonly Season season;
        private readonly ShowJournal journal;
        private readonly AudienceForm audience;
        private readonly GameAudio audio = new GameAudio();
        private readonly Button[] options;
        private readonly Button[] answers;
        private HostStep step = new HostStep();
        private string stepKey;
        private readonly Stopwatch sinceStepChanged = Stopwatch.StartNew();
        private TimeSpan guard = ClickGuard;
        private bool showFinished;
        private bool isLoaded;
        private string resultsPath;
        private bool isEnding;

        /// <param name="journal">Null when progress is not saved.</param>
        /// <param name="log">The messages of a resumed show, oldest first.</param>
        /// <param name="season">Null when the jackpot and the number of champions are not kept.</param>
        public HostForm(GameSession session, ContestantHistory history, ShowJournal journal = null, IEnumerable<string> log = null,
            Season season = null)
        {
            InitializeComponent();
            this.session = session;
            this.history = history;
            this.season = season;
            this.journal = journal;
            if (session.Setup.IsRehearsal) Text += " - REHEARSAL, nothing is saved";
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
            director.EndRequested += EndShow;
            session.Cue += audio.Play;
            session.Logged += AddToLog;
            foreach (string message in log ?? new string[0]) logList.Items.Insert(0, message);
            if (journal != null)
                journal.Failed += error => AddToLog("WARNING: progress is no longer saved, so this show cannot be resumed after a crash. " + error);
            audience = new AudienceForm(session) { HostKeys = HandleKey };
            RefreshView();
        }

        internal AudienceForm Audience { get { return audience; } }
        /// <summary>The host pressed End Show, so the whole program closes and not just this window.</summary>
        internal bool ShowEnded { get; private set; }

        /// <summary>For a new show only: a resumed show already has a running clock.</summary>
        internal void StartShow()
        {
            director.StartShow();
            RefreshView();
        }

        private void EndShow()
        {
            // The button says what it does, so only ask when closing would lose the prizes.
            if (resultsPath == null && !MayCloseResults()) return;
            isEnding = true;
            Close();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ScreenFit.KeepOnScreen(this);
            // List columns are the one thing that WinForms does not scale with the display.
            foreach (ColumnHeader column in playersView.Columns) column.Width = column.Width * DeviceDpi / 96;
            isLoaded = true;
            playTable.Resize += (s, args) => FitRows();
            FitRows();
        }

        /// <summary>
        /// On a small or strongly scaled screen every row gives up some height, so that the question stays
        /// readable. The results at the end get the rows that are no longer used.
        /// </summary>
        private void FitRows()
        {
            if (!isLoaded) return;
            const int clockRow = 3, questionRow = 4;
            float[] full = { 116, 58, 150, 34, 0, 58, 58 };
            float scale = DeviceDpi / 96f;
            float share = Math.Max(0.5f, Math.Min(1, (playTable.Height / scale - 130 - full[clockRow]) / (full.Sum() - full[clockRow])));
            bool resultsOnly = session.Phase == ShowPhase.Finished;
            for (int row = 0; row < full.Length; row++)
            {
                if (row == questionRow) continue;
                float height = resultsOnly && row > 1 ? 0 : full[row] * (row == clockRow ? 1 : share) * scale;
                if (Math.Abs(playTable.RowStyles[row].Height - height) > 0.5f) playTable.RowStyles[row].Height = height;
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            audience.Place(this);
            audience.Show();
            Activate();
            gameTimer.Start();
            SystemEvents.DisplaySettingsChanged += DisplaysChanged;
            if (session.Phase == ShowPhase.Finished) FinishShow(); // Resumed between crowning and saving.
        }

        private void DisplaysChanged(object sender, EventArgs e)
        {
            // Later, so that the list of screens is up to date.
            if (IsHandleCreated) BeginInvoke(new Action(() => { if (audience.Visible) audience.FollowDisplays(this); }));
        }

        private void AddToLog(string message)
        {
            logList.Items.Insert(0, ShowDirector.Clock(session.ShowClock.Remaining) + "  " + message);
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            session.Tick();
            RefreshView();
        }

        // ---- Host actions ----

        /// <summary>
        /// When a clock changes the step at the same moment as a click, the button under the mouse may
        /// suddenly mean something else. Clicks right after a change are therefore ignored; this also
        /// stops an accidental double click from doing two things.
        /// </summary>
        private bool IsGuarded { get { return sinceStepChanged.Elapsed < guard; } }

        private void Run(HostAction action)
        {
            if (action == null || !action.Enabled || IsGuarded) return;
            if (action.Confirm != null && !Confirm(action.Confirm)) return;
            action.Run();
            if (IsDisposed) return; // End Show closed this window.
            RefreshView();
            guard = ClickGuard; // The host brought up this step, so no late key is expected.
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
            session.Do(session.IsPaused ? "resume" : "pause");
            RefreshView();
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            session.Do("undo");
            RefreshView();
            guard = ClickGuard;
        }

        private void btnOverride_Click(object sender, EventArgs e)
        {
            WithClocksPaused(() =>
            {
                RefreshView();
                using (var dialog = new OverrideForm(session)) dialog.ShowDialog(this);
            });
        }

        /// <summary>The game clocks wait while a question to the operator is on the screen.</summary>
        private void WithClocksPaused(Action ask)
        {
            bool wasPaused = session.IsPaused;
            if (!wasPaused) session.Do("pause"); // Also rules on a clock that has just run out.
            ask();
            if (!wasPaused) session.Do("resume");
            session.Tick();
            RefreshView();
        }

        private void btnAudience_Click(object sender, EventArgs e)
        {
            if (audience.Visible) audience.SetFullScreen(!audience.IsFullScreen);
            else audience.Show();
            if (Screen.AllScreens.Length > 1) audience.FollowDisplays(this);
            Activate();
        }

        private void btnStopSound_Click(object sender, EventArgs e) { audio.Stop(); }
        private void btnWhistle_Click(object sender, EventArgs e) { audio.Play(SoundCue.SteamWhistle); }

        private void FinishShow()
        {
            if (showFinished) return;
            showFinished = true;
            audio.PlayTheme();
            if (session.Setup.IsRehearsal)
            {
                AddToLog("Rehearsal: nothing was saved.");
                return;
            }
            SaveResults();
            if (session.Setup.Kind != ShowKind.Regular)
            {
                // A tournament show changes nobody's appearances and leaves the jackpot as it is.
                AddToLog("Tournament show: the appearances and the jackpot are left as they were.");
                if (journal != null) journal.Delete();
                return;
            }
            // Deleted at once, so that a resumed show cannot be recorded twice. It is kept as the last copy
            // when the appearances could not be stored anywhere.
            if (SaveHistory() && journal != null) journal.Delete();
            SaveSeason();
        }

        /// <summary>Adds the Grand Final loser's money to the Jet Set Jackpot and counts a new champion.</summary>
        private void SaveSeason()
        {
            if (season == null) return;
            while (true)
            {
                try
                {
                    season.Record(session);
                    AddToLog("Saved the jackpot to " + season.FilePath + ". " + season.Describe() + ".");
                    return;
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is FormatException)
                {
                    if (MessageBox.Show(this, "The Jet Set Jackpot could not be saved. If the file is open in another program, " +
                        "close it and retry.\n\nIf you cancel, correct the file in Notepad after the show: the jackpot is now " +
                        Rules.Yen(session.JackpotAfter) + " and " + session.ChampionsAfter + " champions have been crowned.\n\n" +
                        season.FilePath + "\n\n" + error.Message, Text, MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) == DialogResult.Retry) continue;
                    AddToLog("The jackpot was NOT saved. It is now " + Rules.Yen(session.JackpotAfter) + ", with " +
                        session.ChampionsAfter + " champions crowned.");
                    return;
                }
            }
        }

        private bool SaveHistory()
        {
            IList<ContestantResult> results = session.Results();
            while (true)
            {
                try
                {
                    history.Record(results, session.Setup.CountedBlind);
                    AddToLog("Saved the contestants' appearances to " + history.FilePath + ".");
                    return true;
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
                {
                    if (MessageBox.Show(this, "The contestants' appearances could not be saved. If the file is open in another program, " +
                        "close it and retry.\n\nIf you cancel, they go into a separate file that is added to the history later.\n\n" +
                        error.Message, Text, MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) == DialogResult.Retry) continue;
                }
                try
                {
                    AddToLog("Saved the contestants' appearances separately to " + history.RecordAside(results, session.Setup.CountedBlind) + ".");
                    return true;
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "The contestants' appearances could not be saved. Please write them down.\n\n" + error.Message,
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
        }

        private void SaveResults()
        {
            while (resultsPath == null)
            {
                try
                {
                    resultsPath = ResultsFile.Write(ResultsFile.DefaultFolder, session, DateTime.Now, logList.Items.Cast<string>().Reverse());
                    AddToLog("Saved the prizes to " + resultsPath + ".");
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
                {
                    if (MessageBox.Show(this, "The list of prizes could not be saved. If you cancel, please write it down.\n\n" + error.Message,
                        Text, MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) != DialogResult.Retry) return;
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            return HandleKey(keyData, AudienceForm.IsRepeat(msg)) || base.ProcessCmdKey(ref msg, keyData);
        }

        /// <summary>The host's keys. They also work while the audience screen is the active window.</summary>
        private bool HandleKey(Keys keyData, bool isRepeat)
        {
            // Enter would press whichever button was clicked last.
            if (keyData == Keys.Enter) return true;
            // A key held down repeats; only the first press counts.
            if (isRepeat && (keyData == Keys.Space || keyData == Keys.F11 || keyData == (Keys.Control | Keys.Z) ||
                (keyData >= Keys.A && keyData <= Keys.Z) || (keyData >= Keys.D0 && keyData <= Keys.D9) ||
                (keyData >= Keys.NumPad0 && keyData <= Keys.NumPad9))) return true;
            // End Show needs a click, so that one press of Space too many does not close the program.
            if (keyData == Keys.Space) { if (session.Phase != ShowPhase.Finished) Run(step.Main); return true; }
            if (keyData == Keys.F11) { btnAudience_Click(this, EventArgs.Empty); return true; }
            if (keyData == Keys.P) { if (btnPause.Enabled) btnPause_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Control | Keys.Z)) { btnUndo_Click(this, EventArgs.Empty); return true; }
            if (keyData >= Keys.A && keyData <= Keys.D) { if (step.AnswerKeysWork && !IsGuarded) RunAnswer(keyData - Keys.A); return true; }
            if (keyData >= Keys.D1 && keyData <= Keys.D9) { RunOption(keyData - Keys.D1); return true; }
            if (keyData >= Keys.NumPad1 && keyData <= Keys.NumPad9) { RunOption(keyData - Keys.NumPad1); return true; }
            return false;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!isEnding && e.CloseReason == CloseReason.UserClosing && session.ShowClock.IsRunning)
            {
                if (session.Phase == ShowPhase.Finished) e.Cancel = !MayCloseResults();
                else WithClocksPaused(() => e.Cancel = !MayEndEarly());
            }
            base.OnFormClosing(e);
        }

        private bool MayCloseResults()
        {
            return session.Setup.IsRehearsal || Confirm("Close the results?\n\n" + (resultsPath == null
                ? "The prizes are NOT saved in a file. Write them down first." : "The prizes are also in " + resultsPath));
        }

        private bool MayEndEarly()
        {
            return Confirm("The show is not finished" + (session.Final != null && session.Final.Winner != null ? ": the winner has not been crowned" : "") +
                ". Close it?\n\n" + (session.Setup.IsRehearsal ? "This is a rehearsal, so nothing is saved."
                : "No appearances are recorded until a show is finished." +
                    (journal == null ? "" : " You can resume this one from the first screen.")));
        }

        private bool Confirm(string question)
        {
            return MessageBox.Show(this, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ShowEnded = isEnding;
            gameTimer.Stop();
            SystemEvents.DisplaySettingsChanged -= DisplaysChanged;
            if (journal != null) journal.Dispose();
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
                guard = step.Main == null && step.Options.Count > 0 ? LateKeyGuard : ClickGuard;
            }

            FitRows();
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
            btnPause.Enabled = session.Phase != ShowPhase.Finished && (stage != null || session.IsPaused);
            btnUndo.Enabled = session.CanUndo;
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

                SetCell(item, 1, session.Setup.KeepsMoney ? Rules.Yen(contestant.Money) : "");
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

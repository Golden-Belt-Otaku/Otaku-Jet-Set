using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using OtakuJetSet.Game;

namespace OtakuJetSet.Screens
{
    internal sealed partial class SetupForm : Form
    {
        private readonly TextBox[] names;
        private readonly NumericUpDown[] appearances;
        private readonly RadioButton[] champions;
        private readonly TextBox[] orders;
        private readonly string[] lastNames = { "", "", "", "", "" };
        private readonly Random random = new Random();
        private QuestionSet questions = new QuestionSet();
        private ContestantHistory history;

        public SetupForm()
        {
            InitializeComponent();
            logoPicture.Image = EmbeddedFiles.Logo();
            names = new[] { txtName1, txtName2, txtName3, txtName4, txtName5 };
            appearances = new[] { numPast1, numPast2, numPast3, numPast4, numPast5 };
            champions = new[] { radChampion1, radChampion2, radChampion3, radChampion4, radChampion5 };
            orders = new[] { txtOrderA, txtOrderB, txtOrderC };
            IList<int[]> defaults = ShowSetup.DefaultOrders();
            for (int i = 0; i < orders.Length; i++) orders[i].Text = string.Join(" ", defaults[i]);
            for (int i = 0; i < names.Length; i++)
            {
                int index = i;
                names[i].Leave += (s, e) => NameChanged(index);
            }
            LoadHistory();
            ShowFinalRules();
            ShowQuestionStatus();
            ShowResume();
        }

        private void LoadHistory()
        {
            while (history == null)
            {
                try
                {
                    history = ContestantHistory.Load(ContestantHistory.DefaultPath);
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
                {
                    if (MessageBox.Show("Past appearances could not be read. If the file is open in another program, close it and retry.\n\n" +
                        "If you cancel, enter past appearances and the champion by hand. Last appearances are not checked.\n\n" + error.Message, "Otaku Jet Set",
                        MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) == DialogResult.Retry) continue;
                    // An unreadable history must not be replaced by an empty one. This show is added to it later.
                    history = ContestantHistory.Unread(ContestantHistory.DefaultPath);
                }
            }
            if (history.DamagedLines.Count > 0)
                MessageBox.Show("These lines of the appearances file cannot be read, so these people are not checked:\n\n" +
                    string.Join("\n", history.DamagedLines.Take(10)) + "\n\nThe lines are kept. Correct them in Notepad:\n" + history.FilePath,
                    "Otaku Jet Set", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Past appearances and the champion mark belong to a person, not to a podium.</summary>
        private void NameChanged(int index)
        {
            string name = names[index].Text.Trim();
            if (string.Equals(name, lastNames[index], StringComparison.OrdinalIgnoreCase)) return;
            if (lastNames[index].Length > 0)
            {
                appearances[index].Value = 0;
                if (champions[index].Checked) radNoChampion.Checked = true;
            }
            lastNames[index] = name;
            FillFromHistory(index);
        }

        private void FillFromHistory(int index)
        {
            HistoryEntry entry = history.Find(names[index].Text);
            if (entry == null) return;
            appearances[index].Value = Math.Min(appearances[index].Maximum, entry.Appearances);
            if (entry.IsChampion) champions[index].Checked = true;
        }

        private float[] fullRows;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ScreenFit.KeepOnScreen(this);
            table.Resize += (s, args) => FitRows();
            FitRows();
        }

        /// <summary>On a small or strongly scaled screen the logo, and then every row, gives up height for the buttons.</summary>
        private void FitRows()
        {
            if (fullRows == null) fullRows = table.RowStyles.Cast<RowStyle>().Select(r => r.SizeType == SizeType.Absolute ? r.Height : 0).ToArray();
            const int resumeHeight = 38;
            float available = table.Height - table.Padding.Vertical - resumeHeight * DeviceDpi / 96f;
            float others = fullRows.Sum() - fullRows[0];
            float logo = Math.Max(0, Math.Min(fullRows[0], available - others));
            float share = Math.Max(0.5f, Math.Min(1, available / others));
            for (int row = 0; row < fullRows.Length; row++)
            {
                if (table.RowStyles[row].SizeType != SizeType.Absolute) continue;
                float height = row == 0 ? logo : fullRows[row] * share;
                if (Math.Abs(table.RowStyles[row].Height - height) > 0.5f) table.RowStyles[row].Height = height;
            }
        }

        private void ShowFinalRules()
        {
            int minutes = (int)numShowMinutes.Value;
            lblFinalRules.Text = "Grand Final: " + Rules.StandardFinalTime(minutes).TotalMinutes + "-minute clock, first to " +
                Rules.FinalPointsToWin(minutes) + " points";
        }

        private void numShowMinutes_ValueChanged(object sender, EventArgs e) { ShowFinalRules(); }

        private void ShowQuestionStatus()
        {
            lblQuestions.Text = questions.ReadyCount + " of " + questions.Slots.Count + " question files ready";
        }

        private void btnQuestions_Click(object sender, EventArgs e)
        {
            using (var dialog = new QuestionsForm(questions, txtThirdLanguage.Text)) dialog.ShowDialog(this);
            ShowQuestionStatus();
        }

        private void btnLoadNames_Click(object sender, EventArgs e)
        {
            if (namesDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                string[] lines = QuestionFile.Decode(File.ReadAllBytes(namesDialog.FileName), Language.English)
                    .Split('\n').Select(ContestantHistory.CleanName).Where(l => l.Length > 0).ToArray();
                if (lines.Length != Rules.Contestants)
                {
                    Warn("The contestant file needs five names, one on each line. This one has " + lines.Length + ".");
                    return;
                }
                radNoChampion.Checked = true;
                for (int i = 0; i < names.Length; i++)
                {
                    names[i].Text = lines[i];
                    lastNames[i] = lines[i];
                    appearances[i].Value = 0;
                    FillFromHistory(i);
                }
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Warn(error.Message);
            }
        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
            foreach (TextBox box in orders)
                box.Text = string.Join(" ", Enumerable.Range(1, Rules.FinalTopics).OrderBy(n => random.Next()));
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            ShowSetup setup = ReadSetup();
            if (setup == null) return;
            ShowJournal journal = null;
            if (!setup.IsRehearsal)
            {
                SavedShow unfinished = FindUnfinished();
                if (unfinished != null && !Confirm("There is an unfinished show from " + When(unfinished) +
                    ". Starting a new show discards it, and its appearances will not be recorded.\n\nStart a new show?")) return;
                try
                {
                    journal = ShowJournal.Start(ShowJournal.DefaultPath, setup);
                }
                catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
                {
                    if (!Confirm("The progress of this show cannot be saved, so it could not be resumed after a crash. " +
                        "Another window may be running a show.\n\n" + error.Message + "\n\nStart anyway?")) return;
                }
            }
            var session = new GameSession(setup, new SystemTimeSource());
            if (journal != null) journal.Follow(session);
            OpenHost(session, journal, new string[0]).StartShow();
        }

        private HostForm OpenHost(GameSession session, ShowJournal journal, IEnumerable<string> log)
        {
            if (Screen.AllScreens.Length == 1 && !session.Setup.IsRehearsal)
                Warn("Windows reports only one display. If a projector is showing the same picture as this screen, " +
                    "the audience will see the answers.\n\nPress Windows+P and choose Extend. The audience screen then moves to the projector.");
            var host = new HostForm(session, history, journal, log);
            host.FormClosed += (s, args) => // Closing a modeless form also disposes it.
            {
                if (host.ShowEnded)
                {
                    Close(); // The main window, so this ends the program.
                    return;
                }
                if (session.Phase == ShowPhase.Finished && !session.Setup.IsRehearsal)
                {
                    radNoChampion.Checked = true;
                    for (int i = 0; i < names.Length; i++) FillFromHistory(i);
                }
                ShowResume();
                Show();
                Activate();
            };
            Hide();
            host.Show();
            return host;
        }

        // ---- Unfinished shows ----

        private static SavedShow FindUnfinished()
        {
            try
            {
                SavedShow show = ShowJournal.Read(ShowJournal.DefaultPath);
                return show != null && show.HasStarted ? show : null;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is FormatException)
            {
                return null;
            }
        }

        private static string When(SavedShow show) { return show.LastSavedUtc.ToLocalTime().ToString("g"); }

        private void ShowResume()
        {
            SavedShow show = FindUnfinished();
            btnResume.Visible = show != null;
            if (show != null) btnResume.Text = "Resume the unfinished show from " + When(show);
        }

        private void btnResume_Click(object sender, EventArgs e)
        {
            SavedShow show = FindUnfinished();
            if (show == null)
            {
                ShowResume();
                return;
            }
            GameSession session;
            ShowJournal journal;
            var log = new List<string>();
            try
            {
                session = show.Resume(DateTime.UtcNow, out journal, (message, left) => log.Add(ShowDirector.Clock(left) + "  " + message));
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is FormatException)
            {
                Warn("The show could not be resumed. It may still be open in another window.\n\n" + error.Message);
                return;
            }

            radNoChampion.Checked = true;
            for (int i = 0; i < names.Length; i++)
            {
                Contestant contestant = session.Contestants[i];
                names[i].Text = lastNames[i] = contestant.Name;
                appearances[i].Value = Math.Min(appearances[i].Maximum, contestant.PreviousAppearances);
                champions[i].Checked = contestant.IsChampion;
            }
            if (session.Phase != ShowPhase.Finished)
                MessageBox.Show(this, "The show continues where it stopped." +
                    (session.IsPaused ? " The game clocks are paused: press P when you are ready." : "") + "\n\n" +
                    "The show clock kept running while the program was closed. Override can correct it.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            OpenHost(session, journal, log);
        }

        /// <summary>Returns null, after telling the host why, when something is missing.</summary>
        private ShowSetup ReadSetup()
        {
            List<string> entered = names.Select(n => ContestantHistory.CleanName(n.Text)).ToList();
            if (entered.Any(n => n.Length == 0)) return Refuse("Enter all five contestants.");
            if (entered.Distinct(StringComparer.OrdinalIgnoreCase).Count() != entered.Count)
                return Refuse("Two contestants have the same name. Add an initial so that everyone can tell them apart.");

            var parsedOrders = new List<int[]>();
            for (int i = 0; i < orders.Length; i++)
            {
                int[] order = Regex.Matches(orders[i].Text, "[0-9]").Cast<Match>().Select(m => m.Value[0] - '0').ToArray();
                if (!ShowSetup.IsValidOrder(order))
                    return Refuse("Order " + (char)('A' + i) + " needs each number from 1 to 9 exactly once.");
                parsedOrders.Add(order);
            }

            IList<string> problems = questions.Problems();
            if (problems.Count > 0)
                return Refuse("The questions are not ready (" + problems.Count + (problems.Count == 1 ? " problem" : " problems") +
                    "). Open Question files.\n\n" + string.Join("\n", problems.Take(5)));

            bool rehearsal = chkRehearsal.Checked;
            var warnings = new List<string>();
            if (!rehearsal)
            {
                if (!history.IsUnread)
                {
                    try { history.Refresh(); }
                    catch (Exception error) when (error is IOException || error is UnauthorizedAccessException) { } // The copy in memory still serves.
                }
                List<string> retired = entered.Where(n => !history.MayPlay(n)).ToList();
                if (retired.Count > 0)
                    return Refuse("Cannot play again: " + string.Join(", ", retired) + ".\n\n" +
                        "Contestants who reach Play or Pass (the bracket finals) cannot return unless they win the Grand Final. " +
                        "A defeated champion, or anyone who has played three times, cannot return either.\n\n" +
                        "If this is another person with the same name, add an initial. If the record is wrong, correct it in Notepad:\n" +
                        history.FilePath);
                for (int i = 0; i < entered.Count; i++)
                {
                    HistoryEntry past = history.Find(entered[i]);
                    bool champion = champions[i].Checked;
                    int count = (int)appearances[i].Value;
                    if (!champion && count >= Rules.MaximumAppearances) warnings.Add(entered[i] + " has already played three times.");
                    if (past == null) continue;
                    if (count < past.Appearances)
                        warnings.Add(entered[i] + " has " + past.Appearances + " past appearances on record, but " + count +
                            (count == 1 ? " is" : " are") + " entered. The lower number would be saved.");
                    if (past.IsChampion && !champion) warnings.Add(entered[i] + " is the champion on record, but is not marked as champion.");
                }
            }
            if (warnings.Count > 0 && !Confirm(string.Join("\n", warnings) + "\n\nStart anyway?")) return null;

            string third = txtThirdLanguage.Text.Trim();
            return new ShowSetup
            {
                Contestants = entered.Select((name, i) =>
                    new Contestant(name, i + 1, (int)appearances[i].Value, champions[i].Checked)).ToList(),
                Questions = questions,
                ShowMinutes = (int)numShowMinutes.Value,
                ThirdLanguage = third.Length == 0 ? "Third language" : third,
                NextConvention = txtConvention.Text.Trim(),
                Orders = parsedOrders,
                LockQuestionValue = chkLockValue.Checked,
                ShowTopicNames = chkTopicNames.Checked,
                IsRehearsal = rehearsal,
                CountedBlind = history.IsUnread
            };
        }

        private ShowSetup Refuse(string message)
        {
            Warn(message);
            return null;
        }

        private bool Confirm(string question)
        {
            return MessageBox.Show(this, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

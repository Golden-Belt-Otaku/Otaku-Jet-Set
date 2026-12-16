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
                        "If you cancel, enter past appearances by hand.\n\n" + error.Message, "Otaku Jet Set",
                        MessageBoxButtons.RetryCancel, MessageBoxIcon.Warning) == DialogResult.Retry) continue;
                    // An unreadable history must not be replaced by an empty one, so this run uses a file of its own.
                    history = ContestantHistory.Load(ContestantHistory.DefaultPath + "." + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".txt");
                }
            }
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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ScreenFit.KeepOnScreen(this);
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
                    .Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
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
            var session = new GameSession(setup, new SystemTimeSource());
            var host = new HostForm(session, history);
            host.FormClosed += (s, args) => // Closing a modeless form also disposes it.
            {
                if (session.Phase == ShowPhase.Finished)
                {
                    radNoChampion.Checked = true;
                    for (int i = 0; i < names.Length; i++) FillFromHistory(i);
                }
                Show();
                Activate();
            };
            Hide();
            host.Show();
        }

        /// <summary>Returns null, after telling the host why, when something is missing.</summary>
        private ShowSetup ReadSetup()
        {
            List<string> entered = names.Select(n => n.Text.Trim()).ToList();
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

            var warnings = new List<string>();
            for (int i = 0; i < entered.Count; i++)
            {
                HistoryEntry past = history.Find(entered[i]);
                bool champion = champions[i].Checked;
                if (past != null && !past.CanReturn) warnings.Add(entered[i] + " already had their last appearance.");
                else if (!champion && appearances[i].Value >= Rules.MaximumAppearances)
                    warnings.Add(entered[i] + " has already played three times.");
            }
            if (warnings.Count > 0 && MessageBox.Show(this, string.Join("\n", warnings) + "\n\nStart anyway?", Text,
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return null;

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
                ShowTopicNames = chkTopicNames.Checked
            };
        }

        private ShowSetup Refuse(string message)
        {
            Warn(message);
            return null;
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using OtakuJetSet.Game;

namespace OtakuJetSet.Screens
{
    /// <summary>Imports the 86 question files and shows which ones still need work.</summary>
    internal sealed partial class QuestionsForm : Form
    {
        private readonly QuestionSet questions;
        private readonly string thirdLanguage;

        public QuestionsForm(QuestionSet questions, string thirdLanguage)
        {
            InitializeComponent();
            this.questions = questions;
            this.thirdLanguage = thirdLanguage;
            foreach (QuestionSlot slot in questions.Slots)
                slotsView.Items.Add(new ListViewItem(new[] { slot.Description, "", "", "" }) { Tag = slot });
            RefreshView();
        }

        private void RefreshView()
        {
            slotsView.BeginUpdate();
            foreach (ListViewItem item in slotsView.Items)
            {
                var slot = (QuestionSlot)item.Tag;
                item.SubItems[1].Text = slot.Path == null ? slot.FileName + " (expected)" : Path.GetFileName(slot.Path);
                item.SubItems[2].Text = slot.IsReady ? "Ready" : slot.Error ?? "Missing";
                item.SubItems[3].Text = slot.IsReady ? slot.Question.Topic : "";
                item.ForeColor = slot.IsReady ? Color.DarkGreen : slot.Error != null ? Color.Firebrick : SystemColors.GrayText;
            }
            slotsView.EndUpdate();
            IList<string> problems = questions.Problems();
            lblStatus.Text = questions.ReadyCount + " of " + questions.Slots.Count + " files ready." +
                (problems.Count == 0 ? " The show can start."
                : questions.ReadyCount == questions.Slots.Count ? " " + problems[0] : "");
        }

        private void btnFolder_Click(object sender, EventArgs e)
        {
            folderDialog.Description = "Choose the folder that holds the 86 question files.";
            if (folderDialog.ShowDialog(this) != DialogResult.OK) return;
            string[] files;
            try
            {
                files = Directory.GetFiles(folderDialog.SelectedPath, "*.txt");
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Warn(error.Message);
                return;
            }
            if (files.Length == 0) Warn("That folder has no .txt files.");
            else Import(files, true);
        }

        private void btnFiles_Click(object sender, EventArgs e)
        {
            filesDialog.Multiselect = true;
            filesDialog.Title = "Select the question files (Ctrl+A selects all)";
            if (filesDialog.ShowDialog(this) == DialogResult.OK) Import(filesDialog.FileNames, false);
        }

        /// <param name="wholeSet">A folder replaces every question; separately chosen files only replace their own.</param>
        private void Import(string[] files, bool wholeSet)
        {
            ImportReport report = questions.Import(files, thirdLanguage, wholeSet);
            RefreshView();
            string message = report.Loaded + " of " + files.Length + " files imported.";
            int missing = questions.Slots.Count(s => !s.IsReady);
            if (missing > 0) message += " The show still needs " + missing + (missing == 1 ? " question." : " questions.");
            if (report.UsedFileOrder)
                message += "\n\nThe file names were not recognised, so the 86 files were placed in name order. Check the list before the show.";
            if (report.Problems.Count > 0)
                message += "\n\n" + string.Join("\n", report.Problems.Take(12)) +
                    (report.Problems.Count > 12 ? "\n...and " + (report.Problems.Count - 12) + " more." : "");
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK,
                missing == 0 && report.Problems.Count == 0 && !report.UsedFileOrder ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void slotsView_ItemActivate(object sender, EventArgs e) { ReplaceSelected(); }
        private void btnReplace_Click(object sender, EventArgs e) { ReplaceSelected(); }

        private void ReplaceSelected()
        {
            if (slotsView.SelectedItems.Count != 1)
            {
                Warn("Select one line in the list first.");
                return;
            }
            var slot = (QuestionSlot)slotsView.SelectedItems[0].Tag;
            filesDialog.Multiselect = false;
            filesDialog.FileName = "";
            filesDialog.Title = slot.Description;
            if (filesDialog.ShowDialog(this) != DialogResult.OK) return;
            if (!questions.Load(slot, filesDialog.FileName)) Warn(slot.Error);
            RefreshView();
        }

        private void btnBlank_Click(object sender, EventArgs e)
        {
            folderDialog.Description = "Choose a folder for the 86 blank files. Existing files are kept.";
            if (folderDialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                int written = questions.WriteBlankFiles(folderDialog.SelectedPath);
                MessageBox.Show(this, written + " blank files created. Fill them in with Notepad, then import the folder.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                Warn(error.Message);
            }
        }

        private void Warn(string message)
        {
            MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

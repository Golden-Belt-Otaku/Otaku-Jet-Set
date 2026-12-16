namespace OtakuJetSet.Screens
{
    internal sealed partial class QuestionsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.folderDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.filesDialog = new System.Windows.Forms.OpenFileDialog();
            this.table = new System.Windows.Forms.TableLayoutPanel();
            this.btnFolder = new System.Windows.Forms.Button();
            this.btnFiles = new System.Windows.Forms.Button();
            this.btnReplace = new System.Windows.Forms.Button();
            this.btnBlank = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.slotsView = new System.Windows.Forms.ListView();
            this.table.SuspendLayout();
            this.SuspendLayout();
            this.filesDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            //
            // table
            //
            this.table.ColumnCount = 5;
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.table.RowCount = 3;
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.table.Controls.Add(this.btnFolder, 0, 0);
            this.table.Controls.Add(this.btnFiles, 1, 0);
            this.table.Controls.Add(this.btnReplace, 2, 0);
            this.table.Controls.Add(this.btnBlank, 3, 0);
            this.table.Controls.Add(this.btnClose, 4, 0);
            this.table.Controls.Add(this.lblStatus, 0, 1);
            this.table.SetColumnSpan(this.lblStatus, 5);
            this.table.Controls.Add(this.slotsView, 0, 2);
            this.table.SetColumnSpan(this.slotsView, 5);
            this.table.Name = "table";
            this.table.TabIndex = 0;
            this.table.Padding = new System.Windows.Forms.Padding(10);
            this.table.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnFolder
            //
            this.btnFolder.Name = "btnFolder";
            this.btnFolder.TabIndex = 1;
            this.btnFolder.Text = "Import a folder...";
            this.btnFolder.UseVisualStyleBackColor = true;
            this.btnFolder.Click += new System.EventHandler(this.btnFolder_Click);
            this.btnFolder.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnFiles
            //
            this.btnFiles.Name = "btnFiles";
            this.btnFiles.TabIndex = 2;
            this.btnFiles.Text = "Import files...";
            this.btnFiles.UseVisualStyleBackColor = true;
            this.btnFiles.Click += new System.EventHandler(this.btnFiles_Click);
            this.btnFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnReplace
            //
            this.btnReplace.Name = "btnReplace";
            this.btnReplace.TabIndex = 3;
            this.btnReplace.Text = "Load one question...";
            this.btnReplace.UseVisualStyleBackColor = true;
            this.btnReplace.Click += new System.EventHandler(this.btnReplace_Click);
            this.btnReplace.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnBlank
            //
            this.btnBlank.Name = "btnBlank";
            this.btnBlank.TabIndex = 4;
            this.btnBlank.Text = "Create blank files...";
            this.btnBlank.UseVisualStyleBackColor = true;
            this.btnBlank.Click += new System.EventHandler(this.btnBlank_Click);
            this.btnBlank.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnClose
            //
            this.btnClose.Name = "btnClose";
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Done";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // slotsView
            //
            this.slotsView.Columns.Add("Question", 260, System.Windows.Forms.HorizontalAlignment.Left);
            this.slotsView.Columns.Add("File", 200, System.Windows.Forms.HorizontalAlignment.Left);
            this.slotsView.Columns.Add("Status", 220, System.Windows.Forms.HorizontalAlignment.Left);
            this.slotsView.Columns.Add("Topic", 160, System.Windows.Forms.HorizontalAlignment.Left);
            this.slotsView.Name = "slotsView";
            this.slotsView.TabIndex = 7;
            this.slotsView.View = System.Windows.Forms.View.Details;
            this.slotsView.FullRowSelect = true;
            this.slotsView.GridLines = true;
            this.slotsView.MultiSelect = false;
            this.slotsView.HideSelection = false;
            this.slotsView.UseCompatibleStateImageBehavior = false;
            this.slotsView.ItemActivate += new System.EventHandler(this.slotsView_ItemActivate);
            this.slotsView.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // QuestionsForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.table);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(700, 420);
            this.Name = "QuestionsForm";
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.CancelButton = this.btnClose;
            this.Text = "Question files";
            this.table.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FolderBrowserDialog folderDialog;
        private System.Windows.Forms.OpenFileDialog filesDialog;
        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.Button btnFolder;
        private System.Windows.Forms.Button btnFiles;
        private System.Windows.Forms.Button btnReplace;
        private System.Windows.Forms.Button btnBlank;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ListView slotsView;
    }
}

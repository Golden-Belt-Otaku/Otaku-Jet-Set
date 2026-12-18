namespace OtakuJetSet.Screens
{
    internal sealed partial class SetupForm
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
            this.namesDialog = new System.Windows.Forms.OpenFileDialog();
            this.table = new System.Windows.Forms.TableLayoutPanel();
            this.logoPicture = new System.Windows.Forms.PictureBox();
            this.lblNameHead = new System.Windows.Forms.Label();
            this.lblPastHead = new System.Windows.Forms.Label();
            this.lblChampionHead = new System.Windows.Forms.Label();
            this.lblPlayer1 = new System.Windows.Forms.Label();
            this.txtName1 = new System.Windows.Forms.TextBox();
            this.numPast1 = new System.Windows.Forms.NumericUpDown();
            this.radChampion1 = new System.Windows.Forms.RadioButton();
            this.lblPlayer2 = new System.Windows.Forms.Label();
            this.txtName2 = new System.Windows.Forms.TextBox();
            this.numPast2 = new System.Windows.Forms.NumericUpDown();
            this.radChampion2 = new System.Windows.Forms.RadioButton();
            this.lblPlayer3 = new System.Windows.Forms.Label();
            this.txtName3 = new System.Windows.Forms.TextBox();
            this.numPast3 = new System.Windows.Forms.NumericUpDown();
            this.radChampion3 = new System.Windows.Forms.RadioButton();
            this.lblPlayer4 = new System.Windows.Forms.Label();
            this.txtName4 = new System.Windows.Forms.TextBox();
            this.numPast4 = new System.Windows.Forms.NumericUpDown();
            this.radChampion4 = new System.Windows.Forms.RadioButton();
            this.lblPlayer5 = new System.Windows.Forms.Label();
            this.txtName5 = new System.Windows.Forms.TextBox();
            this.numPast5 = new System.Windows.Forms.NumericUpDown();
            this.radChampion5 = new System.Windows.Forms.RadioButton();
            this.btnLoadNames = new System.Windows.Forms.Button();
            this.radNoChampion = new System.Windows.Forms.RadioButton();
            this.btnChampions = new System.Windows.Forms.Button();
            this.lblChampionWins = new System.Windows.Forms.Label();
            this.numChampionWins = new System.Windows.Forms.NumericUpDown();
            this.lblChampionCash = new System.Windows.Forms.Label();
            this.numChampionCash = new System.Windows.Forms.NumericUpDown();
            this.lblKind = new System.Windows.Forms.Label();
            this.cmbKind = new System.Windows.Forms.ComboBox();
            this.lblSeason = new System.Windows.Forms.Label();
            this.lblMinutes = new System.Windows.Forms.Label();
            this.numShowMinutes = new System.Windows.Forms.NumericUpDown();
            this.lblFinalRules = new System.Windows.Forms.Label();
            this.lblThird = new System.Windows.Forms.Label();
            this.txtThirdLanguage = new System.Windows.Forms.TextBox();
            this.lblConvention = new System.Windows.Forms.Label();
            this.txtConvention = new System.Windows.Forms.TextBox();
            this.lblOrderA = new System.Windows.Forms.Label();
            this.txtOrderA = new System.Windows.Forms.TextBox();
            this.lblOrderB = new System.Windows.Forms.Label();
            this.txtOrderB = new System.Windows.Forms.TextBox();
            this.lblOrderC = new System.Windows.Forms.Label();
            this.txtOrderC = new System.Windows.Forms.TextBox();
            this.btnShuffle = new System.Windows.Forms.Button();
            this.chkLockValue = new System.Windows.Forms.CheckBox();
            this.chkTopicNames = new System.Windows.Forms.CheckBox();
            this.btnQuestions = new System.Windows.Forms.Button();
            this.lblQuestions = new System.Windows.Forms.Label();
            this.chkRehearsal = new System.Windows.Forms.CheckBox();
            this.btnResume = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoPicture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShowMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChampionWins)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChampionCash)).BeginInit();
            this.SuspendLayout();
            this.namesDialog.Title = "Select the contestant file (five names, one on each line)";
            this.namesDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            //
            // table
            //
            this.table.ColumnCount = 4;
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table.RowCount = 19;
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.table.Controls.Add(this.logoPicture, 0, 0);
            this.table.SetColumnSpan(this.logoPicture, 4);
            this.table.Controls.Add(this.lblNameHead, 1, 1);
            this.table.Controls.Add(this.lblPastHead, 2, 1);
            this.table.Controls.Add(this.lblChampionHead, 3, 1);
            this.table.Controls.Add(this.lblPlayer1, 0, 2);
            this.table.Controls.Add(this.txtName1, 1, 2);
            this.table.Controls.Add(this.numPast1, 2, 2);
            this.table.Controls.Add(this.radChampion1, 3, 2);
            this.table.Controls.Add(this.lblPlayer2, 0, 3);
            this.table.Controls.Add(this.txtName2, 1, 3);
            this.table.Controls.Add(this.numPast2, 2, 3);
            this.table.Controls.Add(this.radChampion2, 3, 3);
            this.table.Controls.Add(this.lblPlayer3, 0, 4);
            this.table.Controls.Add(this.txtName3, 1, 4);
            this.table.Controls.Add(this.numPast3, 2, 4);
            this.table.Controls.Add(this.radChampion3, 3, 4);
            this.table.Controls.Add(this.lblPlayer4, 0, 5);
            this.table.Controls.Add(this.txtName4, 1, 5);
            this.table.Controls.Add(this.numPast4, 2, 5);
            this.table.Controls.Add(this.radChampion4, 3, 5);
            this.table.Controls.Add(this.lblPlayer5, 0, 6);
            this.table.Controls.Add(this.txtName5, 1, 6);
            this.table.Controls.Add(this.numPast5, 2, 6);
            this.table.Controls.Add(this.radChampion5, 3, 6);
            this.table.Controls.Add(this.btnLoadNames, 1, 7);
            this.table.Controls.Add(this.radNoChampion, 3, 7);
            this.table.Controls.Add(this.btnChampions, 2, 7);
            this.table.Controls.Add(this.lblChampionWins, 0, 8);
            this.table.Controls.Add(this.numChampionWins, 1, 8);
            this.table.Controls.Add(this.lblChampionCash, 2, 8);
            this.table.Controls.Add(this.numChampionCash, 3, 8);
            this.table.Controls.Add(this.lblKind, 0, 9);
            this.table.Controls.Add(this.cmbKind, 1, 9);
            this.table.Controls.Add(this.lblSeason, 2, 9);
            this.table.SetColumnSpan(this.lblSeason, 2);
            this.table.Controls.Add(this.lblMinutes, 0, 10);
            this.table.Controls.Add(this.numShowMinutes, 1, 10);
            this.table.Controls.Add(this.lblFinalRules, 2, 10);
            this.table.SetColumnSpan(this.lblFinalRules, 2);
            this.table.Controls.Add(this.lblThird, 0, 11);
            this.table.Controls.Add(this.txtThirdLanguage, 1, 11);
            this.table.Controls.Add(this.lblConvention, 0, 12);
            this.table.Controls.Add(this.txtConvention, 1, 12);
            this.table.SetColumnSpan(this.txtConvention, 3);
            this.table.Controls.Add(this.lblOrderA, 0, 13);
            this.table.Controls.Add(this.txtOrderA, 1, 13);
            this.table.Controls.Add(this.lblOrderB, 0, 14);
            this.table.Controls.Add(this.txtOrderB, 1, 14);
            this.table.Controls.Add(this.lblOrderC, 0, 15);
            this.table.Controls.Add(this.txtOrderC, 1, 15);
            this.table.Controls.Add(this.btnShuffle, 2, 13);
            this.table.SetColumnSpan(this.btnShuffle, 2);
            this.table.Controls.Add(this.chkLockValue, 2, 14);
            this.table.SetColumnSpan(this.chkLockValue, 2);
            this.table.Controls.Add(this.chkTopicNames, 2, 15);
            this.table.SetColumnSpan(this.chkTopicNames, 2);
            this.table.Controls.Add(this.btnQuestions, 0, 16);
            this.table.Controls.Add(this.lblQuestions, 1, 16);
            this.table.SetColumnSpan(this.lblQuestions, 3);
            this.table.Controls.Add(this.chkRehearsal, 2, 11);
            this.table.SetColumnSpan(this.chkRehearsal, 2);
            this.table.Controls.Add(this.btnResume, 0, 17);
            this.table.SetColumnSpan(this.btnResume, 4);
            this.table.Controls.Add(this.btnStart, 0, 18);
            this.table.SetColumnSpan(this.btnStart, 4);
            this.table.Name = "table";
            this.table.TabIndex = 0;
            this.table.Padding = new System.Windows.Forms.Padding(10);
            this.table.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // logoPicture
            //
            this.logoPicture.Name = "logoPicture";
            this.logoPicture.TabIndex = 1;
            this.logoPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPicture.BackColor = System.Drawing.Color.FromArgb(255, 215, 0);
            this.logoPicture.TabStop = false;
            this.logoPicture.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblNameHead
            //
            this.lblNameHead.Name = "lblNameHead";
            this.lblNameHead.TabIndex = 2;
            this.lblNameHead.Text = "Contestant";
            this.lblNameHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNameHead.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNameHead.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblPastHead
            //
            this.lblPastHead.Name = "lblPastHead";
            this.lblPastHead.TabIndex = 3;
            this.lblPastHead.Text = "Past appearances";
            this.lblPastHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPastHead.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPastHead.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblChampionHead
            //
            this.lblChampionHead.Name = "lblChampionHead";
            this.lblChampionHead.TabIndex = 4;
            this.lblChampionHead.Text = "Champion";
            this.lblChampionHead.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChampionHead.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChampionHead.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblPlayer1
            //
            this.lblPlayer1.Name = "lblPlayer1";
            this.lblPlayer1.TabIndex = 5;
            this.lblPlayer1.Text = "Podium 1";
            this.lblPlayer1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPlayer1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtName1
            //
            this.txtName1.Name = "txtName1";
            this.txtName1.TabIndex = 6;
            this.txtName1.MaxLength = 40;
            this.txtName1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numPast1
            //
            this.numPast1.Name = "numPast1";
            this.numPast1.TabIndex = 7;
            this.numPast1.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numPast1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // radChampion1
            //
            this.radChampion1.Name = "radChampion1";
            this.radChampion1.TabIndex = 8;
            this.radChampion1.Text = "Current champion";
            this.radChampion1.UseVisualStyleBackColor = true;
            this.radChampion1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblPlayer2
            //
            this.lblPlayer2.Name = "lblPlayer2";
            this.lblPlayer2.TabIndex = 9;
            this.lblPlayer2.Text = "Podium 2";
            this.lblPlayer2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPlayer2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtName2
            //
            this.txtName2.Name = "txtName2";
            this.txtName2.TabIndex = 10;
            this.txtName2.MaxLength = 40;
            this.txtName2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numPast2
            //
            this.numPast2.Name = "numPast2";
            this.numPast2.TabIndex = 11;
            this.numPast2.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numPast2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // radChampion2
            //
            this.radChampion2.Name = "radChampion2";
            this.radChampion2.TabIndex = 12;
            this.radChampion2.Text = "Current champion";
            this.radChampion2.UseVisualStyleBackColor = true;
            this.radChampion2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblPlayer3
            //
            this.lblPlayer3.Name = "lblPlayer3";
            this.lblPlayer3.TabIndex = 13;
            this.lblPlayer3.Text = "Podium 3";
            this.lblPlayer3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPlayer3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtName3
            //
            this.txtName3.Name = "txtName3";
            this.txtName3.TabIndex = 14;
            this.txtName3.MaxLength = 40;
            this.txtName3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numPast3
            //
            this.numPast3.Name = "numPast3";
            this.numPast3.TabIndex = 15;
            this.numPast3.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numPast3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // radChampion3
            //
            this.radChampion3.Name = "radChampion3";
            this.radChampion3.TabIndex = 16;
            this.radChampion3.Text = "Current champion";
            this.radChampion3.UseVisualStyleBackColor = true;
            this.radChampion3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblPlayer4
            //
            this.lblPlayer4.Name = "lblPlayer4";
            this.lblPlayer4.TabIndex = 17;
            this.lblPlayer4.Text = "Podium 4";
            this.lblPlayer4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPlayer4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtName4
            //
            this.txtName4.Name = "txtName4";
            this.txtName4.TabIndex = 18;
            this.txtName4.MaxLength = 40;
            this.txtName4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numPast4
            //
            this.numPast4.Name = "numPast4";
            this.numPast4.TabIndex = 19;
            this.numPast4.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numPast4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // radChampion4
            //
            this.radChampion4.Name = "radChampion4";
            this.radChampion4.TabIndex = 20;
            this.radChampion4.Text = "Current champion";
            this.radChampion4.UseVisualStyleBackColor = true;
            this.radChampion4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblPlayer5
            //
            this.lblPlayer5.Name = "lblPlayer5";
            this.lblPlayer5.TabIndex = 21;
            this.lblPlayer5.Text = "Podium 5";
            this.lblPlayer5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPlayer5.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtName5
            //
            this.txtName5.Name = "txtName5";
            this.txtName5.TabIndex = 22;
            this.txtName5.MaxLength = 40;
            this.txtName5.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numPast5
            //
            this.numPast5.Name = "numPast5";
            this.numPast5.TabIndex = 23;
            this.numPast5.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numPast5.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // radChampion5
            //
            this.radChampion5.Name = "radChampion5";
            this.radChampion5.TabIndex = 24;
            this.radChampion5.Text = "Current champion";
            this.radChampion5.UseVisualStyleBackColor = true;
            this.radChampion5.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnLoadNames
            //
            this.btnLoadNames.Name = "btnLoadNames";
            this.btnLoadNames.TabIndex = 25;
            this.btnLoadNames.Text = "Load names from a file...";
            this.btnLoadNames.UseVisualStyleBackColor = true;
            this.btnLoadNames.Click += new System.EventHandler(this.btnLoadNames_Click);
            this.btnLoadNames.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // radNoChampion
            //
            this.radNoChampion.Name = "radNoChampion";
            this.radNoChampion.TabIndex = 26;
            this.radNoChampion.Text = "No champion";
            this.radNoChampion.Checked = true;
            this.radNoChampion.TabStop = true;
            this.radNoChampion.UseVisualStyleBackColor = true;
            this.radNoChampion.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnChampions
            //
            this.btnChampions.Name = "btnChampions";
            this.btnChampions.TabIndex = 48;
            this.btnChampions.Text = "Champions...";
            this.btnChampions.UseVisualStyleBackColor = true;
            this.btnChampions.Click += new System.EventHandler(this.btnChampions_Click);
            this.btnChampions.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblChampionWins
            //
            this.lblChampionWins.Name = "lblChampionWins";
            this.lblChampionWins.TabIndex = 49;
            this.lblChampionWins.Text = "Champion: shows won";
            this.lblChampionWins.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChampionWins.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numChampionWins
            //
            this.numChampionWins.Name = "numChampionWins";
            this.numChampionWins.TabIndex = 50;
            this.numChampionWins.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numChampionWins.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
            this.numChampionWins.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numChampionWins.Enabled = false;
            this.numChampionWins.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblChampionCash
            //
            this.lblChampionCash.Name = "lblChampionCash";
            this.lblChampionCash.TabIndex = 51;
            this.lblChampionCash.Text = "Cash won so far (\u00A5)";
            this.lblChampionCash.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblChampionCash.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numChampionCash
            //
            this.numChampionCash.Name = "numChampionCash";
            this.numChampionCash.TabIndex = 52;
            this.numChampionCash.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            this.numChampionCash.Increment = new decimal(new int[] { 250, 0, 0, 0 });
            this.numChampionCash.ThousandsSeparator = true;
            this.numChampionCash.Enabled = false;
            this.numChampionCash.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblKind
            //
            this.lblKind.Name = "lblKind";
            this.lblKind.TabIndex = 53;
            this.lblKind.Text = "Kind of show";
            this.lblKind.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblKind.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // cmbKind
            //
            this.cmbKind.Name = "cmbKind";
            this.cmbKind.TabIndex = 54;
            this.cmbKind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKind.Items.AddRange(new object[] { "Regular show", "Tournament semifinal", "Tournament championship" });
            this.cmbKind.SelectedIndexChanged += new System.EventHandler(this.cmbKind_SelectedIndexChanged);
            this.cmbKind.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblSeason
            //
            this.lblSeason.Name = "lblSeason";
            this.lblSeason.TabIndex = 55;
            this.lblSeason.Text = "";
            this.lblSeason.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSeason.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblMinutes
            //
            this.lblMinutes.Name = "lblMinutes";
            this.lblMinutes.TabIndex = 27;
            this.lblMinutes.Text = "Show length (minutes)";
            this.lblMinutes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMinutes.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numShowMinutes
            //
            this.numShowMinutes.Name = "numShowMinutes";
            this.numShowMinutes.TabIndex = 28;
            this.numShowMinutes.Minimum = new decimal(new int[] { 45, 0, 0, 0 });
            this.numShowMinutes.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.numShowMinutes.Value = new decimal(new int[] { 60, 0, 0, 0 });
            this.numShowMinutes.ValueChanged += new System.EventHandler(this.numShowMinutes_ValueChanged);
            this.numShowMinutes.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblFinalRules
            //
            this.lblFinalRules.Name = "lblFinalRules";
            this.lblFinalRules.TabIndex = 29;
            this.lblFinalRules.Text = "";
            this.lblFinalRules.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFinalRules.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblThird
            //
            this.lblThird.Name = "lblThird";
            this.lblThird.TabIndex = 30;
            this.lblThird.Text = "Third language";
            this.lblThird.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblThird.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtThirdLanguage
            //
            this.txtThirdLanguage.Name = "txtThirdLanguage";
            this.txtThirdLanguage.TabIndex = 31;
            this.txtThirdLanguage.MaxLength = 30;
            this.txtThirdLanguage.Text = "Spanish";
            this.txtThirdLanguage.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblConvention
            //
            this.lblConvention.Name = "lblConvention";
            this.lblConvention.TabIndex = 32;
            this.lblConvention.Text = "Next convention";
            this.lblConvention.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConvention.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtConvention
            //
            this.txtConvention.Name = "txtConvention";
            this.txtConvention.TabIndex = 33;
            this.txtConvention.MaxLength = 120;
            this.txtConvention.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblOrderA
            //
            this.lblOrderA.Name = "lblOrderA";
            this.lblOrderA.TabIndex = 34;
            this.lblOrderA.Text = "Grand Final order A";
            this.lblOrderA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrderA.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtOrderA
            //
            this.txtOrderA.Name = "txtOrderA";
            this.txtOrderA.TabIndex = 35;
            this.txtOrderA.MaxLength = 40;
            this.txtOrderA.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblOrderB
            //
            this.lblOrderB.Name = "lblOrderB";
            this.lblOrderB.TabIndex = 36;
            this.lblOrderB.Text = "Grand Final order B";
            this.lblOrderB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrderB.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtOrderB
            //
            this.txtOrderB.Name = "txtOrderB";
            this.txtOrderB.TabIndex = 37;
            this.txtOrderB.MaxLength = 40;
            this.txtOrderB.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblOrderC
            //
            this.lblOrderC.Name = "lblOrderC";
            this.lblOrderC.TabIndex = 38;
            this.lblOrderC.Text = "Grand Final order C";
            this.lblOrderC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblOrderC.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // txtOrderC
            //
            this.txtOrderC.Name = "txtOrderC";
            this.txtOrderC.TabIndex = 39;
            this.txtOrderC.MaxLength = 40;
            this.txtOrderC.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnShuffle
            //
            this.btnShuffle.Name = "btnShuffle";
            this.btnShuffle.TabIndex = 40;
            this.btnShuffle.Text = "Shuffle the orders";
            this.btnShuffle.UseVisualStyleBackColor = true;
            this.btnShuffle.Click += new System.EventHandler(this.btnShuffle_Click);
            this.btnShuffle.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // chkLockValue
            //
            this.chkLockValue.Name = "chkLockValue";
            this.chkLockValue.TabIndex = 41;
            this.chkLockValue.Text = "Keep the announced value for a question";
            this.chkLockValue.Checked = true;
            this.chkLockValue.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLockValue.UseVisualStyleBackColor = true;
            this.chkLockValue.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // chkTopicNames
            //
            this.chkTopicNames.Name = "chkTopicNames";
            this.chkTopicNames.TabIndex = 42;
            this.chkTopicNames.Text = "Show topic names on the Grand Final board";
            this.chkTopicNames.UseVisualStyleBackColor = true;
            this.chkTopicNames.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnQuestions
            //
            this.btnQuestions.Name = "btnQuestions";
            this.btnQuestions.TabIndex = 43;
            this.btnQuestions.Text = "Question files...";
            this.btnQuestions.UseVisualStyleBackColor = true;
            this.btnQuestions.Click += new System.EventHandler(this.btnQuestions_Click);
            this.btnQuestions.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblQuestions
            //
            this.lblQuestions.Name = "lblQuestions";
            this.lblQuestions.TabIndex = 44;
            this.lblQuestions.Text = "";
            this.lblQuestions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblQuestions.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuestions.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // chkRehearsal
            //
            this.chkRehearsal.Name = "chkRehearsal";
            this.chkRehearsal.TabIndex = 46;
            this.chkRehearsal.Text = "Rehearsal: save nothing";
            this.chkRehearsal.UseVisualStyleBackColor = true;
            this.chkRehearsal.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnResume
            //
            this.btnResume.Name = "btnResume";
            this.btnResume.TabIndex = 47;
            this.btnResume.Text = "Resume the unfinished show";
            this.btnResume.Visible = false;
            this.btnResume.UseMnemonic = false;
            this.btnResume.BackColor = System.Drawing.Color.Gold;
            this.btnResume.Click += new System.EventHandler(this.btnResume_Click);
            this.btnResume.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnStart
            //
            this.btnStart.Name = "btnStart";
            this.btnStart.TabIndex = 45;
            this.btnStart.Text = "Open the show";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            this.btnStart.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // SetupForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 772);
            this.Controls.Add(this.table);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(700, 700);
            this.Name = "SetupForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Otaku Jet Set";
            this.table.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logoPicture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPast5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShowMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChampionWins)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numChampionCash)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.OpenFileDialog namesDialog;
        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.PictureBox logoPicture;
        private System.Windows.Forms.Label lblNameHead;
        private System.Windows.Forms.Label lblPastHead;
        private System.Windows.Forms.Label lblChampionHead;
        private System.Windows.Forms.Label lblPlayer1;
        private System.Windows.Forms.TextBox txtName1;
        private System.Windows.Forms.NumericUpDown numPast1;
        private System.Windows.Forms.RadioButton radChampion1;
        private System.Windows.Forms.Label lblPlayer2;
        private System.Windows.Forms.TextBox txtName2;
        private System.Windows.Forms.NumericUpDown numPast2;
        private System.Windows.Forms.RadioButton radChampion2;
        private System.Windows.Forms.Label lblPlayer3;
        private System.Windows.Forms.TextBox txtName3;
        private System.Windows.Forms.NumericUpDown numPast3;
        private System.Windows.Forms.RadioButton radChampion3;
        private System.Windows.Forms.Label lblPlayer4;
        private System.Windows.Forms.TextBox txtName4;
        private System.Windows.Forms.NumericUpDown numPast4;
        private System.Windows.Forms.RadioButton radChampion4;
        private System.Windows.Forms.Label lblPlayer5;
        private System.Windows.Forms.TextBox txtName5;
        private System.Windows.Forms.NumericUpDown numPast5;
        private System.Windows.Forms.RadioButton radChampion5;
        private System.Windows.Forms.Button btnLoadNames;
        private System.Windows.Forms.RadioButton radNoChampion;
        private System.Windows.Forms.Button btnChampions;
        private System.Windows.Forms.Label lblChampionWins;
        private System.Windows.Forms.NumericUpDown numChampionWins;
        private System.Windows.Forms.Label lblChampionCash;
        private System.Windows.Forms.NumericUpDown numChampionCash;
        private System.Windows.Forms.Label lblKind;
        private System.Windows.Forms.ComboBox cmbKind;
        private System.Windows.Forms.Label lblSeason;
        private System.Windows.Forms.Label lblMinutes;
        private System.Windows.Forms.NumericUpDown numShowMinutes;
        private System.Windows.Forms.Label lblFinalRules;
        private System.Windows.Forms.Label lblThird;
        private System.Windows.Forms.TextBox txtThirdLanguage;
        private System.Windows.Forms.Label lblConvention;
        private System.Windows.Forms.TextBox txtConvention;
        private System.Windows.Forms.Label lblOrderA;
        private System.Windows.Forms.TextBox txtOrderA;
        private System.Windows.Forms.Label lblOrderB;
        private System.Windows.Forms.TextBox txtOrderB;
        private System.Windows.Forms.Label lblOrderC;
        private System.Windows.Forms.TextBox txtOrderC;
        private System.Windows.Forms.Button btnShuffle;
        private System.Windows.Forms.CheckBox chkLockValue;
        private System.Windows.Forms.CheckBox chkTopicNames;
        private System.Windows.Forms.Button btnQuestions;
        private System.Windows.Forms.Label lblQuestions;
        private System.Windows.Forms.CheckBox chkRehearsal;
        private System.Windows.Forms.Button btnResume;
        private System.Windows.Forms.Button btnStart;
    }
}

namespace OtakuJetSet.Screens
{
    internal sealed partial class HostForm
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
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.rootTable = new System.Windows.Forms.TableLayoutPanel();
            this.headTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMainClock = new System.Windows.Forms.Label();
            this.lblShowClock = new System.Windows.Forms.Label();
            this.playTable = new System.Windows.Forms.TableLayoutPanel();
            this.lblPrompt = new System.Windows.Forms.Label();
            this.btnMain = new System.Windows.Forms.Button();
            this.optionsTable = new System.Windows.Forms.TableLayoutPanel();
            this.btnOption1 = new System.Windows.Forms.Button();
            this.btnOption2 = new System.Windows.Forms.Button();
            this.btnOption3 = new System.Windows.Forms.Button();
            this.btnOption4 = new System.Windows.Forms.Button();
            this.btnOption5 = new System.Windows.Forms.Button();
            this.btnOption6 = new System.Windows.Forms.Button();
            this.btnOption7 = new System.Windows.Forms.Button();
            this.btnOption8 = new System.Windows.Forms.Button();
            this.btnOption9 = new System.Windows.Forms.Button();
            this.lblTopic = new System.Windows.Forms.Label();
            this.lblTurnClock = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.btnAnswer1 = new System.Windows.Forms.Button();
            this.btnAnswer2 = new System.Windows.Forms.Button();
            this.btnAnswer3 = new System.Windows.Forms.Button();
            this.btnAnswer4 = new System.Windows.Forms.Button();
            this.sideTable = new System.Windows.Forms.TableLayoutPanel();
            this.playersView = new System.Windows.Forms.ListView();
            this.logList = new System.Windows.Forms.ListBox();
            this.footTable = new System.Windows.Forms.TableLayoutPanel();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnUndo = new System.Windows.Forms.Button();
            this.btnOverride = new System.Windows.Forms.Button();
            this.btnAudience = new System.Windows.Forms.Button();
            this.btnWhistle = new System.Windows.Forms.Button();
            this.btnStopSound = new System.Windows.Forms.Button();
            this.rootTable.SuspendLayout();
            this.headTable.SuspendLayout();
            this.playTable.SuspendLayout();
            this.optionsTable.SuspendLayout();
            this.sideTable.SuspendLayout();
            this.footTable.SuspendLayout();
            this.SuspendLayout();
            this.gameTimer.Interval = 50;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            //
            // rootTable
            //
            this.rootTable.ColumnCount = 2;
            this.rootTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66F));
            this.rootTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.rootTable.RowCount = 3;
            this.rootTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.rootTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rootTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.rootTable.Controls.Add(this.headTable, 0, 0);
            this.rootTable.SetColumnSpan(this.headTable, 2);
            this.rootTable.Controls.Add(this.playTable, 0, 1);
            this.rootTable.Controls.Add(this.sideTable, 1, 1);
            this.rootTable.Controls.Add(this.footTable, 0, 2);
            this.rootTable.SetColumnSpan(this.footTable, 2);
            this.rootTable.Name = "rootTable";
            this.rootTable.TabIndex = 0;
            this.rootTable.Padding = new System.Windows.Forms.Padding(8);
            this.rootTable.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // headTable
            //
            this.headTable.ColumnCount = 3;
            this.headTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 230F));
            this.headTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.headTable.RowCount = 1;
            this.headTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headTable.Controls.Add(this.lblTitle, 0, 0);
            this.headTable.Controls.Add(this.lblMainClock, 1, 0);
            this.headTable.Controls.Add(this.lblShowClock, 2, 0);
            this.headTable.Name = "headTable";
            this.headTable.TabIndex = 1;
            this.headTable.Margin = new System.Windows.Forms.Padding(0);
            this.headTable.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblTitle
            //
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoEllipsis = true;
            this.lblTitle.UseMnemonic = false;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblMainClock
            //
            this.lblMainClock.Name = "lblMainClock";
            this.lblMainClock.TabIndex = 3;
            this.lblMainClock.Text = "";
            this.lblMainClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblMainClock.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblMainClock.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblShowClock
            //
            this.lblShowClock.Name = "lblShowClock";
            this.lblShowClock.TabIndex = 4;
            this.lblShowClock.Text = "";
            this.lblShowClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblShowClock.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblShowClock.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // playTable
            //
            this.playTable.ColumnCount = 2;
            this.playTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.playTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.playTable.RowCount = 7;
            this.playTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116F));
            this.playTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.playTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.playTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.playTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.playTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.playTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.playTable.Controls.Add(this.lblPrompt, 0, 0);
            this.playTable.SetColumnSpan(this.lblPrompt, 2);
            this.playTable.Controls.Add(this.btnMain, 0, 1);
            this.playTable.SetColumnSpan(this.btnMain, 2);
            this.playTable.Controls.Add(this.optionsTable, 0, 2);
            this.playTable.SetColumnSpan(this.optionsTable, 2);
            this.playTable.Controls.Add(this.lblTopic, 0, 3);
            this.playTable.Controls.Add(this.lblTurnClock, 1, 3);
            this.playTable.Controls.Add(this.lblQuestion, 0, 4);
            this.playTable.SetColumnSpan(this.lblQuestion, 2);
            this.playTable.Controls.Add(this.btnAnswer1, 0, 5);
            this.playTable.Controls.Add(this.btnAnswer2, 1, 5);
            this.playTable.Controls.Add(this.btnAnswer3, 0, 6);
            this.playTable.Controls.Add(this.btnAnswer4, 1, 6);
            this.playTable.Name = "playTable";
            this.playTable.TabIndex = 5;
            this.playTable.Margin = new System.Windows.Forms.Padding(0);
            this.playTable.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblPrompt
            //
            this.lblPrompt.Name = "lblPrompt";
            this.lblPrompt.TabIndex = 6;
            this.lblPrompt.Text = "";
            this.lblPrompt.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblPrompt.Font = new System.Drawing.Font("Segoe UI", 12.5F);
            this.lblPrompt.UseMnemonic = false;
            this.lblPrompt.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnMain
            //
            this.btnMain.Name = "btnMain";
            this.btnMain.TabIndex = 7;
            this.btnMain.Text = "";
            this.btnMain.UseVisualStyleBackColor = true;
            this.btnMain.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnMain.TabStop = false;
            this.btnMain.Click += new System.EventHandler(this.btnMain_Click);
            this.btnMain.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // optionsTable
            //
            this.optionsTable.ColumnCount = 3;
            this.optionsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.optionsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.optionsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.optionsTable.RowCount = 3;
            this.optionsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.optionsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.optionsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.optionsTable.Controls.Add(this.btnOption1, 0, 0);
            this.optionsTable.Controls.Add(this.btnOption2, 1, 0);
            this.optionsTable.Controls.Add(this.btnOption3, 2, 0);
            this.optionsTable.Controls.Add(this.btnOption4, 0, 1);
            this.optionsTable.Controls.Add(this.btnOption5, 1, 1);
            this.optionsTable.Controls.Add(this.btnOption6, 2, 1);
            this.optionsTable.Controls.Add(this.btnOption7, 0, 2);
            this.optionsTable.Controls.Add(this.btnOption8, 1, 2);
            this.optionsTable.Controls.Add(this.btnOption9, 2, 2);
            this.optionsTable.Name = "optionsTable";
            this.optionsTable.TabIndex = 8;
            this.optionsTable.Margin = new System.Windows.Forms.Padding(0);
            this.optionsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption1
            //
            this.btnOption1.Name = "btnOption1";
            this.btnOption1.TabIndex = 9;
            this.btnOption1.Text = "";
            this.btnOption1.UseVisualStyleBackColor = true;
            this.btnOption1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption1.TabStop = false;
            this.btnOption1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption2
            //
            this.btnOption2.Name = "btnOption2";
            this.btnOption2.TabIndex = 10;
            this.btnOption2.Text = "";
            this.btnOption2.UseVisualStyleBackColor = true;
            this.btnOption2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption2.TabStop = false;
            this.btnOption2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption3
            //
            this.btnOption3.Name = "btnOption3";
            this.btnOption3.TabIndex = 11;
            this.btnOption3.Text = "";
            this.btnOption3.UseVisualStyleBackColor = true;
            this.btnOption3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption3.TabStop = false;
            this.btnOption3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption4
            //
            this.btnOption4.Name = "btnOption4";
            this.btnOption4.TabIndex = 12;
            this.btnOption4.Text = "";
            this.btnOption4.UseVisualStyleBackColor = true;
            this.btnOption4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption4.TabStop = false;
            this.btnOption4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption5
            //
            this.btnOption5.Name = "btnOption5";
            this.btnOption5.TabIndex = 13;
            this.btnOption5.Text = "";
            this.btnOption5.UseVisualStyleBackColor = true;
            this.btnOption5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption5.TabStop = false;
            this.btnOption5.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption6
            //
            this.btnOption6.Name = "btnOption6";
            this.btnOption6.TabIndex = 14;
            this.btnOption6.Text = "";
            this.btnOption6.UseVisualStyleBackColor = true;
            this.btnOption6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption6.TabStop = false;
            this.btnOption6.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption7
            //
            this.btnOption7.Name = "btnOption7";
            this.btnOption7.TabIndex = 15;
            this.btnOption7.Text = "";
            this.btnOption7.UseVisualStyleBackColor = true;
            this.btnOption7.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption7.TabStop = false;
            this.btnOption7.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption8
            //
            this.btnOption8.Name = "btnOption8";
            this.btnOption8.TabIndex = 16;
            this.btnOption8.Text = "";
            this.btnOption8.UseVisualStyleBackColor = true;
            this.btnOption8.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption8.TabStop = false;
            this.btnOption8.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOption9
            //
            this.btnOption9.Name = "btnOption9";
            this.btnOption9.TabIndex = 17;
            this.btnOption9.Text = "";
            this.btnOption9.UseVisualStyleBackColor = true;
            this.btnOption9.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnOption9.TabStop = false;
            this.btnOption9.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblTopic
            //
            this.lblTopic.Name = "lblTopic";
            this.lblTopic.TabIndex = 18;
            this.lblTopic.Text = "";
            this.lblTopic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTopic.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTopic.UseMnemonic = false;
            this.lblTopic.AutoEllipsis = true;
            this.lblTopic.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblTurnClock
            //
            this.lblTurnClock.Name = "lblTurnClock";
            this.lblTurnClock.TabIndex = 19;
            this.lblTurnClock.Text = "";
            this.lblTurnClock.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTurnClock.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTurnClock.ForeColor = System.Drawing.Color.FromArgb(196, 24, 36);
            this.lblTurnClock.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblQuestion
            //
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.TabIndex = 20;
            this.lblQuestion.Text = "";
            this.lblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblQuestion.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.lblQuestion.UseMnemonic = false;
            this.lblQuestion.BackColor = System.Drawing.SystemColors.Window;
            this.lblQuestion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblQuestion.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnAnswer1
            //
            this.btnAnswer1.Name = "btnAnswer1";
            this.btnAnswer1.TabIndex = 21;
            this.btnAnswer1.Text = "";
            this.btnAnswer1.UseVisualStyleBackColor = true;
            this.btnAnswer1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAnswer1.TabStop = false;
            this.btnAnswer1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnAnswer2
            //
            this.btnAnswer2.Name = "btnAnswer2";
            this.btnAnswer2.TabIndex = 22;
            this.btnAnswer2.Text = "";
            this.btnAnswer2.UseVisualStyleBackColor = true;
            this.btnAnswer2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAnswer2.TabStop = false;
            this.btnAnswer2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnAnswer3
            //
            this.btnAnswer3.Name = "btnAnswer3";
            this.btnAnswer3.TabIndex = 23;
            this.btnAnswer3.Text = "";
            this.btnAnswer3.UseVisualStyleBackColor = true;
            this.btnAnswer3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAnswer3.TabStop = false;
            this.btnAnswer3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnAnswer4
            //
            this.btnAnswer4.Name = "btnAnswer4";
            this.btnAnswer4.TabIndex = 24;
            this.btnAnswer4.Text = "";
            this.btnAnswer4.UseVisualStyleBackColor = true;
            this.btnAnswer4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnAnswer4.TabStop = false;
            this.btnAnswer4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // sideTable
            //
            this.sideTable.ColumnCount = 1;
            this.sideTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sideTable.RowCount = 2;
            this.sideTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.sideTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sideTable.Controls.Add(this.playersView, 0, 0);
            this.sideTable.Controls.Add(this.logList, 0, 1);
            this.sideTable.Name = "sideTable";
            this.sideTable.TabIndex = 25;
            this.sideTable.Margin = new System.Windows.Forms.Padding(0);
            this.sideTable.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // playersView
            //
            this.playersView.Columns.Add("Contestant", 155, System.Windows.Forms.HorizontalAlignment.Left);
            this.playersView.Columns.Add("Money", 66, System.Windows.Forms.HorizontalAlignment.Right);
            this.playersView.Columns.Add("Points", 48, System.Windows.Forms.HorizontalAlignment.Right);
            this.playersView.Columns.Add("Status", 125, System.Windows.Forms.HorizontalAlignment.Left);
            this.playersView.Name = "playersView";
            this.playersView.TabIndex = 26;
            this.playersView.View = System.Windows.Forms.View.Details;
            this.playersView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.playersView.FullRowSelect = true;
            this.playersView.MultiSelect = false;
            this.playersView.TabStop = false;
            this.playersView.UseCompatibleStateImageBehavior = false;
            this.playersView.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.playersView.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // logList
            //
            this.logList.Name = "logList";
            this.logList.TabIndex = 27;
            this.logList.HorizontalScrollbar = true;
            this.logList.IntegralHeight = false;
            this.logList.TabStop = false;
            this.logList.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // footTable
            //
            this.footTable.ColumnCount = 6;
            this.footTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.footTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.footTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.footTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.footTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.footTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.footTable.RowCount = 1;
            this.footTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.footTable.Controls.Add(this.btnPause, 0, 0);
            this.footTable.Controls.Add(this.btnUndo, 1, 0);
            this.footTable.Controls.Add(this.btnOverride, 2, 0);
            this.footTable.Controls.Add(this.btnAudience, 3, 0);
            this.footTable.Controls.Add(this.btnWhistle, 4, 0);
            this.footTable.Controls.Add(this.btnStopSound, 5, 0);
            this.footTable.Name = "footTable";
            this.footTable.TabIndex = 28;
            this.footTable.Margin = new System.Windows.Forms.Padding(0);
            this.footTable.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnPause
            //
            this.btnPause.Name = "btnPause";
            this.btnPause.TabIndex = 29;
            this.btnPause.Text = "Pause clocks (P)";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.TabStop = false;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            this.btnPause.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnUndo
            //
            this.btnUndo.Name = "btnUndo";
            this.btnUndo.TabIndex = 30;
            this.btnUndo.Text = "Undo (Ctrl+Z)";
            this.btnUndo.UseVisualStyleBackColor = true;
            this.btnUndo.TabStop = false;
            this.btnUndo.Click += new System.EventHandler(this.btnUndo_Click);
            this.btnUndo.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnOverride
            //
            this.btnOverride.Name = "btnOverride";
            this.btnOverride.TabIndex = 31;
            this.btnOverride.Text = "Override scores...";
            this.btnOverride.UseVisualStyleBackColor = true;
            this.btnOverride.TabStop = false;
            this.btnOverride.Click += new System.EventHandler(this.btnOverride_Click);
            this.btnOverride.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnAudience
            //
            this.btnAudience.Name = "btnAudience";
            this.btnAudience.TabIndex = 32;
            this.btnAudience.Text = "Audience screen (F11)";
            this.btnAudience.UseVisualStyleBackColor = true;
            this.btnAudience.TabStop = false;
            this.btnAudience.Click += new System.EventHandler(this.btnAudience_Click);
            this.btnAudience.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnWhistle
            //
            this.btnWhistle.Name = "btnWhistle";
            this.btnWhistle.TabIndex = 33;
            this.btnWhistle.Text = "Steam whistle";
            this.btnWhistle.UseVisualStyleBackColor = true;
            this.btnWhistle.TabStop = false;
            this.btnWhistle.Click += new System.EventHandler(this.btnWhistle_Click);
            this.btnWhistle.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnStopSound
            //
            this.btnStopSound.Name = "btnStopSound";
            this.btnStopSound.TabIndex = 34;
            this.btnStopSound.Text = "Stop sound";
            this.btnStopSound.UseVisualStyleBackColor = true;
            this.btnStopSound.TabStop = false;
            this.btnStopSound.Click += new System.EventHandler(this.btnStopSound_Click);
            this.btnStopSound.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // HostForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1240, 780);
            this.Controls.Add(this.rootTable);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1020, 680);
            this.Name = "HostForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.KeyPreview = true;
            this.Text = "Otaku Jet Set: host";
            this.rootTable.ResumeLayout(false);
            this.headTable.ResumeLayout(false);
            this.playTable.ResumeLayout(false);
            this.optionsTable.ResumeLayout(false);
            this.sideTable.ResumeLayout(false);
            this.footTable.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.TableLayoutPanel rootTable;
        private System.Windows.Forms.TableLayoutPanel headTable;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMainClock;
        private System.Windows.Forms.Label lblShowClock;
        private System.Windows.Forms.TableLayoutPanel playTable;
        private System.Windows.Forms.Label lblPrompt;
        private System.Windows.Forms.Button btnMain;
        private System.Windows.Forms.TableLayoutPanel optionsTable;
        private System.Windows.Forms.Button btnOption1;
        private System.Windows.Forms.Button btnOption2;
        private System.Windows.Forms.Button btnOption3;
        private System.Windows.Forms.Button btnOption4;
        private System.Windows.Forms.Button btnOption5;
        private System.Windows.Forms.Button btnOption6;
        private System.Windows.Forms.Button btnOption7;
        private System.Windows.Forms.Button btnOption8;
        private System.Windows.Forms.Button btnOption9;
        private System.Windows.Forms.Label lblTopic;
        private System.Windows.Forms.Label lblTurnClock;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.Button btnAnswer1;
        private System.Windows.Forms.Button btnAnswer2;
        private System.Windows.Forms.Button btnAnswer3;
        private System.Windows.Forms.Button btnAnswer4;
        private System.Windows.Forms.TableLayoutPanel sideTable;
        private System.Windows.Forms.ListView playersView;
        private System.Windows.Forms.ListBox logList;
        private System.Windows.Forms.TableLayoutPanel footTable;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnUndo;
        private System.Windows.Forms.Button btnOverride;
        private System.Windows.Forms.Button btnAudience;
        private System.Windows.Forms.Button btnWhistle;
        private System.Windows.Forms.Button btnStopSound;
    }
}

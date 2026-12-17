namespace OtakuJetSet.Screens
{
    internal sealed partial class OverrideForm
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
            this.table = new System.Windows.Forms.TableLayoutPanel();
            this.lblMoney = new System.Windows.Forms.Label();
            this.lblName1 = new System.Windows.Forms.Label();
            this.numMoney1 = new System.Windows.Forms.NumericUpDown();
            this.lblName2 = new System.Windows.Forms.Label();
            this.numMoney2 = new System.Windows.Forms.NumericUpDown();
            this.lblName3 = new System.Windows.Forms.Label();
            this.numMoney3 = new System.Windows.Forms.NumericUpDown();
            this.lblName4 = new System.Windows.Forms.Label();
            this.numMoney4 = new System.Windows.Forms.NumericUpDown();
            this.lblName5 = new System.Windows.Forms.Label();
            this.numMoney5 = new System.Windows.Forms.NumericUpDown();
            this.lblRed = new System.Windows.Forms.Label();
            this.cmbRed = new System.Windows.Forms.ComboBox();
            this.lblScore1 = new System.Windows.Forms.Label();
            this.numScore1 = new System.Windows.Forms.NumericUpDown();
            this.lblScore2 = new System.Windows.Forms.Label();
            this.numScore2 = new System.Windows.Forms.NumericUpDown();
            this.lblWinner = new System.Windows.Forms.Label();
            this.cmbWinner = new System.Windows.Forms.ComboBox();
            this.lblMainClock = new System.Windows.Forms.Label();
            this.lblShowClock = new System.Windows.Forms.Label();
            this.numMainMinutes = new System.Windows.Forms.NumericUpDown();
            this.numMainSeconds = new System.Windows.Forms.NumericUpDown();
            this.numShowMinutes = new System.Windows.Forms.NumericUpDown();
            this.numShowSeconds = new System.Windows.Forms.NumericUpDown();
            this.lblClockHint = new System.Windows.Forms.Label();
            this.btnGoBack = new System.Windows.Forms.Button();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.table.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScore1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScore2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMainMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMainSeconds)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShowMinutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShowSeconds)).BeginInit();
            this.SuspendLayout();
            //
            // table
            //
            this.table.ColumnCount = 3;
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table.RowCount = 14;
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.table.Controls.Add(this.lblMoney, 0, 0);
            this.table.SetColumnSpan(this.lblMoney, 3);
            this.table.Controls.Add(this.lblName1, 0, 1);
            this.table.Controls.Add(this.numMoney1, 1, 1);
            this.table.SetColumnSpan(this.numMoney1, 2);
            this.table.Controls.Add(this.lblName2, 0, 2);
            this.table.Controls.Add(this.numMoney2, 1, 2);
            this.table.SetColumnSpan(this.numMoney2, 2);
            this.table.Controls.Add(this.lblName3, 0, 3);
            this.table.Controls.Add(this.numMoney3, 1, 3);
            this.table.SetColumnSpan(this.numMoney3, 2);
            this.table.Controls.Add(this.lblName4, 0, 4);
            this.table.Controls.Add(this.numMoney4, 1, 4);
            this.table.SetColumnSpan(this.numMoney4, 2);
            this.table.Controls.Add(this.lblName5, 0, 5);
            this.table.Controls.Add(this.numMoney5, 1, 5);
            this.table.SetColumnSpan(this.numMoney5, 2);
            this.table.Controls.Add(this.lblRed, 0, 6);
            this.table.Controls.Add(this.cmbRed, 1, 6);
            this.table.SetColumnSpan(this.cmbRed, 2);
            this.table.Controls.Add(this.lblScore1, 0, 7);
            this.table.Controls.Add(this.numScore1, 1, 7);
            this.table.SetColumnSpan(this.numScore1, 2);
            this.table.Controls.Add(this.lblScore2, 0, 8);
            this.table.Controls.Add(this.numScore2, 1, 8);
            this.table.SetColumnSpan(this.numScore2, 2);
            this.table.Controls.Add(this.lblWinner, 0, 9);
            this.table.Controls.Add(this.cmbWinner, 1, 9);
            this.table.SetColumnSpan(this.cmbWinner, 2);
            this.table.Controls.Add(this.lblMainClock, 0, 10);
            this.table.Controls.Add(this.lblShowClock, 0, 11);
            this.table.Controls.Add(this.numMainMinutes, 1, 10);
            this.table.Controls.Add(this.numMainSeconds, 2, 10);
            this.table.Controls.Add(this.numShowMinutes, 1, 11);
            this.table.Controls.Add(this.numShowSeconds, 2, 11);
            this.table.Controls.Add(this.lblClockHint, 0, 12);
            this.table.SetColumnSpan(this.lblClockHint, 3);
            this.table.Controls.Add(this.btnGoBack, 0, 13);
            this.table.Controls.Add(this.btnApply, 1, 13);
            this.table.Controls.Add(this.btnCancel, 2, 13);
            this.table.Name = "table";
            this.table.TabIndex = 0;
            this.table.Padding = new System.Windows.Forms.Padding(10);
            this.table.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblMoney
            //
            this.lblMoney.Name = "lblMoney";
            this.lblMoney.TabIndex = 1;
            this.lblMoney.Text = "Money (¥)";
            this.lblMoney.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMoney.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMoney.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblName1
            //
            this.lblName1.Name = "lblName1";
            this.lblName1.TabIndex = 2;
            this.lblName1.Text = "";
            this.lblName1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName1.UseMnemonic = false;
            this.lblName1.AutoEllipsis = true;
            this.lblName1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numMoney1
            //
            this.numMoney1.Name = "numMoney1";
            this.numMoney1.TabIndex = 3;
            this.numMoney1.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numMoney1.Increment = new decimal(new int[] { 250, 0, 0, 0 });
            this.numMoney1.ThousandsSeparator = true;
            this.numMoney1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblName2
            //
            this.lblName2.Name = "lblName2";
            this.lblName2.TabIndex = 4;
            this.lblName2.Text = "";
            this.lblName2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName2.UseMnemonic = false;
            this.lblName2.AutoEllipsis = true;
            this.lblName2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numMoney2
            //
            this.numMoney2.Name = "numMoney2";
            this.numMoney2.TabIndex = 5;
            this.numMoney2.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numMoney2.Increment = new decimal(new int[] { 250, 0, 0, 0 });
            this.numMoney2.ThousandsSeparator = true;
            this.numMoney2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblName3
            //
            this.lblName3.Name = "lblName3";
            this.lblName3.TabIndex = 6;
            this.lblName3.Text = "";
            this.lblName3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName3.UseMnemonic = false;
            this.lblName3.AutoEllipsis = true;
            this.lblName3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numMoney3
            //
            this.numMoney3.Name = "numMoney3";
            this.numMoney3.TabIndex = 7;
            this.numMoney3.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numMoney3.Increment = new decimal(new int[] { 250, 0, 0, 0 });
            this.numMoney3.ThousandsSeparator = true;
            this.numMoney3.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblName4
            //
            this.lblName4.Name = "lblName4";
            this.lblName4.TabIndex = 8;
            this.lblName4.Text = "";
            this.lblName4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName4.UseMnemonic = false;
            this.lblName4.AutoEllipsis = true;
            this.lblName4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numMoney4
            //
            this.numMoney4.Name = "numMoney4";
            this.numMoney4.TabIndex = 9;
            this.numMoney4.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numMoney4.Increment = new decimal(new int[] { 250, 0, 0, 0 });
            this.numMoney4.ThousandsSeparator = true;
            this.numMoney4.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblName5
            //
            this.lblName5.Name = "lblName5";
            this.lblName5.TabIndex = 10;
            this.lblName5.Text = "";
            this.lblName5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblName5.UseMnemonic = false;
            this.lblName5.AutoEllipsis = true;
            this.lblName5.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numMoney5
            //
            this.numMoney5.Name = "numMoney5";
            this.numMoney5.TabIndex = 11;
            this.numMoney5.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            this.numMoney5.Increment = new decimal(new int[] { 250, 0, 0, 0 });
            this.numMoney5.ThousandsSeparator = true;
            this.numMoney5.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblRed
            //
            this.lblRed.Name = "lblRed";
            this.lblRed.TabIndex = 12;
            this.lblRed.Text = "In the red";
            this.lblRed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblRed.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // cmbRed
            //
            this.cmbRed.Name = "cmbRed";
            this.cmbRed.TabIndex = 13;
            this.cmbRed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRed.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblScore1
            //
            this.lblScore1.Name = "lblScore1";
            this.lblScore1.TabIndex = 14;
            this.lblScore1.Text = "Points";
            this.lblScore1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblScore1.UseMnemonic = false;
            this.lblScore1.AutoEllipsis = true;
            this.lblScore1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numScore1
            //
            this.numScore1.Name = "numScore1";
            this.numScore1.TabIndex = 15;
            this.numScore1.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblScore2
            //
            this.lblScore2.Name = "lblScore2";
            this.lblScore2.TabIndex = 16;
            this.lblScore2.Text = "Points";
            this.lblScore2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblScore2.UseMnemonic = false;
            this.lblScore2.AutoEllipsis = true;
            this.lblScore2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numScore2
            //
            this.numScore2.Name = "numScore2";
            this.numScore2.TabIndex = 17;
            this.numScore2.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblWinner
            //
            this.lblWinner.Name = "lblWinner";
            this.lblWinner.TabIndex = 18;
            this.lblWinner.Text = "Declare Grand Final winner";
            this.lblWinner.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblWinner.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // cmbWinner
            //
            this.cmbWinner.Name = "cmbWinner";
            this.cmbWinner.TabIndex = 19;
            this.cmbWinner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWinner.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblMainClock
            //
            this.lblMainClock.Name = "lblMainClock";
            this.lblMainClock.TabIndex = 20;
            this.lblMainClock.Text = "Clock";
            this.lblMainClock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMainClock.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblShowClock
            //
            this.lblShowClock.Name = "lblShowClock";
            this.lblShowClock.TabIndex = 21;
            this.lblShowClock.Text = "Show clock";
            this.lblShowClock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblShowClock.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numMainMinutes
            //
            this.numMainMinutes.Name = "numMainMinutes";
            this.numMainMinutes.TabIndex = 22;
            this.numMainMinutes.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.numMainMinutes.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numMainSeconds
            //
            this.numMainSeconds.Name = "numMainSeconds";
            this.numMainSeconds.TabIndex = 23;
            this.numMainSeconds.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            this.numMainSeconds.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numShowMinutes
            //
            this.numShowMinutes.Name = "numShowMinutes";
            this.numShowMinutes.TabIndex = 24;
            this.numShowMinutes.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            this.numShowMinutes.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // numShowSeconds
            //
            this.numShowSeconds.Name = "numShowSeconds";
            this.numShowSeconds.TabIndex = 25;
            this.numShowSeconds.Maximum = new decimal(new int[] { 59, 0, 0, 0 });
            this.numShowSeconds.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // lblClockHint
            //
            this.lblClockHint.Name = "lblClockHint";
            this.lblClockHint.TabIndex = 26;
            this.lblClockHint.Text = "Clocks are minutes and seconds. The game clocks wait while this window is open.";
            this.lblClockHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblClockHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblClockHint.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnGoBack
            //
            this.btnGoBack.Name = "btnGoBack";
            this.btnGoBack.TabIndex = 29;
            this.btnGoBack.Text = "Go back a part...";
            this.btnGoBack.UseVisualStyleBackColor = true;
            this.btnGoBack.Click += new System.EventHandler(this.btnGoBack_Click);
            this.btnGoBack.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnApply
            //
            this.btnApply.Name = "btnApply";
            this.btnApply.TabIndex = 27;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            this.btnApply.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // btnCancel
            //
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.TabIndex = 28;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            //
            // OverrideForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(440, 520);
            this.Controls.Add(this.table);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "OverrideForm";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.AcceptButton = this.btnApply;
            this.CancelButton = this.btnCancel;
            this.Text = "Override";
            this.table.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numMoney1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMoney5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScore1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScore2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMainMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMainSeconds)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShowMinutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numShowSeconds)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel table;
        private System.Windows.Forms.Label lblMoney;
        private System.Windows.Forms.Label lblName1;
        private System.Windows.Forms.NumericUpDown numMoney1;
        private System.Windows.Forms.Label lblName2;
        private System.Windows.Forms.NumericUpDown numMoney2;
        private System.Windows.Forms.Label lblName3;
        private System.Windows.Forms.NumericUpDown numMoney3;
        private System.Windows.Forms.Label lblName4;
        private System.Windows.Forms.NumericUpDown numMoney4;
        private System.Windows.Forms.Label lblName5;
        private System.Windows.Forms.NumericUpDown numMoney5;
        private System.Windows.Forms.Label lblRed;
        private System.Windows.Forms.ComboBox cmbRed;
        private System.Windows.Forms.Label lblScore1;
        private System.Windows.Forms.NumericUpDown numScore1;
        private System.Windows.Forms.Label lblScore2;
        private System.Windows.Forms.NumericUpDown numScore2;
        private System.Windows.Forms.Label lblWinner;
        private System.Windows.Forms.ComboBox cmbWinner;
        private System.Windows.Forms.Label lblMainClock;
        private System.Windows.Forms.Label lblShowClock;
        private System.Windows.Forms.NumericUpDown numMainMinutes;
        private System.Windows.Forms.NumericUpDown numMainSeconds;
        private System.Windows.Forms.NumericUpDown numShowMinutes;
        private System.Windows.Forms.NumericUpDown numShowSeconds;
        private System.Windows.Forms.Label lblClockHint;
        private System.Windows.Forms.Button btnGoBack;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
    }
}

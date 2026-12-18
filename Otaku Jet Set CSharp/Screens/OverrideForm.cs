using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using OtakuJetSet.Game;

namespace OtakuJetSet.Screens
{
    /// <summary>Operator corrections. Only values that were changed here are applied.</summary>
    internal sealed partial class OverrideForm : Form
    {
        private const string Nobody = "(nobody)";
        private const string NoChange = "(no change)";

        private readonly GameSession session;
        private readonly Label[] names;
        private readonly NumericUpDown[] money;
        private readonly IList<Contestant> scorers;
        private readonly CountdownClock mainClock;
        private readonly int[] shownMoney;
        private readonly int shownShowSeconds;
        private readonly int shownMainSeconds;

        public OverrideForm(GameSession session)
        {
            InitializeComponent();
            this.session = session;
            names = new[] { lblName1, lblName2, lblName3, lblName4, lblName5 };
            money = new[] { numMoney1, numMoney2, numMoney3, numMoney4, numMoney5 };
            for (int i = 0; i < names.Length; i++)
            {
                names[i].Text = session.Contestants[i].Name;
                money[i].Value = Math.Min(money[i].Maximum, session.Contestants[i].Money);
                money[i].Enabled = session.Setup.KeepsMoney; // No money is kept in a semifinal.
            }

            shownMoney = money.Select(m => (int)m.Value).ToArray();
            btnGoBack.Enabled = session.CanGoBack;

            InTheRedRound red = session.Red;
            cmbRed.Items.Add(Nobody);
            if (red != null)
            {
                cmbRed.Items.AddRange(session.Contestants.Where(c => c.IsActive).ToArray<object>());
                cmbRed.SelectedItem = (object)red.InTheRed ?? Nobody;
            }
            else cmbRed.SelectedIndex = 0;
            cmbRed.Enabled = red != null;

            scorers = session.Bracket != null ? session.Bracket.Players : session.Final != null ? session.Final.Players : null;
            int limit = session.Final != null ? session.Final.PointsToWin : Rules.BracketPointsToWin;
            numScore1.Maximum = numScore2.Maximum = limit;
            numScore1.Enabled = numScore2.Enabled = scorers != null;
            if (scorers != null)
            {
                lblScore1.Text = scorers[0].Name + " points";
                lblScore2.Text = scorers[1].Name + " points";
                numScore1.Value = ScoreOf(0);
                numScore2.Value = ScoreOf(1);
            }

            cmbWinner.Items.Add(NoChange);
            if (session.Final != null) cmbWinner.Items.AddRange(session.Final.Players.ToArray<object>());
            cmbWinner.SelectedIndex = 0;
            cmbWinner.Enabled = session.Final != null;

            bool finalWaiting = session.Final != null && !session.Final.ClockStarted;
            if (red != null && red.State != RedState.Over) mainClock = red.RoundClock;
            else if (session.Final != null) mainClock = session.Final.FinalClock;
            lblMainClock.Text = red != null ? "Round clock" : "Grand Final clock";
            shownMainSeconds = mainClock == null ? 0
                : (int)Math.Ceiling((finalWaiting ? session.FinalTime : mainClock.Remaining).TotalSeconds);
            ShowTime(numMainMinutes, numMainSeconds, shownMainSeconds);
            numMainMinutes.Enabled = numMainSeconds.Enabled = mainClock != null;

            shownShowSeconds = (int)Math.Ceiling(session.ShowClock.Remaining.TotalSeconds);
            ShowTime(numShowMinutes, numShowSeconds, shownShowSeconds);
        }

        private int ScoreOf(int index)
        {
            return session.Bracket != null ? session.Bracket.ScoreOf(scorers[index]) : session.Final.ScoreOf(scorers[index]);
        }

        private static void ShowTime(NumericUpDown minutes, NumericUpDown seconds, int total)
        {
            minutes.Value = Math.Min(minutes.Maximum, total / 60);
            seconds.Value = total % 60;
        }

        private static int ReadTime(NumericUpDown minutes, NumericUpDown seconds)
        {
            return (int)minutes.Value * 60 + (int)seconds.Value;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ScreenFit.KeepOnScreen(this);
        }

        private void btnGoBack_Click(object sender, EventArgs e)
        {
            string question = "Go back to " + session.PreviousPart + "?" + (session.PartHasStarted
                ? "\n\nEverything played since then is lost" + (session.Red == null || !session.Setup.KeepsMoney ? "." : ", and the money returns to what it was.") : "");
            if (MessageBox.Show(this, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            session.Do("go-back");
            DialogResult = DialogResult.OK;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            int first = (int)numScore1.Value, second = (int)numScore2.Value;
            if (scorers != null && first == numScore1.Maximum && second == numScore2.Maximum)
            {
                MessageBox.Show(this, "Both contestants cannot have the winning score.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            for (int i = 0; i < money.Length; i++)
                if ((int)money[i].Value != shownMoney[i]) session.Do("set-money", i, (int)money[i].Value);
            var red = cmbRed.SelectedItem as Contestant;
            if (session.Red != null && red != session.Red.InTheRed) session.Do("set-red", session.IndexOf(red));

            int mainSeconds = ReadTime(numMainMinutes, numMainSeconds);
            if (mainClock != null && mainSeconds != shownMainSeconds) session.Do("set-main-clock", mainSeconds);
            int showSeconds = ReadTime(numShowMinutes, numShowSeconds);
            if (showSeconds != shownShowSeconds) session.Do("set-show-clock", showSeconds);

            if (scorers != null && (first != ScoreOf(0) || second != ScoreOf(1))) session.Do("set-scores", first, second);
            var winner = cmbWinner.SelectedItem as Contestant;
            if (winner != null) session.Do("set-winner", session.IndexOf(winner));
            DialogResult = DialogResult.OK;
        }
    }
}

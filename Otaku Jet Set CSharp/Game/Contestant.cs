using System;

namespace OtakuJetSet.Game
{
    public sealed class Contestant
    {
        /// <param name="previousWins">Shows won before this one. Only a champion has any; a champion has at least one.</param>
        /// <param name="previousWinnings">The cash those wins paid, in yen.</param>
        public Contestant(string name, int podium, int previousAppearances = 0, bool isChampion = false,
            bool hadLastAppearance = false, int previousWins = 0, int previousWinnings = 0)
        {
            Name = name;
            Podium = podium;
            PreviousAppearances = previousAppearances;
            IsChampion = isChampion;
            HadLastAppearance = hadLastAppearance;
            PreviousWins = isChampion ? Math.Max(1, previousWins) : 0;
            PreviousWinnings = isChampion ? Math.Max(0, previousWinnings) : 0;
        }

        public string Name { get; private set; }
        /// <summary>1 to 5. Also the order of play.</summary>
        public int Podium { get; private set; }
        public int PreviousAppearances { get; private set; }
        public bool IsChampion { get; private set; }
        /// <summary>Was not supposed to return, but the operator started the show anyway.</summary>
        public bool HadLastAppearance { get; private set; }
        public int PreviousWins { get; private set; }
        public int PreviousWinnings { get; private set; }
        public int Money { get; internal set; }
        /// <summary>Counts the operator's corrections, so that an undo does not change a corrected amount.</summary>
        internal int MoneyCorrections { get; set; }
        /// <summary>The In the Red round that knocked this contestant out, or 0.</summary>
        public int EliminatedInRound { get; internal set; }

        public bool IsActive { get { return EliminatedInRound == 0; } }
        public int Appearances { get { return PreviousAppearances + 1; } }
        public override string ToString() { return Name; }
    }

    /// <summary>Where a contestant's show ended.</summary>
    public enum Finish { OutInTheRed, LostLowerBracket, LostGrandFinal, Won }

    /// <summary>What a contestant leaves with, and whether they may come back.</summary>
    public sealed class ContestantResult
    {
        /// <summary>A regular show. A bracket finalist who did not win counts as the Grand Final loser.</summary>
        public ContestantResult(Contestant contestant, bool isWinner)
            : this(contestant, isWinner ? Finish.Won : contestant.IsActive ? Finish.LostGrandFinal : Finish.OutInTheRed) { }

        /// <param name="jackpot">The Jet Set Jackpot, which the winner of the championship wins.</param>
        public ContestantResult(Contestant contestant, Finish finish, ShowKind kind = ShowKind.Regular, int jackpot = 0)
        {
            Contestant = contestant;
            Finish = finish;
            Kind = kind;
            IsWinner = finish == Finish.Won;
            ReachedBracketFinal = finish != Finish.OutInTheRed;
            Wins = contestant.PreviousWins;
            Winnings = contestant.PreviousWinnings;

            if (kind != ShowKind.Regular)
            {
                // The tournament pays by its own table, and nobody plays again after it.
                bool championship = kind == ShowKind.Championship;
                if (finish == Finish.OutInTheRed) Prize = championship ? Rules.ChampionshipEarlyPrize : Rules.SemifinalEarlyPrize;
                else if (finish == Finish.LostLowerBracket) Prize = championship ? Rules.ChampionshipLowerLoserPrize : Rules.SemifinalLowerLoserPrize;
                else if (finish == Finish.LostGrandFinal) Prize = championship ? Rules.ChampionshipFinalLoserPrize : Rules.SemifinalFinalLoserPrize;
                else if (championship) Prize = jackpot;
                if (championship && finish >= Finish.LostGrandFinal) ScoreCash = contestant.Money;
                Cash = Prize + ScoreCash;
                return;
            }

            if (IsWinner)
            {
                Wins++;
                Winnings += contestant.Money;
                ScoreCash = contestant.Money;
                Retires = Wins >= Rules.MaximumWins;
            }
            else if (ReachedBracketFinal) Prize = Rules.BracketFinalistPrize;
            else if (!contestant.IsChampion && contestant.Appearances >= Rules.MaximumAppearances) Prize = Rules.ThreeAppearancesPrize;

            StaysChampion = IsWinner && !Retires;
            CanReturn = StaysChampion || (!IsWinner && !contestant.HadLastAppearance && !ReachedBracketFinal &&
                !contestant.IsChampion && contestant.Appearances < Rules.MaximumAppearances);
            LeavesAsChampion = Retires || (contestant.IsChampion && !IsWinner);
            RaisedToMinimum = LeavesAsChampion && Winnings < Rules.ChampionMinimumPayout;
            // A champion who goes on has won this much so far; everybody else has only this show's prize.
            Cash = (Wins == 0 ? 0 : RaisedToMinimum ? Rules.ChampionMinimumPayout : Winnings) + Prize;
            Donation = Math.Max(0, Cash - Rules.CashLimit);
        }

        public Contestant Contestant { get; private set; }
        public Finish Finish { get; private set; }
        public ShowKind Kind { get; private set; }
        public bool IsWinner { get; private set; }
        public bool ReachedBracketFinal { get; private set; }
        /// <summary>In a regular show only. Nobody returns after a tournament show.</summary>
        public bool CanReturn { get; private set; }
        /// <summary>The winner, unless this was the fifth win.</summary>
        public bool StaysChampion { get; private set; }
        /// <summary>Won for the fifth time and retires undefeated.</summary>
        public bool Retires { get; private set; }
        /// <summary>A defeated or retiring champion, who is now paid what the wins brought.</summary>
        public bool LeavesAsChampion { get; private set; }
        /// <summary>The wins paid less than the minimum for a champion, so the minimum is paid.</summary>
        public bool RaisedToMinimum { get; private set; }
        /// <summary>Shows won, this one included. Kept for the seeding of the semifinals.</summary>
        public int Wins { get; private set; }
        /// <summary>The cash of all the shows won, this one included, before the minimum and the limit.</summary>
        public int Winnings { get; private set; }
        /// <summary>The fixed cash prize of this show: for a last appearance, or from the tournament table.</summary>
        public int Prize { get; private set; }
        /// <summary>The money of this game, when it is paid: to the winner, and to both Grand Final players of the championship.</summary>
        public int ScoreCash { get; private set; }
        /// <summary>All the cash won so far, this show included. Convention admission is not cash.</summary>
        public int Cash { get; private set; }
        /// <summary>The part of the cash above the limit, which goes to a 501(c)(3) of the player's choice.</summary>
        public int Donation { get; private set; }

        public string Describe()
        {
            return Kind == ShowKind.Regular ? DescribeRegular() : DescribeTournament();
        }

        private string DescribeRegular()
        {
            string text;
            if (IsWinner)
            {
                text = (Retires ? "Retires undefeated after " + Wins + " wins"
                    : Contestant.IsChampion ? "Keeps the championship" : "New champion") +
                    ", wins the convention admission and " + Rules.Yen(ScoreCash) + " cash";
                if (Retires) text += ". Leaves with " + Leaving();
                else if (Wins > 1) text += ". " + Rules.Yen(Winnings) + " in " + Wins + " wins so far";
            }
            else if (Contestant.IsChampion)
                text = "Defeated champion" + (ReachedBracketFinal ? ", reached the bracket finals" : "") +
                    "; last appearance. Keeps " + Leaving();
            else if (ReachedBracketFinal) text = "Reached the bracket finals; last appearance";
            else if (CanReturn)
            {
                int left = Rules.MaximumAppearances - Contestant.Appearances;
                text = "Can play again (" + left + (left == 1 ? " appearance" : " appearances") + " left)";
            }
            else if (Contestant.HadLastAppearance && Contestant.Appearances < Rules.MaximumAppearances)
                text = "Already had their last appearance";
            else text = "Played three times; last appearance";

            if (Prize > 0) text += ". Wins " + Rules.Yen(Prize);
            if (Donation > 0)
                text += ". Has won " + Rules.Yen(Cash) + ": the " + Rules.Yen(Donation) + " over " + Rules.Yen(Rules.CashLimit) +
                    " goes to a 501(c)(3) of their choice";
            return text;
        }

        /// <summary>What the wins of a champion who leaves come to.</summary>
        private string Leaving()
        {
            string wins = Wins + (Wins == 1 ? " win" : " wins");
            return RaisedToMinimum
                ? Rules.Yen(Rules.ChampionMinimumPayout) + ", the minimum for a champion (" + Rules.Yen(Winnings) + " from " + wins + ")"
                : Rules.Yen(Winnings) + " from " + wins;
        }

        private string DescribeTournament()
        {
            bool championship = Kind == ShowKind.Championship;
            string text = IsWinner ? (championship ? "Wins the Tournament of Champions" : "Wins the semifinal and goes to the championship")
                : Finish == Finish.LostGrandFinal ? "Lost the Grand Final"
                : Finish == Finish.LostLowerBracket ? "Lost the Lower Bracket Final"
                : "Eliminated in round " + Contestant.EliminatedInRound;
            if (IsWinner && championship) text += ". Wins the Jet Set Jackpot of " + Rules.Yen(Prize);
            else if (Prize > 0) text += ". Wins " + Rules.Yen(Prize);
            if (ScoreCash > 0) text += " and their score of " + Rules.Yen(ScoreCash) + ": " + Rules.Yen(Cash);
            return text;
        }
    }
}

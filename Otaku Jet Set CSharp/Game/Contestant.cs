namespace OtakuJetSet.Game
{
    public sealed class Contestant
    {
        public Contestant(string name, int podium, int previousAppearances = 0, bool isChampion = false,
            bool hadLastAppearance = false)
        {
            Name = name;
            Podium = podium;
            PreviousAppearances = previousAppearances;
            IsChampion = isChampion;
            HadLastAppearance = hadLastAppearance;
        }

        public string Name { get; private set; }
        /// <summary>1 to 5. Also the order of play.</summary>
        public int Podium { get; private set; }
        public int PreviousAppearances { get; private set; }
        public bool IsChampion { get; private set; }
        /// <summary>Was not supposed to return, but the operator started the show anyway.</summary>
        public bool HadLastAppearance { get; private set; }
        public int Money { get; internal set; }
        /// <summary>Counts the operator's corrections, so that an undo does not change a corrected amount.</summary>
        internal int MoneyCorrections { get; set; }
        /// <summary>The In the Red round that knocked this contestant out, or 0.</summary>
        public int EliminatedInRound { get; internal set; }

        public bool IsActive { get { return EliminatedInRound == 0; } }
        public int Appearances { get { return PreviousAppearances + 1; } }
        public override string ToString() { return Name; }
    }

    /// <summary>What a contestant leaves with, and whether they may come back.</summary>
    public sealed class ContestantResult
    {
        public ContestantResult(Contestant contestant, bool isWinner)
        {
            Contestant = contestant;
            IsWinner = isWinner;
            ReachedBracketFinal = contestant.IsActive;
            WinsBluRay = ReachedBracketFinal || contestant.Appearances >= Rules.MaximumAppearances;
            CanReturn = isWinner ||
                (!contestant.HadLastAppearance && !ReachedBracketFinal && !contestant.IsChampion && contestant.Appearances < Rules.MaximumAppearances);
        }

        public Contestant Contestant { get; private set; }
        public bool IsWinner { get; private set; }
        public bool ReachedBracketFinal { get; private set; }
        public bool WinsBluRay { get; private set; }
        public bool CanReturn { get; private set; }

        public string Describe()
        {
            string text;
            if (IsWinner)
            {
                text = (Contestant.IsChampion ? "Keeps the championship" : "New champion") +
                    ", wins the convention admission and " + Rules.Yen(Contestant.Money) + " cash";
            }
            else if (ReachedBracketFinal) text = "Reached the bracket finals; last appearance";
            else if (Contestant.IsChampion) text = "Defeated champion; last appearance";
            else if (CanReturn)
            {
                int left = Rules.MaximumAppearances - Contestant.Appearances;
                text = "Can play again (" + left + (left == 1 ? " appearance" : " appearances") + " left)";
            }
            else if (Contestant.HadLastAppearance && Contestant.Appearances < Rules.MaximumAppearances)
                text = "Already had their last appearance";
            else text = "Played three times; last appearance";
            return WinsBluRay ? text + ". Golden Belt Otaku Game Show Blu-ray" : text;
        }
    }
}

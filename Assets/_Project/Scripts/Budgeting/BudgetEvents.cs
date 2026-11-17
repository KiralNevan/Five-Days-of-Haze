namespace FiveDaysOfHaze.Budgeting
{
    public readonly struct BudgetChanged
    {
        public readonly long Damkar;
        public readonly long WaterBombing;
        public readonly long Logistik;
        public readonly long LainLain;
        public readonly float SkimPercent;

        public BudgetChanged(long damkar, long waterBombing, long logistik, long lainLain, float skimPercent)
        {
            Damkar = damkar;
            WaterBombing = waterBombing;
            Logistik = logistik;
            LainLain = lainLain;
            SkimPercent = skimPercent;
        }
    }

    public readonly struct BudgetAllocated
    {
        public readonly BudgetCategory Category;
        public readonly long Amount;

        public BudgetAllocated(BudgetCategory category, long amount)
        {
            Category = category;
            Amount = amount;
        }
    }

    public readonly struct BudgetCommitted
    {
        public readonly long TotalAllocated;
        public readonly float SkimPercent;

        public BudgetCommitted(long totalAllocated, float skimPercent)
        {
            TotalAllocated = totalAllocated;
            SkimPercent = skimPercent;
        }
    }
}

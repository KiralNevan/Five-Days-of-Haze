using System;
using UnityEngine;

namespace FiveDaysOfHaze.Budgeting
{
    [Serializable]
    public struct BudgetSettings
    {
        public long totalBudget;
        public long damkar;
        public long waterBombing;
        public long logistik;
        public long lainLain;
        public float maxSkimPercent;
        public float corruptionPerSkimPercent;
        public float damkarWarningShare;

        public static BudgetSettings Default => new BudgetSettings
        {
            totalBudget = 310_000_000L,
            damkar = 62_000_000L,
            waterBombing = 120_000_000L,
            logistik = 85_000_000L,
            lainLain = 43_000_000L,
            maxSkimPercent = 15f,
            corruptionPerSkimPercent = 1f,
            damkarWarningShare = 0.20f
        };
    }
}

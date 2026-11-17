using UnityEngine;

namespace FiveDaysOfHaze.Budgeting
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Budget Config", fileName = "BudgetConfig")]
    public sealed class BudgetConfig : ScriptableObject
    {
        [SerializeField] private BudgetSettings settings = BudgetSettings.Default;

        public BudgetSettings Settings => settings;

        public void Configure(BudgetSettings value)
        {
            settings = value;
        }
    }
}

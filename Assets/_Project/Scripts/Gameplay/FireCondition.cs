using System;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;

namespace FiveDaysOfHaze.Gameplay
{
    public sealed class FireCondition
    {
        public const string ResidentsIgnoredFlagId = "fire.residents_ignored";

        private readonly EventBus _bus;
        private readonly BudgetManager _budget;
        private readonly GameState _state;
        private readonly FireParameterSettings _settings;

        public FireCondition(EventBus bus, BudgetManager budget, GameState state, FireParameterSettings? settings = null)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _budget = budget ?? throw new ArgumentNullException(nameof(budget));
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _settings = settings ?? FireParameterSettings.Default;

            _bus.Subscribe<BudgetChanged>(_ => Recalculate());
            _bus.Subscribe<BudgetCommitted>(_ => Recalculate());
            _bus.Subscribe<FlagChanged>(_ => Recalculate());

            Recalculate(publish: false);
        }

        public float Containment { get; private set; }

        public bool ApiTertangani { get; private set; }

        public bool ResidentsIgnored => _state.HasFlag(ResidentsIgnoredFlagId);

        public void Recalculate()
        {
            Recalculate(publish: true);
        }

        private void Recalculate(bool publish)
        {
            var containment = 0f;
            if (_budget.IsCommitted)
            {
                var baseline = _budget.Settings.damkar + _budget.Settings.waterBombing;
                var effective = _budget.Effective(BudgetCategory.Damkar) + _budget.Effective(BudgetCategory.WaterBombing);
                containment = baseline > 0L
                    ? Math.Clamp(100f * effective / baseline, 0f, 100f)
                    : 100f;
            }

            var apiTertangani = _budget.IsCommitted
                && !ResidentsIgnored
                && containment >= _settings.requiredContainmentPercent;

            var changed = Math.Abs(containment - Containment) > 0.0001f || apiTertangani != ApiTertangani;
            Containment = containment;
            ApiTertangani = apiTertangani;

            if (publish && changed)
            {
                _bus.Publish(new FireConditionChanged(containment, apiTertangani));
            }
        }
    }
}

using System;
using FiveDaysOfHaze.Core;

namespace FiveDaysOfHaze.Budgeting
{
    public sealed class BudgetManager
    {
        private const int CategoryCount = 4;

        private readonly EventBus _bus;
        private readonly long[] _allocations = new long[CategoryCount];
        private BudgetSettings _settings;
        private float _skimPercent;

        public BudgetManager(EventBus bus, BudgetSettings settings)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _settings = settings.totalBudget > 0L ? settings : BudgetSettings.Default;
            Reset();
        }

        public BudgetSettings Settings => _settings;

        public long TotalBudget => _settings.totalBudget;

        public float SkimPercent => _skimPercent;

        public float MaxSkimPercent => _settings.maxSkimPercent;

        public bool IsCommitted { get; private set; }

        public long TotalAllocated
        {
            get
            {
                long total = 0L;
                for (var i = 0; i < CategoryCount; i++)
                {
                    total += _allocations[i];
                }

                return total;
            }
        }

        public long SkimAmount => (long)Math.Round(TotalAllocated * (_skimPercent / 100f), MidpointRounding.AwayFromZero);

        public long EffectiveTotal => TotalAllocated - SkimAmount;

        public long Allocated(BudgetCategory category)
        {
            return _allocations[(int)category];
        }

        public long Effective(BudgetCategory category)
        {
            return (long)Math.Round(_allocations[(int)category] * (1f - (_skimPercent / 100f)), MidpointRounding.AwayFromZero);
        }

        public void Reset()
        {
            _allocations[(int)BudgetCategory.Damkar] = Math.Max(0L, _settings.damkar);
            _allocations[(int)BudgetCategory.WaterBombing] = Math.Max(0L, _settings.waterBombing);
            _allocations[(int)BudgetCategory.Logistik] = Math.Max(0L, _settings.logistik);
            _allocations[(int)BudgetCategory.LainLain] = Math.Max(0L, _settings.lainLain);
            _skimPercent = 0f;
            IsCommitted = false;
            PublishChanged();
        }

        public bool SetAllocations(long damkar, long waterBombing, long logistik, long lainLain)
        {
            if (IsCommitted)
            {
                return false;
            }

            if (damkar < 0L || waterBombing < 0L || logistik < 0L || lainLain < 0L)
            {
                return false;
            }

            if (damkar + waterBombing + logistik + lainLain > TotalBudget)
            {
                return false;
            }

            if (_allocations[(int)BudgetCategory.Damkar] == damkar
                && _allocations[(int)BudgetCategory.WaterBombing] == waterBombing
                && _allocations[(int)BudgetCategory.Logistik] == logistik
                && _allocations[(int)BudgetCategory.LainLain] == lainLain)
            {
                return true;
            }

            _allocations[(int)BudgetCategory.Damkar] = damkar;
            _allocations[(int)BudgetCategory.WaterBombing] = waterBombing;
            _allocations[(int)BudgetCategory.Logistik] = logistik;
            _allocations[(int)BudgetCategory.LainLain] = lainLain;
            PublishChanged();
            return true;
        }

        public bool SetAllocation(BudgetCategory category, long amount)
        {
            if (amount < 0L)
            {
                return false;
            }

            var next = (long[])_allocations.Clone();
            next[(int)category] = amount;
            return SetAllocations(next[0], next[1], next[2], next[3]);
        }

        public bool SetSkimPercent(float percent)
        {
            if (IsCommitted)
            {
                return false;
            }

            var clamped = Math.Clamp(percent, 0f, Math.Max(0f, _settings.maxSkimPercent));
            if (Math.Abs(clamped - _skimPercent) < 0.0001f)
            {
                return true;
            }

            _skimPercent = clamped;
            PublishChanged();
            return true;
        }

        public bool Commit()
        {
            if (IsCommitted)
            {
                return false;
            }

            IsCommitted = true;
            for (var i = 0; i < CategoryCount; i++)
            {
                _bus.Publish(new BudgetAllocated((BudgetCategory)i, _allocations[i]));
            }

            _bus.Publish(new BudgetCommitted(TotalAllocated, _skimPercent));
            return true;
        }

        private void PublishChanged()
        {
            _bus.Publish(new BudgetChanged(
                _allocations[(int)BudgetCategory.Damkar],
                _allocations[(int)BudgetCategory.WaterBombing],
                _allocations[(int)BudgetCategory.Logistik],
                _allocations[(int)BudgetCategory.LainLain],
                _skimPercent));
        }
    }
}

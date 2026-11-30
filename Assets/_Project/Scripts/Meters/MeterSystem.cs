using System;
using FiveDaysOfHaze.Core;

namespace FiveDaysOfHaze.Meters
{
    public sealed class MeterSystem
    {
        public const float MaxValue = 100f;

        private readonly EventBus _bus;
        private readonly IMeterRuleSource _rules;

        public MeterSystem(EventBus bus, IMeterRuleSource rules)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _rules = rules != null ? rules : throw new ArgumentNullException(nameof(rules));
        }

        public float Corruption { get; private set; }
        public float Suspicion { get; private set; }
        public bool IsBusted { get; private set; }

        public bool Apply(string ruleId)
        {
            if (!_rules.TryGet(ruleId, out var rule))
            {
                return false;
            }

            if (rule.corruptionDelta != 0f)
            {
                Add(MeterType.Corruption, rule.corruptionDelta, ruleId);
            }

            if (rule.suspicionDelta != 0f)
            {
                Add(MeterType.Suspicion, rule.suspicionDelta, ruleId);
            }

            return true;
        }

        public void Add(MeterType type, float delta, string reason)
        {
            var before = Get(type);
            var after = Math.Clamp(before + delta, 0f, MaxValue);
            if (after == before)
            {
                return;
            }

            Commit(type, before, after, reason);
        }

        public void Set(MeterType type, float value, string reason = "set")
        {
            var before = Get(type);
            var after = Math.Clamp(value, 0f, MaxValue);
            if (after == before)
            {
                return;
            }

            Commit(type, before, after, reason);
        }

        public void Reset(float corruption = 0f, float suspicion = 0f, bool clearBusted = true)
        {
            Corruption = Math.Clamp(corruption, 0f, MaxValue);
            Suspicion = Math.Clamp(suspicion, 0f, MaxValue);
            if (clearBusted)
            {
                IsBusted = false;
            }
        }

        public void Restore(float corruption, float suspicion, bool busted)
        {
            Corruption = Math.Clamp(corruption, 0f, MaxValue);
            Suspicion = Math.Clamp(suspicion, 0f, MaxValue);
            IsBusted = busted;
        }

        private float Get(MeterType type)
        {
            return type == MeterType.Corruption ? Corruption : Suspicion;
        }

        private void Commit(MeterType type, float before, float after, string reason)
        {
            if (type == MeterType.Corruption)
            {
                Corruption = after;
            }
            else
            {
                Suspicion = after;
            }

            _bus.Publish(new MeterChanged(type, before, after, after - before, reason));

            if (type == MeterType.Suspicion && after >= MaxValue && !IsBusted)
            {
                IsBusted = true;
                _bus.Publish(new MeterMaxed(MeterType.Suspicion));
            }
        }
    }
}

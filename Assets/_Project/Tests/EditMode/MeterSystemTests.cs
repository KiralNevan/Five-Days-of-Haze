using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class MeterSystemTests
    {
        private sealed class FakeRuleSource : IMeterRuleSource
        {
            private readonly Dictionary<string, MeterRule> _rules = new Dictionary<string, MeterRule>();

            public FakeRuleSource(params MeterRule[] rules)
            {
                foreach (var rule in rules)
                {
                    _rules[rule.id] = rule;
                }
            }

            public bool TryGet(string ruleId, out MeterRule rule)
            {
                if (string.IsNullOrEmpty(ruleId))
                {
                    rule = default;
                    return false;
                }

                return _rules.TryGetValue(ruleId, out rule);
            }
        }

        private EventBus _bus;
        private MeterSystem _meters;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _meters = new MeterSystem(_bus, new FakeRuleSource(
                new MeterRule("test.both", 4f, 2f),
                new MeterRule("test.only_suspicion", 0f, 5f)));
        }

        [Test]
        public void Add_ClampsAtZeroAndHundred()
        {
            _meters.Add(MeterType.Suspicion, -50f, "floor");
            Assert.AreEqual(0f, _meters.Suspicion);

            _meters.Add(MeterType.Corruption, 150f, "ceiling");
            Assert.AreEqual(100f, _meters.Corruption);
        }

        [Test]
        public void Add_RaisesChangedWithCorrectPayload()
        {
            MeterChanged received = default;
            var count = 0;
            _bus.Subscribe<MeterChanged>(evt =>
            {
                received = evt;
                count++;
            });

            _meters.Add(MeterType.Corruption, 10f, "unit-test");

            Assert.AreEqual(1, count);
            Assert.AreEqual(MeterType.Corruption, received.Type);
            Assert.AreEqual(0f, received.Before);
            Assert.AreEqual(10f, received.After);
            Assert.AreEqual(10f, received.Delta);
            Assert.AreEqual("unit-test", received.Reason);
        }

        [Test]
        public void Add_ZeroDelta_DoesNotRaiseEvent()
        {
            var count = 0;
            _bus.Subscribe<MeterChanged>(_ => count++);

            _meters.Add(MeterType.Suspicion, 0f, "noop");

            Assert.AreEqual(0, count);
        }

        [Test]
        public void Apply_UnknownRule_ReturnsFalseAndKeepsMeters()
        {
            var eventCount = 0;
            _bus.Subscribe<MeterChanged>(_ => eventCount++);

            var applied = _meters.Apply("missing.rule");

            Assert.IsFalse(applied);
            Assert.AreEqual(0f, _meters.Corruption);
            Assert.AreEqual(0f, _meters.Suspicion);
            Assert.AreEqual(0, eventCount);
        }

        [Test]
        public void Apply_KnownRule_ChangesBothMeters()
        {
            var applied = _meters.Apply("test.both");

            Assert.IsTrue(applied);
            Assert.AreEqual(4f, _meters.Corruption);
            Assert.AreEqual(2f, _meters.Suspicion);
        }

        [Test]
        public void SuspicionHundred_RaisesMaxedOnce()
        {
            var maxedCount = 0;
            _bus.Subscribe<MeterMaxed>(_ => maxedCount++);

            _meters.Add(MeterType.Suspicion, 100f, "full");
            Assert.IsTrue(_meters.IsBusted);
            Assert.AreEqual(1, maxedCount);

            _meters.Add(MeterType.Suspicion, 10f, "again");
            Assert.AreEqual(1, maxedCount);
            Assert.AreEqual(100f, _meters.Suspicion);
        }

        [Test]
        public void Reset_ClearsBusted()
        {
            _meters.Add(MeterType.Suspicion, 100f, "full");

            _meters.Reset();

            Assert.IsFalse(_meters.IsBusted);
            Assert.AreEqual(0f, _meters.Suspicion);
            Assert.AreEqual(0f, _meters.Corruption);
        }
    }
}

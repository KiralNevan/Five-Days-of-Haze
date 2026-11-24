using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests.Content
{
    public sealed class PhoneSystemTests
    {
        private EventBus _bus;
        private MeterSystem _meters;
        private GameClock _clock;
        private GameState _state;
        private PhoneSystem _system;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            var catalog = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            catalog.SetRules(new[]
            {
                new MeterRule("call.test.accept", 8f, 4f),
                new MeterRule("call.test.reject", 0f, 1f),
                new MeterRule("objective.missed.test", 0f, 6f)
            });
            _meters = new MeterSystem(_bus, catalog);
            var config = ScriptableObject.CreateInstance<GameConfig>();
            config.Configure(540, 1020, 1f);
            _clock = new GameClock(_bus, config);
            _clock.StartDay(1);
            _state = new GameState(_bus);
            _system = new PhoneSystem(_bus, _meters, _clock, _state);
        }

        [TearDown]
        public void TearDown()
        {
            _bus.Clear();
        }

        private static PhoneCallDefinition MakeCall(string id, int hour, int minute, string missedRule)
        {
            var call = ScriptableObject.CreateInstance<PhoneCallDefinition>();
            call.Configure(
                id,
                1,
                hour,
                minute,
                "Caller",
                "Role",
                "Opening",
                new[] { "Line" },
                new[]
                {
                    new CallChoice("accept", "Accept", "call.test.accept", "ok", "flag_accept"),
                    new CallChoice("reject", "Reject", "call.test.reject", "no", string.Empty)
                },
                missedRule);
            return call;
        }

        [Test]
        public void Tick_RingsAtConfiguredTime()
        {
            _system.LoadDay(new[] { MakeCall("c1", 10, 40, string.Empty) });
            _clock.SetMinuteOfDay(640);

            _system.Tick();

            Assert.AreEqual(PhoneState.Ringing, _system.State);
            Assert.IsNotNull(_system.Ringing);
        }

        [Test]
        public void Tick_DoesNotRingBeforeConfiguredTime()
        {
            _system.LoadDay(new[] { MakeCall("c1", 10, 40, string.Empty) });
            _clock.SetMinuteOfDay(600);

            _system.Tick();

            Assert.AreEqual(PhoneState.Idle, _system.State);
        }

        [Test]
        public void Tick_RingsOnlyOneCallAtATime()
        {
            _system.LoadDay(new[]
            {
                MakeCall("c1", 10, 40, string.Empty),
                MakeCall("c2", 10, 41, string.Empty)
            });
            _clock.SetMinuteOfDay(700);

            _system.Tick();

            Assert.AreEqual(PhoneState.Ringing, _system.State);
            Assert.AreEqual("c1", _system.Ringing.Id);
        }

        [Test]
        public void Choose_AppliesRuleAndPublishesCallResolved()
        {
            var resolved = 0;
            var flagRaised = false;

            _bus.Subscribe<CallResolved>(_ => resolved++);
            _bus.Subscribe<FlagChanged>(evt => flagRaised = evt.FlagId == "flag_accept" && evt.Value);

            _system.LoadDay(new[] { MakeCall("c1", 10, 40, string.Empty) });
            _clock.SetMinuteOfDay(640);
            _system.Tick();
            _system.Answer();

            var result = _system.Choose("accept");

            Assert.IsTrue(result.RuleApplied);
            Assert.AreEqual(8f, _meters.Corruption);
            Assert.AreEqual(4f, _meters.Suspicion);
            Assert.AreEqual(1, resolved);
            Assert.IsTrue(flagRaised);
            Assert.IsTrue(_state.HasFlag("flag_accept"));
            Assert.AreEqual(PhoneState.Idle, _system.State);
        }

        [Test]
        public void Choose_UnknownChoice_PublishesNothing()
        {
            var resolved = 0;
            _bus.Subscribe<CallResolved>(_ => resolved++);

            _system.LoadDay(new[] { MakeCall("c1", 10, 40, string.Empty) });
            _clock.SetMinuteOfDay(640);
            _system.Tick();
            _system.Answer();

            var result = _system.Choose("unknown");

            Assert.IsFalse(result.RuleApplied);
            Assert.AreEqual(0, resolved);
            Assert.AreEqual(0f, _meters.Corruption);
        }

        [Test]
        public void DismissMissed_AppliesMissedRule()
        {
            var before = _meters.Suspicion;

            _system.LoadDay(new[] { MakeCall("c1", 10, 40, "objective.missed.test") });
            _clock.SetMinuteOfDay(640);
            _system.Tick();

            var result = _system.DismissMissed();

            Assert.IsTrue(result.RuleApplied);
            Assert.AreEqual(before + 6f, _meters.Suspicion);
            Assert.AreEqual(PhoneState.Idle, _system.State);
        }
    }
}

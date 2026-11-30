using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class PhoneSystemTests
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
        private GameClock _clock;
        private GameState _state;
        private PhoneSystem _phone;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _meters = new MeterSystem(_bus, new FakeRuleSource(
                new MeterRule("call.accept", 0f, 2f),
                new MeterRule("call.reject", 4f, 0f),
                new MeterRule("call.missed", 0f, 6f)));
            var config = ScriptableObject.CreateInstance<GameConfig>();
            config.Configure(540, 1020, 1f);
            _clock = new GameClock(_bus, config);
            _clock.StartDay(1);
            _state = new GameState(_bus);
            _phone = new PhoneSystem(_bus, _meters, _clock, _state);
            _phone.LoadDay(new[] { MakeCall("call-01", 1, 10, 40, "accept", "reject") });
        }

        [Test]
        public void BeforeRingTime_PhoneDoesNotRing()
        {
            _clock.SetMinuteOfDay(540);

            _phone.Tick();

            Assert.AreEqual(PhoneState.Idle, _phone.State);
            Assert.IsNull(_phone.Ringing);
        }

        [Test]
        public void AtRingTime_PhoneRings()
        {
            _clock.SetMinuteOfDay(10 * 60 + 40);

            _phone.Tick();

            Assert.AreEqual(PhoneState.Ringing, _phone.State);
            Assert.IsNotNull(_phone.Ringing);
            Assert.AreEqual("call-01", _phone.Ringing.Id);
        }

        [Test]
        public void AnswerAndChoose_PublishesCallResolvedAndReturnsIdle()
        {
            CallResolved? captured = null;
            _bus.Subscribe<CallResolved>(e => captured = e);

            _clock.SetMinuteOfDay(10 * 60 + 40);
            _phone.Tick();
            _phone.Answer();
            _phone.Choose("accept");

            Assert.IsNotNull(captured);
            Assert.AreEqual("call-01", captured.Value.CallId);
            Assert.AreEqual("accept", captured.Value.ChoiceId);
            Assert.AreEqual(PhoneState.Idle, _phone.State);
            Assert.IsNull(_phone.Active);
        }

        [Test]
        public void Tick_SelectsFinalCallerFromStoryFlags()
        {
            _clock.StartDay(5);
            var budi = MakeFinalCall(
                "call.final.budi_d5",
                new[] { "PelarianDisiapkan" },
                null);
            var maya = MakeFinalCall(
                "call.final.maya_d5",
                null,
                new[] { "PelarianDisiapkan" },
                new[] { "MayaSekutu", "BuktiRekaman" });
            var hendra = MakeFinalCall(
                "call.final.hendra_d5",
                null,
                new[] { "PelarianDisiapkan", "MayaSekutu", "BuktiRekaman" });
            var calls = new[] { budi, maya, hendra };

            _phone.LoadDay(calls);
            _clock.SetMinuteOfDay(14 * 60);
            _phone.Tick();
            Assert.AreEqual("call.final.hendra_d5", _phone.Ringing.Id);

            _state.SetFlag("MayaSekutu");
            _phone.LoadDay(calls);
            _phone.Tick();
            Assert.AreEqual("call.final.maya_d5", _phone.Ringing.Id);

            _state.SetFlag("PelarianDisiapkan");
            _phone.LoadDay(calls);
            _phone.Tick();
            Assert.AreEqual("call.final.budi_d5", _phone.Ringing.Id);
        }

        [Test]
        public void RingingCall_PastTimeout_AutoDismissesAndAppliesMissedRuleAndPublishesEvent()
        {
            CallMissed? missed = null;
            _bus.Subscribe<CallMissed>(e => missed = e);

            _phone.LoadDay(new[] { MakeCall("call-timeout", 1, 10, 40, "accept", "reject", "call.missed", 20) });
            _clock.SetMinuteOfDay(10 * 60 + 40);
            _phone.Tick();
            Assert.AreEqual(PhoneState.Ringing, _phone.State);

            _clock.SetMinuteOfDay(10 * 60 + 59);
            _phone.Tick();
            Assert.AreEqual(PhoneState.Ringing, _phone.State);
            Assert.IsNull(missed);

            _clock.SetMinuteOfDay(11 * 60 + 1);
            _phone.Tick();

            Assert.AreEqual(PhoneState.Idle, _phone.State);
            Assert.IsNull(_phone.Ringing);
            Assert.IsNotNull(missed);
            Assert.AreEqual("call-timeout", missed.Value.CallId);
            Assert.AreEqual("call.missed", missed.Value.RuleId);
            Assert.AreEqual(6f, _meters.Suspicion);
        }

        [Test]
        public void RingingCall_WithoutExplicitTimeout_UsesDefaultTimeout()
        {
            var missed = 0;
            _bus.Subscribe<CallMissed>(_ => missed++);
            _phone.LoadDay(new[] { MakeCall("call-default", 1, 10, 40, "accept", "reject", "call.missed") });

            _clock.SetMinuteOfDay(10 * 60 + 40);
            _phone.Tick();
            Assert.AreEqual(PhoneState.Ringing, _phone.State);

            _clock.SetMinuteOfDay(10 * 60 + 44);
            _phone.Tick();
            Assert.AreEqual(PhoneState.Ringing, _phone.State);

            _clock.SetMinuteOfDay(10 * 60 + 45);
            _phone.Tick();

            Assert.AreEqual(PhoneState.Idle, _phone.State);
            Assert.AreEqual(1, missed);
            Assert.AreEqual(6f, _meters.Suspicion);
        }

        [Test]
        public void DismissAllPending_AppliesEveryMissedCall()
        {
            var missed = 0;
            _bus.Subscribe<CallMissed>(_ => missed++);
            _phone.LoadDay(new[]
            {
                MakeCall("call-a", 1, 10, 40, "accept", "reject", "call.missed"),
                MakeCall("call-b", 1, 14, 10, "accept", "reject", "call.missed")
            });

            _clock.SetMinuteOfDay(17 * 60);
            var dismissed = _phone.DismissAllPending();

            Assert.AreEqual(2, dismissed);
            Assert.AreEqual(2, missed);
            Assert.AreEqual(12f, _meters.Suspicion);
            Assert.AreEqual(PhoneState.Idle, _phone.State);
            Assert.AreEqual(0, _phone.DismissAllPending());
        }

        [Test]
        public void AnsweredCall_PastTimeout_DoesNotAutoDismiss()
        {
            var missedCount = 0;
            _bus.Subscribe<CallMissed>(_ => missedCount++);

            _phone.LoadDay(new[] { MakeCall("call-ans", 1, 10, 40, "accept", "reject", "call.missed", 20) });
            _clock.SetMinuteOfDay(10 * 60 + 40);
            _phone.Tick();
            _phone.Answer();
            Assert.AreEqual(PhoneState.InDialog, _phone.State);

            _clock.SetMinuteOfDay(12 * 60);
            _phone.Tick();

            Assert.AreEqual(PhoneState.InDialog, _phone.State);
            Assert.IsNotNull(_phone.Active);
            Assert.AreEqual(0, missedCount);
            Assert.AreEqual(0f, _meters.Suspicion);
        }

        private static PhoneCallDefinition MakeCall(
            string id, int day, int hour, int minute,
            string choiceA, string choiceB,
            string missedRule = "", int timeoutMinutes = 0)
        {
            var def = ScriptableObject.CreateInstance<PhoneCallDefinition>();
            def.Configure(
                id, day, hour, minute,
                "Pak Test", "Staf", "Halo",
                new string[0],
                new[]
                {
                    new CallChoice(choiceA, "Pilihan A", "call.accept", "Oke", ""),
                    new CallChoice(choiceB, "Pilihan B", "call.reject", "Tidak", "")
                },
                missedRule,
                0,
                timeoutMinutes);
            return def;
        }

        private static PhoneCallDefinition MakeFinalCall(
            string id,
            string[] requiredFlags,
            string[] excludedFlags,
            string[] requiredAnyFlags = null)
        {
            var definition = ScriptableObject.CreateInstance<PhoneCallDefinition>();
            definition.Configure(
                id,
                5,
                14,
                0,
                id,
                "Penelepon terakhir",
                "Ini panggilan penutup.",
                new string[0],
                new[] { new CallChoice("resolve", "Tanggapi", "call.accept", "", "") },
                "",
                0,
                0,
                "call.final_d5",
                requiredFlags,
                requiredAnyFlags,
                excludedFlags);
            return definition;
        }
    }
}

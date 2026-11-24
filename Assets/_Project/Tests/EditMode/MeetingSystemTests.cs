using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class MeetingSystemTests
    {
        private readonly List<Object> _assets = new List<Object>();

        private EventBus _bus;
        private MeterSystem _meters;
        private GameClock _clock;
        private MeetingSystem _meetings;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();

            var config = ScriptableObject.CreateInstance<GameConfig>();
            config.Configure(540, 1020, 1f);
            _assets.Add(config);

            var rules = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            rules.SetRules(new[]
            {
                new MeterRule("meeting.test.focus", 0f, -5f),
                new MeterRule("meeting.test.delay", 0f, 3f)
            });
            _assets.Add(rules);

            _meters = new MeterSystem(_bus, rules);
            _clock = new GameClock(_bus, config);
            _meetings = new MeetingSystem(_bus, _meters, _clock);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var asset in _assets)
            {
                Object.DestroyImmediate(asset);
            }

            _assets.Clear();
        }

        [Test]
        public void Tick_BeforeStart_DoesNotPauseClock()
        {
            _meetings.LoadDay(CreateMeeting());
            _clock.StartDay(1);
            _clock.SetMinuteOfDay(659);

            _meetings.Tick();

            Assert.IsFalse(_meetings.IsStarted);
            Assert.IsFalse(_clock.IsPaused);
        }

        [Test]
        public void Tick_AtStart_PublishesMeetingStartedAndKeepsClockRunning()
        {
            var started = 0;
            _bus.Subscribe<MeetingStarted>(_ => started++);
            _meetings.LoadDay(CreateMeeting());
            _clock.StartDay(1);
            _clock.SetMinuteOfDay(660);

            _meetings.Tick();

            Assert.IsTrue(_meetings.IsStarted);
            Assert.IsTrue(_meetings.IsActive);
            Assert.IsFalse(_clock.IsPaused);
            Assert.AreEqual(1, started);
        }

        [Test]
        public void Resolve_AppliesRuleAndPublishesMeetingResolved()
        {
            _meetings.LoadDay(CreateMeeting());
            _clock.StartDay(1);
            _clock.SetMinuteOfDay(660);
            _meetings.Tick();
            _meters.Set(MeterType.Suspicion, 10f);

            var resolved = 0;
            _bus.Subscribe<MeetingResolved>(_ => resolved++);
            var choice = _meetings.Resolve("focus");

            Assert.IsNotNull(choice);
            Assert.IsTrue(_meetings.IsResolved);
            Assert.AreEqual(5f, _meters.Suspicion);
            Assert.AreEqual(1, resolved);
        }

        [Test]
        public void Close_EndsMeetingWithoutChangingClockState()
        {
            _meetings.LoadDay(CreateMeeting());
            _clock.StartDay(1);
            _clock.SetMinuteOfDay(660);
            _meetings.Tick();
            _meetings.Resolve("focus");

            _meetings.Close();

            Assert.IsFalse(_meetings.IsActive);
            Assert.IsFalse(_clock.IsPaused);
        }

        private MeetingDefinition CreateMeeting()
        {
            var meeting = ScriptableObject.CreateInstance<MeetingDefinition>();
            meeting.Configure(
                "meeting.test",
                1,
                660,
                "Rapat Uji",
                "Ruang Uji",
                "Konteks uji",
                new[] { "Peserta A" },
                new[] { "Agenda A" },
                new[]
                {
                    new MeetingChoice(
                        "focus",
                        "Fokus",
                        "Detail fokus",
                        "meeting.test.focus",
                        "Notulen fokus",
                        "MeetingFocusTest")
                },
                "Rapat ditutup.",
                "meeting.test.missed");
            _assets.Add(meeting);
            return meeting;
        }
    }
}

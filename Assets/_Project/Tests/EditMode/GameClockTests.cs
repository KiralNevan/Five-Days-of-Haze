using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class GameClockTests
    {
        private readonly List<GameConfig> _configs = new List<GameConfig>();
        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var config in _configs)
            {
                Object.DestroyImmediate(config);
            }

            _configs.Clear();
        }

        private GameConfig CreateConfig(float rate = 1f)
        {
            var config = ScriptableObject.CreateInstance<GameConfig>();
            config.Configure(540, 1020, rate);
            _configs.Add(config);
            return config;
        }

        [Test]
        public void StartDay_SetsNineAmAndPublishesDayStarted()
        {
            var clock = new GameClock(_bus, CreateConfig());
            var startedDay = 0;
            _bus.Subscribe<DayStarted>(evt => startedDay = evt.Day);

            clock.StartDay(2);

            Assert.AreEqual(2, startedDay);
            Assert.AreEqual(540f, clock.MinuteOfDay);
            Assert.AreEqual(9, clock.Hour);
            Assert.IsTrue(clock.IsRunning);
        }

        [Test]
        public void Tick_AdvancesAtConfiguredRate()
        {
            var clock = new GameClock(_bus, CreateConfig(1f));
            clock.StartDay(1);

            clock.Tick(60f);

            Assert.AreEqual(600f, clock.MinuteOfDay);
            Assert.AreEqual(10, clock.Hour);
            Assert.AreEqual(0, clock.Minute);
        }

        [Test]
        public void HourChanged_FiresOncePerHour()
        {
            var clock = new GameClock(_bus, CreateConfig(1f));
            var hours = new List<int>();
            _bus.Subscribe<HourChanged>(evt => hours.Add(evt.Hour));

            clock.StartDay(1);
            for (var i = 0; i < 480; i++)
            {
                clock.Tick(1f);
            }

            Assert.AreEqual(8, hours.Count);
            CollectionAssert.AreEqual(new[] { 10, 11, 12, 13, 14, 15, 16, 17 }, hours);
        }

        [Test]
        public void StopsAtSeventeen_AndFiresShiftEndedOnce()
        {
            var clock = new GameClock(_bus, CreateConfig(1f));
            var shiftEnded = 0;
            var dayEnded = 0;
            _bus.Subscribe<ShiftEnded>(_ => shiftEnded++);
            _bus.Subscribe<DayEnded>(_ => dayEnded++);

            clock.StartDay(1);
            clock.Tick(2000f);

            Assert.AreEqual(1020f, clock.MinuteOfDay);
            Assert.IsTrue(clock.IsShiftEnded);
            Assert.IsFalse(clock.IsRunning);
            Assert.AreEqual(1, shiftEnded);
            Assert.AreEqual(1, dayEnded);

            clock.Tick(60f);

            Assert.AreEqual(1, shiftEnded);
            Assert.AreEqual(1, dayEnded);
            Assert.AreEqual(1020f, clock.MinuteOfDay);
        }

        [Test]
        public void Paused_DoesNotAdvance()
        {
            var clock = new GameClock(_bus, CreateConfig(1f));
            clock.StartDay(1);
            clock.Tick(60f);

            clock.Pause();
            clock.Tick(600f);

            Assert.AreEqual(600f, clock.MinuteOfDay);
            Assert.IsFalse(clock.IsRunning);

            clock.Resume();
            clock.Tick(60f);

            Assert.AreEqual(660f, clock.MinuteOfDay);
        }

        [Test]
        public void SetMinuteOfDay_ClampsToShiftBounds()
        {
            var clock = new GameClock(_bus, CreateConfig(1f));
            clock.StartDay(1);

            clock.SetMinuteOfDay(2000);
            Assert.AreEqual(1020f, clock.MinuteOfDay);

            clock.SetMinuteOfDay(0);
            Assert.AreEqual(540f, clock.MinuteOfDay);
        }
    }
}

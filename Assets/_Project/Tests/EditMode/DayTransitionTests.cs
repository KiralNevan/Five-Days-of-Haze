using System;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class DayTransitionTests
    {
        private MeterRuleCatalog _rules;
        private GameConfig _config;
        private DayConfig _dayOne;
        private DayConfig _dayTwo;
        private DayConfig _dayFive;
        private GameSession _session;

        [SetUp]
        public void SetUp()
        {
            _rules = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            _config = ScriptableObject.CreateInstance<GameConfig>();
            _config.Configure(540, 1020, 1f);
            _dayOne = CreateDay(1);
            _dayTwo = CreateDay(2);
            _dayFive = CreateDay(5);
            _session = new GameSession(_rules, _config);
        }

        [TearDown]
        public void TearDown()
        {
            _session.EndSession();
            UnityEngine.Object.DestroyImmediate(_rules);
            UnityEngine.Object.DestroyImmediate(_config);
            UnityEngine.Object.DestroyImmediate(_dayOne);
            UnityEngine.Object.DestroyImmediate(_dayTwo);
            UnityEngine.Object.DestroyImmediate(_dayFive);
        }

        private static DayConfig CreateDay(int day)
        {
            var config = ScriptableObject.CreateInstance<DayConfig>();
            config.Configure(day, "Hari " + day, 12, "Sedang", Array.Empty<ObjectiveDefinition>(), 930);
            return config;
        }

        [Test]
        public void AdvanceToNextDay_StartsNextDayWithConfig()
        {
            _session.StartNewGame(1, _dayOne);

            Assert.IsTrue(_session.AdvanceToNextDay(_dayTwo));
            Assert.AreEqual(2, _session.Clock.Day);
            Assert.AreEqual(2, _session.Objectives.Config.Day);
        }

        [Test]
        public void AdvanceToNextDay_KeepsMetersAcrossDays()
        {
            _session.StartNewGame(1, _dayOne);
            _session.Meters.Add(MeterType.Corruption, 30f, "test");
            _session.Meters.Add(MeterType.Suspicion, 20f, "test");

            _session.AdvanceToNextDay(_dayTwo);

            Assert.AreEqual(30f, _session.Meters.Corruption);
            Assert.AreEqual(20f, _session.Meters.Suspicion);
        }

        [Test]
        public void AdvanceToNextDay_ResetsDailyBudget()
        {
            _session.StartNewGame(1, _dayOne);
            _session.Budget.SetAllocations(1_000_000L, 2_000_000L, 3_000_000L, 4_000_000L);
            _session.Budget.Commit();

            _session.AdvanceToNextDay(_dayTwo);

            Assert.IsFalse(_session.Budget.IsCommitted);
            Assert.AreEqual(_session.Budget.Settings.damkar, _session.Budget.Allocated(BudgetCategory.Damkar));
        }

        [Test]
        public void AdvanceToNextDay_AtDayFive_ReturnsFalse()
        {
            _session.StartNewGame(5, _dayFive);

            Assert.IsFalse(_session.AdvanceToNextDay(_dayTwo));
            Assert.AreEqual(5, _session.Clock.Day);
        }

        [Test]
        public void CaptureAndApplySave_RestoresCampaignState()
        {
            _session.StartNewGame(2, _dayTwo);
            _session.Meters.Add(MeterType.Corruption, 12f, "test");
            _session.Meters.Add(MeterType.Suspicion, 34f, "test");
            _session.State.SetFlag("KoperDiterima");
            _session.State.MarkDocumentProcessed("doc.memo");
            _session.Investigation.RestoreSchedule(3);

            var data = _session.CaptureSave();
            var restored = new GameSession(_rules, _config);
            restored.ApplySave(data);

            Assert.AreEqual(12f, restored.Meters.Corruption);
            Assert.AreEqual(34f, restored.Meters.Suspicion);
            Assert.IsTrue(restored.State.HasFlag("KoperDiterima"));
            Assert.IsTrue(restored.State.IsDocumentProcessed("doc.memo"));
            Assert.AreEqual(3, restored.Investigation.ScheduledDay);
            restored.EndSession();
        }

        [Test]
        public void CaptureAndApplySave_RestoresBustedState()
        {
            _session.StartNewGame(2, _dayTwo);
            _session.Meters.Add(MeterType.Suspicion, 100f, "test");
            Assert.IsTrue(_session.Meters.IsBusted);

            var data = _session.CaptureSave();
            var restored = new GameSession(_rules, _config);
            restored.ApplySave(data);

            Assert.IsTrue(restored.Meters.IsBusted);
            Assert.AreEqual(100f, restored.Meters.Suspicion);
            restored.EndSession();
        }
    }
}

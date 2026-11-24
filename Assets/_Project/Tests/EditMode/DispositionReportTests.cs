using System.Collections.Generic;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class DispositionReportTests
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

        private readonly List<DayConfig> _createdConfigs = new List<DayConfig>();
        private EventBus _bus;
        private MeterSystem _meters;
        private ObjectiveSystem _objectives;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _meters = new MeterSystem(_bus, new FakeRuleSource(
                new MeterRule("objective.missed.damkar", 0f, 3f)));
            _objectives = new ObjectiveSystem(_bus, _meters);
        }

        [TearDown]
        public void TearDown()
        {
            for (var i = 0; i < _createdConfigs.Count; i++)
            {
                if (_createdConfigs[i] != null)
                {
                    Object.DestroyImmediate(_createdConfigs[i]);
                }
            }

            _createdConfigs.Clear();
        }

        [Test]
        public void FilterActiveVisible_ExcludesHiddenCompletedAndFailed()
        {
            var day = CreateDay(1, 12, "Sedang",
                Definition("O1", "Buka alokasi", ObjectiveKind.TabOpened, "alokasi", 0L, 1, false, false, "", 540, 1),
                Definition("O2", "Alokasi damkar", ObjectiveKind.BudgetMin, "damkar", 120_000_000L, 1, false, false, "objective.missed.damkar", 600, 2),
                Definition("O3", "Selesaikan tiga berkas", ObjectiveKind.DocumentCount, "", 0L, 3, false, false, "", 660, 3),
                Definition("O4", "Objektif tersembunyi", ObjectiveKind.HotspotBeforeDocument, "doc.x", 0L, 1, true, true, "", 720, 4));

            _objectives.LoadDay(day);
            _bus.Publish(new TabOpened("alokasi"));
            _bus.Publish(new BudgetAllocated(BudgetCategory.Damkar, 50_000_000L));

            var active = DispositionReport.FilterActiveVisible(_objectives.All);

            Assert.AreEqual(1, active.Count);
            Assert.AreEqual("O3", active[0].Id);
        }

        [Test]
        public void FilterActiveVisible_SortsByOrderThenScheduledMinute()
        {
            var day = CreateDay(1, 12, "Sedang",
                Definition("UNORDERED_LATE", "Tanpa urutan siang", ObjectiveKind.CallResolved, "c1", 0L, 1, false, false, "", 780, 0),
                Definition("ORDER_2", "Urutan kedua", ObjectiveKind.DocumentCount, "", 0L, 2, false, false, "", 600, 2),
                Definition("ORDER_1", "Urutan pertama", ObjectiveKind.TabOpened, "hotspot", 0L, 1, false, false, "", 540, 1),
                Definition("UNORDERED_EARLY", "Tanpa urutan pagi", ObjectiveKind.CallResolved, "c2", 0L, 1, false, false, "", 570, 0));

            _objectives.LoadDay(day);

            var active = DispositionReport.FilterActiveVisible(_objectives.All);

            Assert.AreEqual(4, active.Count);
            Assert.AreEqual("ORDER_1", active[0].Id);
            Assert.AreEqual("ORDER_2", active[1].Id);
            Assert.AreEqual("UNORDERED_EARLY", active[2].Id);
            Assert.AreEqual("UNORDERED_LATE", active[3].Id);
        }

        [Test]
        public void FilterActiveVisible_NullOrEmpty_ReturnsEmpty()
        {
            Assert.AreEqual(0, DispositionReport.FilterActiveVisible(null).Count);
            Assert.AreEqual(0, DispositionReport.FilterActiveVisible(new ObjectiveStatus[0]).Count);
        }

        [Test]
        public void FormatTime_FormatsScheduledMinuteAndHandlesZero()
        {
            Assert.AreEqual(string.Empty, DispositionReport.FormatTime(0));
            Assert.AreEqual(string.Empty, DispositionReport.FormatTime(-15));
            Assert.AreEqual("09:00", DispositionReport.FormatTime(540));
            Assert.AreEqual("13:30", DispositionReport.FormatTime(810));
            Assert.AreEqual("15:30", DispositionReport.FormatTime(930));
            Assert.AreEqual("23:00", DispositionReport.FormatTime(1500));
        }

        [Test]
        public void FormatProgress_DocumentCount_ReflectsLiveStamps()
        {
            var day = CreateDay(3, 26, "Buruk",
                Definition("O3-02", "Selesaikan tiga berkas hari ini", ObjectiveKind.DocumentCount, "", 0L, 3, false, false, "", 600, 2));

            _objectives.LoadDay(day);
            Assert.AreEqual("0/3", DispositionReport.FormatProgress(_objectives.All[0]));

            _bus.Publish(new DocumentStamped("doc.1", true));
            _bus.Publish(new DocumentStamped("doc.2", false));
            Assert.AreEqual("2/3", DispositionReport.FormatProgress(_objectives.All[0]));

            _bus.Publish(new DocumentStamped("doc.3", true));
            Assert.AreEqual("3/3", DispositionReport.FormatProgress(_objectives.All[0]));
        }

        [Test]
        public void FormatProgress_BudgetMin_FormatsLiveMillionsAndCompletedTarget()
        {
            var day = CreateDay(5, 41, "Kritis",
                Definition("O5-03", "Pastikan alokasi damkar memadai", ObjectiveKind.BudgetMin, "damkar", 120_000_000L, 1, false, false, "", 660, 3));

            _objectives.LoadDay(day);

            Assert.AreEqual("Rp 60jt / 120jt", DispositionReport.FormatProgress(_objectives.All[0], 60_000_000L));

            _bus.Publish(new BudgetAllocated(BudgetCategory.Damkar, 125_000_000L));
            Assert.AreEqual("Rp 120jt / 120jt", DispositionReport.FormatProgress(_objectives.All[0], 0L));
        }

        [Test]
        public void FormatEntryLine_IncludesTimeTitleProgressAndOptionalSuffix()
        {
            var timedOptional = new DispositionEntry(
                "O1-05",
                "Verifikasi dokumen RS",
                780,
                "13:00",
                ObjectiveState.Active,
                "0/1",
                true,
                5);

            Assert.AreEqual(
                "[ ] 13:00  Verifikasi dokumen RS (0/1) \u2022 sekunder",
                DispositionReport.FormatEntryLine(timedOptional));

            var untimed = new DispositionEntry(
                "O1-01",
                "Selesaikan tiga berkas",
                0,
                string.Empty,
                ObjectiveState.Active,
                "1/3",
                false,
                1);

            Assert.AreEqual(
                "[ ] Selesaikan tiga berkas (1/3)",
                DispositionReport.FormatEntryLine(untimed));
        }

        [Test]
        public void FormatBody_ReflectsObjectiveSystemVersionUpdates()
        {
            var day = CreateDay(1, 12, "Sedang",
                Definition("O1-01", "Pantau titik panas", ObjectiveKind.TabOpened, "hotspot", 0L, 1, false, false, "", 540, 1),
                Definition("O1-02", "Selesaikan tiga berkas", ObjectiveKind.DocumentCount, "", 0L, 3, false, false, "", 600, 2),
                Definition("O1-HID", "Rahasia", ObjectiveKind.CallResolved, "call.secret", 0L, 1, true, true, "", 700, 3));

            _objectives.LoadDay(day);
            var versionBefore = _objectives.Version;

            var initialBody = DispositionReport.FormatBody(
                _objectives.All,
                1,
                _objectives.HotspotCount,
                _objectives.AirQuality);

            StringAssert.Contains("Kegiatan selesai: 0/2", initialBody);
            StringAssert.Contains("[ ] 09:00  Pantau titik panas (0/1)", initialBody);
            StringAssert.Contains("[ ] 10:00  Selesaikan tiga berkas (0/3)", initialBody);
            StringAssert.DoesNotContain("Rahasia", initialBody);
            StringAssert.Contains("[i] 12 titik panas \u2022 PM2.5 Sedang", initialBody);

            _bus.Publish(new TabOpened("hotspot"));

            Assert.Greater(_objectives.Version, versionBefore);

            var updatedBody = DispositionReport.FormatBody(
                _objectives.All,
                1,
                _objectives.HotspotCount,
                _objectives.AirQuality);

            StringAssert.Contains("Kegiatan selesai: 1/2", updatedBody);
            StringAssert.DoesNotContain("Pantau titik panas", updatedBody);
            StringAssert.Contains("[ ] 10:00  Selesaikan tiga berkas (0/3)", updatedBody);
        }

        [Test]
        public void FormatBodyAndSummary_AllCompleted_ExcludesHiddenFromCounts()
        {
            var day = CreateDay(2, 18, "Sedang",
                Definition("O2-01", "Kirim laporan harian", ObjectiveKind.ReportSubmitted, "", 0L, 1, false, false, "", 930, 1),
                Definition("O2-HID", "Tersembunyi", ObjectiveKind.TabOpened, "x", 0L, 1, true, true, "", 0, 2));

            _objectives.LoadDay(day);
            _bus.Publish(new DailyReportSubmitted(2, 0));

            var body = DispositionReport.FormatBody(_objectives.All, 2, _objectives.HotspotCount, _objectives.AirQuality);
            var summary = DispositionReport.FormatSummary(_objectives.All, 2);

            StringAssert.Contains("Kegiatan selesai: 1/1", body);
            StringAssert.Contains("Semua disposisi hari ini sudah selesai atau ditutup.", body);
            StringAssert.Contains("Hari 2", summary);
            StringAssert.Contains("0 disposisi aktif", summary);
            StringAssert.Contains("1/1 selesai", summary);
        }

        private DayConfig CreateDay(int dayNumber, int hotspotCount, string airQuality, params ObjectiveDefinition[] definitions)
        {
            var config = ScriptableObject.CreateInstance<DayConfig>();
            config.Configure(dayNumber, "Hari " + dayNumber, hotspotCount, airQuality, definitions);
            _createdConfigs.Add(config);
            return config;
        }

        private static ObjectiveDefinition Definition(
            string id,
            string title,
            ObjectiveKind kind,
            string target,
            long amount,
            int count,
            bool optional,
            bool hidden,
            string missedRule,
            int scheduledMinute,
            int order)
        {
            var definition = new ObjectiveDefinition();
            definition.Configure(id, title, kind, target, amount, count, optional, hidden, missedRule, scheduledMinute, order);
            return definition;
        }
    }
}

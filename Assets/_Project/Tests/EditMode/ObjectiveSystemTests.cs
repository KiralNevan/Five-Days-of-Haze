using System.Collections.Generic;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class ObjectiveSystemTests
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
        private ObjectiveSystem _objectives;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _meters = new MeterSystem(_bus, new FakeRuleSource(
                new MeterRule("objective.missed.alokasi_open", 0f, 1f),
                new MeterRule("objective.missed.damkar", 0f, 3f),
                new MeterRule("objective.missed.documents", 0f, 5f),
                new MeterRule("objective.missed.rs_oxygen", 0f, 5f),
                new MeterRule("objective.missed.dedi_d1", 0f, 6f)));
            _objectives = new ObjectiveSystem(_bus, _meters);
        }

        [Test]
        public void LoadDay_BuildsStatuses()
        {
            _objectives.LoadDay(BuildDay());

            Assert.AreEqual(6, _objectives.All.Count);
            Assert.AreEqual(0, _objectives.CompletedCount);
            Assert.AreEqual(0, _objectives.FailedCount);
            Assert.AreEqual(12, _objectives.HotspotCount);
            Assert.AreEqual("Sedang", _objectives.AirQuality);
        }

        [Test]
        public void TabOpened_CompletesMatchingObjective()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new TabOpened("alokasi"));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1-01").State);
        }

        [Test]
        public void BudgetBelowTarget_FailsAndRaisesSuspicion()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new BudgetAllocated(BudgetCategory.Damkar, 60_000_000L));

            Assert.AreEqual(ObjectiveState.Failed, Find("O1-02").State);
            Assert.AreEqual(3f, _meters.Suspicion);
        }

        [Test]
        public void BudgetAtTarget_Completes()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new BudgetAllocated(BudgetCategory.Damkar, 62_000_000L));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1-02").State);
        }

        [Test]
        public void ThreeDocuments_CompleteCountObjective()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new DocumentStamped("doc.cv_receipt.01", false));
            _bus.Publish(new DocumentStamped("doc.damkar_memo.01", true));
            Assert.AreEqual(ObjectiveState.Active, Find("O1-03").State);

            _bus.Publish(new DocumentStamped("doc.n95_mask.01", true));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1-03").State);
        }

        [Test]
        public void CleanDocuments_DoNotFailDocumentCount()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new DocumentStamped("doc.damkar_memo.01", true));
            _bus.Publish(new DocumentStamped("doc.rs_oxygen.01", true));
            _bus.Publish(new DocumentStamped("doc.n95_mask.01", true));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1-03").State);
            Assert.AreEqual(ObjectiveState.Completed, Find("O1-05").State);
        }

        [Test]
        public void OxygenRejected_FailsAndRaisesSuspicion()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new DocumentStamped("doc.rs_oxygen.01", false));

            Assert.AreEqual(ObjectiveState.Failed, Find("O1-05").State);
            Assert.AreEqual(5f, _meters.Suspicion);
        }

        [Test]
        public void HotspotBeforeCvApproval_CompletesHiddenObjective()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new TabOpened("hotspot"));
            _bus.Publish(new DocumentStamped("doc.cv_receipt.01", true));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1-06").State);
        }

        [Test]
        public void CvApprovedBeforeHotspot_FailsHiddenObjectiveWithoutPenalty()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new DocumentStamped("doc.cv_receipt.01", true));

            Assert.AreEqual(ObjectiveState.Failed, Find("O1-06").State);
            Assert.AreEqual(0f, _meters.Suspicion);
        }

        [Test]
        public void CallResolved_CompletesCallObjective()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new CallResolved("call.dedi_d1", "procedure"));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1-04").State);
        }

        [Test]
        public void DayEnded_ExpiresActiveObjectivesAndAppliesPenalties()
        {
            _objectives.LoadDay(BuildDay());

            _bus.Publish(new DayEnded(1));

            Assert.AreEqual(0, _objectives.CompletedCount);
            Assert.AreEqual(5, _objectives.FailedCount);
            Assert.AreEqual(20f, _meters.Suspicion);
        }

        [Test]
        public void BriefingReviewed_RequiresArchiveAndBudgetCommit()
        {
            _objectives.LoadDay(BuildSingle(Definition(
                "O1", ObjectiveKind.BriefingReviewed, "", 0L, 1, false, false, "")));

            _bus.Publish(new TabOpened("arsip"));
            Assert.AreEqual(ObjectiveState.Active, Find("O1").State);

            _bus.Publish(new BudgetCommitted(10L, 0f));
            Assert.AreEqual(ObjectiveState.Completed, Find("O1").State);
        }

        [Test]
        public void DocumentOpened_CompletesMatchingObjective()
        {
            _objectives.LoadDay(BuildSingle(Definition(
                "O1", ObjectiveKind.DocumentOpened, "doc.test", 0L, 1, false, false, "")));

            _bus.Publish(new DocumentOpened("doc.other"));
            Assert.AreEqual(ObjectiveState.Active, Find("O1").State);

            _bus.Publish(new DocumentOpened("doc.test"));
            Assert.AreEqual(ObjectiveState.Completed, Find("O1").State);
        }

        [Test]
        public void DocumentStamped_CompletesForEitherDecision()
        {
            _objectives.LoadDay(BuildSingle(Definition(
                "O1", ObjectiveKind.DocumentStamped, "doc.test", 0L, 1, false, false, "")));

            _bus.Publish(new DocumentStamped("doc.test", false));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1").State);
        }

        [Test]
        public void CallResolved_MatchesSharedObjectiveId()
        {
            _objectives.LoadDay(BuildSingle(Definition(
                "O1", ObjectiveKind.CallResolved, "call.final_d5", 0L, 1, false, false, "")));

            _bus.Publish(new CallResolved("call.final.maya_d5", "call.final_d5", "confess"));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1").State);
        }

        [Test]
        public void MeetingResolved_CompletesMatchingObjective()
        {
            _objectives.LoadDay(BuildSingle(Definition(
                "O1", ObjectiveKind.MeetingResolved, "meeting.test", 0L, 1, false, false, "")));

            _bus.Publish(new MeetingResolved("meeting.test", "focus", "meeting.test.focus", true));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1").State);
        }

        [Test]
        public void DailyReportSubmitted_CompletesReportObjective()
        {
            _objectives.LoadDay(BuildSingle(Definition(
                "O1", ObjectiveKind.ReportSubmitted, "", 0L, 1, false, false, "")));

            _bus.Publish(new DailyReportSubmitted(1, 0));

            Assert.AreEqual(ObjectiveState.Completed, Find("O1").State);
        }

        private ObjectiveStatus Find(string id)
        {
            for (var i = 0; i < _objectives.All.Count; i++)
            {
                if (_objectives.All[i].Id == id)
                {
                    return _objectives.All[i];
                }
            }

            Assert.Fail("Missing objective " + id);
            return null;
        }

        private static ObjectiveDefinition Definition(
            string id,
            ObjectiveKind kind,
            string target,
            long amount,
            int count,
            bool optional,
            bool hidden,
            string missedRule)
        {
            var definition = new ObjectiveDefinition();
            definition.Configure(id, id, kind, target, amount, count, optional, hidden, missedRule);
            return definition;
        }

        private static DayConfig BuildDay()
        {
            var day = ScriptableObject.CreateInstance<DayConfig>();
            day.Configure(1, "Test", 12, "Sedang", new[]
            {
                Definition("O1-01", ObjectiveKind.TabOpened, "alokasi", 0L, 1, false, false, "objective.missed.alokasi_open"),
                Definition("O1-02", ObjectiveKind.BudgetMin, "damkar", 62_000_000L, 1, false, false, "objective.missed.damkar"),
                Definition("O1-03", ObjectiveKind.DocumentCount, "", 0L, 3, false, false, "objective.missed.documents"),
                Definition("O1-04", ObjectiveKind.CallResolved, "call.dedi_d1", 0L, 1, false, false, "objective.missed.dedi_d1"),
                Definition("O1-05", ObjectiveKind.DocumentApproved, "doc.rs_oxygen.01", 0L, 1, true, false, "objective.missed.rs_oxygen"),
                Definition("O1-06", ObjectiveKind.HotspotBeforeDocument, "doc.cv_receipt.01", 0L, 1, true, true, "")
            });
            return day;
        }

        private static DayConfig BuildSingle(ObjectiveDefinition definition)
        {
            var day = ScriptableObject.CreateInstance<DayConfig>();
            day.Configure(1, "Test", 12, "Sedang", new[] { definition });
            return day;
        }
    }
}

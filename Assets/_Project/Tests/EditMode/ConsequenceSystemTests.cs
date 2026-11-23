using System.Collections.Generic;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class ConsequenceSystemTests
    {
        private EventBus _bus;
        private GameState _state;
        private MeterRuleCatalog _rules;
        private MeterSystem _meters;
        private BudgetManager _budget;
        private FireCondition _fire;
        private ConsequenceSystem _consequences;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _state = new GameState(_bus);
            _rules = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            _rules.SetRules(new[]
            {
                new MeterRule(ConsequenceSystem.RuleReportHonest, 0f, -2f),
                new MeterRule(ConsequenceSystem.RuleReportMinorDeviation, 0f, 4f),
                new MeterRule(ConsequenceSystem.RuleReportMajorDeviation, 0f, 9f),
                new MeterRule(ConsequenceSystem.RuleBriefcaseExposed, 0f, 5f),
                new MeterRule(ConsequenceSystem.RuleSealFallout, 0f, 6f),
                new MeterRule("doc.approve", 5f, 3f),
                new MeterRule("doc.reject", 0f, 1f)
            });
            _meters = new MeterSystem(_bus, _rules);
            _budget = new BudgetManager(_bus, BudgetSettings.Default);
            _fire = new FireCondition(_bus, _budget, _state);
            _consequences = new ConsequenceSystem(_bus, _meters, _state);
        }

        [TearDown]
        public void TearDown()
        {
            _bus.Clear();
            Object.DestroyImmediate(_rules);
        }

        [Test]
        public void HonestReport_ReducesSuspicion()
        {
            _meters.Set(MeterType.Suspicion, 10f);

            _bus.Publish(new DailyReportSubmitted(1, 0));

            Assert.AreEqual(8f, _meters.Suspicion);
            Assert.IsFalse(_state.HasFlag(ConsequenceSystem.ReportFalsifiedFlagId));
        }

        [Test]
        public void MinorReportDeviation_RaisesSuspicionWithoutFalsifiedFlag()
        {
            _bus.Publish(new DailyReportSubmitted(2, 2));

            Assert.AreEqual(4f, _meters.Suspicion);
            Assert.IsFalse(_state.HasFlag(ConsequenceSystem.ReportFalsifiedFlagId));
        }

        [Test]
        public void MajorReportDeviation_RaisesSuspicionAndSetsFalsifiedFlag()
        {
            _bus.Publish(new DailyReportSubmitted(3, 5));

            Assert.AreEqual(9f, _meters.Suspicion);
            Assert.IsTrue(_state.HasFlag(ConsequenceSystem.ReportFalsifiedFlagId));
        }

        [Test]
        public void AcceptedBriefcase_ExposedAtDayEnd_RaisesSuspicion()
        {
            _state.SetFlag(ConsequenceSystem.BriefcaseAcceptedFlagId);

            _bus.Publish(new DayEnded(2));

            Assert.AreEqual(5f, _meters.Suspicion);
        }

        [Test]
        public void HiddenBriefcase_DoesNotRaiseSuspicionAtDayEnd()
        {
            _state.SetFlag(ConsequenceSystem.BriefcaseAcceptedFlagId);
            Assert.IsTrue(_consequences.HideBriefcase());

            _bus.Publish(new DayEnded(2));

            Assert.AreEqual(0f, _meters.Suspicion);
            Assert.IsTrue(_state.HasFlag(ConsequenceSystem.BriefcaseHiddenFlagId));
        }

        [Test]
        public void RevokedSeal_AppliesOneTimeFalloutFromDay3Onward()
        {
            _state.SetFlag(ConsequenceSystem.SealRevokedFlagId);

            _bus.Publish(new DayEnded(2));
            Assert.AreEqual(0f, _meters.Suspicion);

            _bus.Publish(new DayEnded(3));
            Assert.AreEqual(6f, _meters.Suspicion);
            Assert.IsTrue(_state.HasFlag(ConsequenceSystem.SealFalloutAppliedFlagId));

            _bus.Publish(new DayEnded(4));
            Assert.AreEqual(6f, _meters.Suspicion);
        }

        [Test]
        public void HospitalIgnoredFlag_SetsResidentsIgnoredAndTriggersNegeriDalamKabutAtZeroCorruption()
        {
            _budget.Commit();
            Assert.IsTrue(_fire.ApiTertangani);

            _bus.Publish(new FlagChanged(ConsequenceSystem.HospitalIgnoredFlagId, true));

            Assert.IsTrue(_state.HasFlag(FireCondition.ResidentsIgnoredFlagId));
            Assert.IsTrue(_fire.ResidentsIgnored);
            Assert.IsFalse(_fire.ApiTertangani);
            Assert.AreEqual(EndingKind.NegeriDalamKabut, EndingResolver.Resolve(_meters.Corruption, _fire.ApiTertangani));
        }

        [Test]
        public void ExternalFlagChangedAndDocumentStamped_AreSyncedToGameState()
        {
            var doc = ScriptableObject.CreateInstance<DocumentDefinition>();
            doc.Configure("doc.sync", "Sync Doc", DocumentType.SealRevocation, "body", 0, "doc.approve", "doc.reject", "ok", "no", 0, "SealRevoked_D2", null);

            var docs = new DocumentSystem(_bus, _meters);
            docs.LoadDay(new[] { doc });
            Assert.IsTrue(docs.OpenNext());
            docs.Stamp(true);

            Assert.IsTrue(_state.HasFlag("SealRevoked_D2"));
            Assert.IsTrue(_state.IsDocumentProcessed("doc.sync"));

            Object.DestroyImmediate(doc);
        }
    }
}

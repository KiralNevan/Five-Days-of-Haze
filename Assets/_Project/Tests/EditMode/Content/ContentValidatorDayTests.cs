using System;
using System.Collections.Generic;
using System.Linq;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Documents.Editor;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Investigation;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace FiveDaysOfHaze.Tests.Content
{
    public sealed class ContentValidatorDayTests
    {
        private MeterRuleCatalog _catalog;

        [SetUp]
        public void SetUp()
        {
            _catalog = ScriptableObject.CreateInstance<MeterRuleCatalog>();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_catalog);
        }

        private static DayConfig Day(int day, params ObjectiveDefinition[] objectives)
        {
            var config = ScriptableObject.CreateInstance<DayConfig>();
            config.Configure(day, "Hari " + day, 12, "Sedang", objectives, 930);
            return config;
        }

        private static ObjectiveDefinition Objective(string id, ObjectiveKind kind, string targetId)
        {
            var objective = new ObjectiveDefinition();
            objective.Configure(id, id, kind, targetId, 0L, 1, false, false, string.Empty, 0, 1);
            return objective;
        }

        private IReadOnlyList<ContentIssue> Validate(params DayConfig[] days)
        {
            return ContentValidator.Validate(
                Array.Empty<DocumentDefinition>(),
                Array.Empty<PhoneCallDefinition>(),
                _catalog,
                days);
        }

        private static bool HasError(IReadOnlyList<ContentIssue> issues, string fragment)
        {
            return issues.Any(issue => issue.Severity == ContentIssueSeverity.Error && issue.Message.Contains(fragment));
        }

        private static bool HasWarning(IReadOnlyList<ContentIssue> issues, string fragment)
        {
            return issues.Any(issue => issue.Severity == ContentIssueSeverity.Warning && issue.Message.Contains(fragment));
        }

        [Test]
        public void DayOutsideRange_ProducesError()
        {
            var day = Day(6);
            Assert.IsTrue(HasError(Validate(day), "outside 1-5"));
            UnityEngine.Object.DestroyImmediate(day);
        }

        [Test]
        public void DuplicateDay_ProducesError()
        {
            var first = Day(2);
            var second = Day(2);
            Assert.IsTrue(HasError(Validate(first, second), "Duplicate day"));
            UnityEngine.Object.DestroyImmediate(first);
            UnityEngine.Object.DestroyImmediate(second);
        }

        [Test]
        public void DocumentObjectiveWithoutTarget_ProducesError()
        {
            var day = Day(2, Objective("O2-01", ObjectiveKind.DocumentOpened, string.Empty));
            Assert.IsTrue(HasError(Validate(day), "needs a targetId"));
            UnityEngine.Object.DestroyImmediate(day);
        }

        [Test]
        public void MissingMeeting_ProducesWarning()
        {
            var day = Day(3);
            Assert.IsTrue(HasWarning(Validate(day), "has no meeting"));
            UnityEngine.Object.DestroyImmediate(day);
        }

        [Test]
        public void ReportMinuteOutsideShift_ProducesError()
        {
            var day = ScriptableObject.CreateInstance<DayConfig>();
            day.Configure(2, "Hari 2", 12, "Sedang", Array.Empty<ObjectiveDefinition>(), 1200);
            Assert.IsTrue(HasError(Validate(day), "reportOpenMinute"));
            UnityEngine.Object.DestroyImmediate(day);
        }

        [Test]
        public void SparseDay_ProducesContentWarnings()
        {
            var day = Day(4);
            var issues = Validate(day);
            Assert.IsTrue(HasWarning(issues, "fewer than 3 documents"));
            Assert.IsTrue(HasWarning(issues, "fewer than 2 calls"));
            UnityEngine.Object.DestroyImmediate(day);
        }

        [Test]
        public void ProjectAssets_DaysOneThroughFive_HaveZeroValidationErrorsAndCompleteContent()
        {
            var rules = ContentValidator.LoadDefaultRules();
            Assert.IsNotNull(rules, "Default MeterRuleCatalog (MeterConfig.asset) must exist.");

            var issues = ContentValidator.Validate(rules);
            var errors = issues.Where(i => i.Severity == ContentIssueSeverity.Error).ToList();
            var warnings = issues.Where(i => i.Severity == ContentIssueSeverity.Warning).ToList();
            Assert.AreEqual(0, errors.Count, string.Join("\n", errors.Select(e => e.Message)));
            Assert.AreEqual(0, warnings.Count, string.Join("\n", warnings.Select(w => w.Message)));

            var dayGuids = AssetDatabase.FindAssets("t:DayConfig", new[] { "Assets/_Project/Data/Days" });
            var days = dayGuids
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<DayConfig>)
                .Where(d => d != null)
                .OrderBy(d => d.Day)
                .ToList();

            Assert.AreEqual(5, days.Count);
            CollectionAssert.AreEqual(new[] { 1, 2, 3, 4, 5 }, days.Select(d => d.Day).ToArray());

            var week2Docs = 0;
            var week2Calls = 0;
            foreach (var day in days.Where(d => d.Day >= 2))
            {
                Assert.IsNotNull(day.Meeting, $"Day {day.Day} should have a Meeting configured.");
                Assert.GreaterOrEqual(day.Documents.Count, 3, $"Day {day.Day} should have at least 3 documents.");
                Assert.GreaterOrEqual(day.Calls.Count, 2, $"Day {day.Day} should have at least 2 calls.");
                week2Docs += day.Documents.Count;
                week2Calls += day.Calls.Count;
            }

            Assert.GreaterOrEqual(week2Docs, 16);
            Assert.GreaterOrEqual(week2Calls, 12);

            var endingGuids = AssetDatabase.FindAssets("t:EndingDefinition", new[] { ContentValidator.EndingSearchFolder });
            var endings = endingGuids
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<EndingDefinition>)
                .Where(e => e != null)
                .ToList();
            Assert.AreEqual(4, endings.Count);
            CollectionAssert.AreEquivalent(
                new[] { EndingKind.Happy, EndingKind.NegeriDalamKabut, EndingKind.Bad, EndingKind.WealthyButParanoid },
                endings.Select(e => e.Kind).ToArray());

            var investigationGuids = AssetDatabase.FindAssets("t:InvestigationDefinition", new[] { ContentValidator.InvestigationSearchFolder });
            var investigations = investigationGuids
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<InvestigationDefinition>)
                .Where(i => i != null)
                .ToList();
            var softLockIssues = ContentValidator.ValidateNoSoftLocks(days, endings, investigations);
            Assert.AreEqual(0, softLockIssues.Count, string.Join("\n", softLockIssues.Select(i => i.Message)));
        }

        [Test]
        public void ProjectAssets_FiveDayCampaignSimulation_CompletesAllFourEndingPathsWithoutSoftLock()
        {
            Assert.AreEqual(EndingKind.Happy, SimulateCampaign(EndingKind.Happy));
            Assert.AreEqual(EndingKind.NegeriDalamKabut, SimulateCampaign(EndingKind.NegeriDalamKabut));
            Assert.AreEqual(EndingKind.Bad, SimulateCampaign(EndingKind.Bad));
            Assert.AreEqual(EndingKind.WealthyButParanoid, SimulateCampaign(EndingKind.WealthyButParanoid));
        }

        private static EndingKind SimulateCampaign(EndingKind targetPath)
        {
            var rules = AssetDatabase.LoadAssetAtPath<MeterRuleCatalog>(ContentValidator.MeterCatalogPath);
            var gameConfig = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Project/Data/Config/GameConfig.asset");
            var budgetConfig = AssetDatabase.LoadAssetAtPath<BudgetConfig>("Assets/_Project/Data/Config/BudgetConfig.asset");
            var investigation = AssetDatabase.LoadAssetAtPath<InvestigationDefinition>("Assets/_Project/Data/Investigations/PoliceInspector.asset");
            var days = Enumerable.Range(1, 5)
                .Select(d => AssetDatabase.LoadAssetAtPath<DayConfig>($"Assets/_Project/Data/Days/SO_Day_0{d}.asset"))
                .ToArray();

            Assert.IsNotNull(rules);
            Assert.IsNotNull(gameConfig);
            Assert.IsNotNull(investigation);
            Assert.IsTrue(days.All(d => d != null));

            var session = new GameSession(rules, gameConfig, budgetConfig, investigation);
            var docs = new DocumentSystem(session.Bus, session.Meters, session.Clock);
            var phone = new PhoneSystem(session.Bus, session.Meters, session.Clock, session.State);

            EndingResolved? resolved = null;
            session.Bus.Subscribe<EndingResolved>(e => resolved = e);
            session.Bus.Subscribe<DayEnded>(e =>
            {
                if (e.Day >= 5)
                {
                    session.ResolveEnding();
                }
            });

            session.StartNewGame(1, days[0]);

            var approveIdsByPath = new HashSet<string>(StringComparer.Ordinal);
            if (targetPath == EndingKind.Bad)
            {
                approveIdsByPath.Add("doc.cv_receipt.01");
                approveIdsByPath.Add("doc.fleet_d2");
            }
            else if (targetPath == EndingKind.WealthyButParanoid)
            {
                approveIdsByPath.Add("doc.cv_receipt.01");
                approveIdsByPath.Add("doc.memo_d2");
                approveIdsByPath.Add("doc.fleet_d2");
                approveIdsByPath.Add("doc.kuitansi_d3");
                approveIdsByPath.Add("doc.kuitansi_besar_d4");
            }

            var rejectIdsByPath = new HashSet<string>(StringComparer.Ordinal);
            if (targetPath == EndingKind.NegeriDalamKabut)
            {
                rejectIdsByPath.Add("doc.rs_oxygen_d3");
            }
            else if (targetPath == EndingKind.Bad || targetPath == EndingKind.WealthyButParanoid)
            {
                rejectIdsByPath.Add("doc.pengembalian_d5");
            }

            var cleanApproveIds = new HashSet<string>(StringComparer.Ordinal)
            {
                "doc.damkar_memo.01", "doc.rs_oxygen.01", "doc.n95_mask.01",
                "doc.masker_d2", "doc.evakuasi_d2",
                "doc.rs_oxygen_d3", "doc.audit_d3",
                "doc.bpk_d4", "doc.rekonsiliasi_d4",
                "doc.darurat_akhir_d5", "doc.likuidasi_d5", "doc.pengembalian_d5"
            };

            for (var dayIndex = 0; dayIndex < days.Length; dayIndex++)
            {
                var dayConfig = days[dayIndex];
                if (dayIndex > 0)
                {
                    Assert.IsTrue(session.AdvanceToNextDay(dayConfig), $"Failed to advance to day {dayConfig.Day}.");
                }

                docs.LoadDay(dayConfig.Documents);
                phone.LoadDay(dayConfig.Calls);

                while (session.Investigation.IsActive)
                {
                    var question = session.Investigation.CurrentQuestion;
                    Assert.IsNotNull(question);
                    var safe = question.Answers.First(a => !a.ArrestsPlayer);
                    Assert.IsTrue(session.Investigation.Answer(safe.Id));
                }

                Assert.IsFalse(session.Meters.IsBusted, $"Player busted unexpectedly on start of day {dayConfig.Day} ({targetPath}).");

                session.Bus.Publish(new TabOpened("arsip"));
                session.Bus.Publish(new TabOpened("alokasi"));
                if (dayConfig.Day == 5)
                {
                    Assert.IsTrue(session.Budget.SetAllocations(120_000_000L, 120_000_000L, 50_000_000L, 20_000_000L));
                }
                Assert.IsTrue(session.Budget.Commit());
                session.Bus.Publish(new TabOpened("hotspot"));

                for (var minute = 540; minute < 1020; minute += 5)
                {
                    session.Clock.SetMinuteOfDay(minute);

                    session.Meetings.Tick();
                    if (session.Meetings.IsActive && dayConfig.Meeting != null && dayConfig.Meeting.Choices.Length > 0)
                    {
                        var choice = dayConfig.Meeting.Choices[0];
                        Assert.IsNotNull(session.Meetings.Resolve(choice.Id));
                        session.Meetings.Close();
                    }

                    phone.Tick();
                    if (phone.State == PhoneState.Ringing && phone.Ringing != null)
                    {
                        var call = phone.Ringing;
                        Assert.IsTrue(phone.Answer());
                        var choiceId = call.Choices[0].id;
                        if (targetPath != EndingKind.WealthyButParanoid && call.Id == "call.budi_d1")
                        {
                            choiceId = "report";
                        }
                        else if (targetPath != EndingKind.WealthyButParanoid && (call.Id == "call.budi_d2" || call.Id == "call.budi_d3"))
                        {
                            choiceId = call.Choices[1].id;
                        }
                        else if (call.Id == "call.maya_d5" && targetPath != EndingKind.WealthyButParanoid)
                        {
                            choiceId = "confess";
                        }

                        var res = phone.Choose(choiceId);
                        Assert.IsTrue(res.RuleApplied, $"Call {call.Id} choice {choiceId} missing rule.");
                    }

                    while (docs.OpenNext())
                    {
                        var current = docs.Current;
                        bool approve;
                        if (approveIdsByPath.Contains(current.Id))
                        {
                            approve = true;
                        }
                        else if (rejectIdsByPath.Contains(current.Id))
                        {
                            approve = false;
                        }
                        else
                        {
                            approve = cleanApproveIds.Contains(current.Id);
                        }

                        docs.Stamp(approve);
                    }
                }

                Assert.IsFalse(session.Meters.IsBusted, $"Player busted during day {dayConfig.Day} ({targetPath}). Suspicion={session.Meters.Suspicion}");
                session.Bus.Publish(new DailyReportSubmitted(dayConfig.Day, 0));

                foreach (var status in session.Objectives.All)
                {
                    Assert.AreNotEqual(
                        ObjectiveState.Active,
                        status.State,
                        $"Day {dayConfig.Day} ({targetPath}) objective {status.Id} stayed Active, indicating a soft-lock.");

                    if (status.Definition.Kind != ObjectiveKind.DocumentApproved)
                    {
                        Assert.AreEqual(
                            ObjectiveState.Completed,
                            status.State,
                            $"Day {dayConfig.Day} ({targetPath}) objective {status.Id} was {status.State} instead of Completed.");
                    }
                }

                session.Clock.SetMinuteOfDay(1020);
                session.Clock.Tick(1f);
            }

            Assert.IsNotNull(resolved, $"Ending was not resolved after Day 5 for path {targetPath}.");
            session.EndSession();
            return resolved.Value.Kind;
        }
    }
}

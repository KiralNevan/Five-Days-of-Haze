using System;
using System.Collections.Generic;
using System.Linq;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Documents.Editor;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using NUnit.Framework;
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
    }
}

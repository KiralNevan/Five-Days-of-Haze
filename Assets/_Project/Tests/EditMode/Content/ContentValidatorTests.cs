using System.Collections.Generic;
using System.Linq;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Documents.Editor;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests.Content
{
    public sealed class ContentValidatorTests
    {
        private MeterRuleCatalog _catalog;

        [SetUp]
        public void SetUp()
        {
            _catalog = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            _catalog.SetRules(new[] { new MeterRule("doc.known.approve", 1f, 1f) });
        }

        private static DocumentDefinition Doc(string id, string approveRule)
        {
            var document = ScriptableObject.CreateInstance<DocumentDefinition>();
            document.Configure(id, "Title", DocumentType.Memo, "body", 0, approveRule, string.Empty, string.Empty, string.Empty);
            return document;
        }

        private static PhoneCallDefinition Call(string id, int day, int hour)
        {
            var call = ScriptableObject.CreateInstance<PhoneCallDefinition>();
            call.Configure(
                id,
                day,
                hour,
                0,
                "Name",
                "Role",
                "Opening",
                new string[0],
                new[] { new CallChoice("a", "A", "doc.known.approve", "ok", string.Empty) },
                string.Empty);
            return call;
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
        public void DuplicateIds_ProduceError()
        {
            var issues = ContentValidator.Validate(
                new[] { Doc("dup", "doc.known.approve"), Doc("dup", "doc.known.approve") },
                new PhoneCallDefinition[0],
                _catalog);

            Assert.IsTrue(HasError(issues, "Duplicate id"));
        }

        [Test]
        public void UnknownRule_ProducesError()
        {
            var issues = ContentValidator.Validate(
                new[] { Doc("d1", "doc.unknown.approve") },
                new PhoneCallDefinition[0],
                _catalog);

            Assert.IsTrue(HasError(issues, "not defined in MeterConfig"));
        }

        [Test]
        public void EmptyRule_ProducesWarning()
        {
            var issues = ContentValidator.Validate(
                new[] { Doc("d1", string.Empty) },
                new PhoneCallDefinition[0],
                _catalog);

            Assert.IsTrue(HasWarning(issues, "approveRuleId is empty"));
        }

        [Test]
        public void DayOutOfRange_ProducesError()
        {
            var issues = ContentValidator.Validate(
                new DocumentDefinition[0],
                new[] { Call("c1", 6, 10) },
                _catalog);

            Assert.IsTrue(HasError(issues, "outside 1-5"));
        }

        [Test]
        public void HourOutOfRange_ProducesError()
        {
            var issues = ContentValidator.Validate(
                new DocumentDefinition[0],
                new[] { Call("c1", 1, 20) },
                _catalog);

            Assert.IsTrue(HasError(issues, "outside 9-17"));
        }

        [Test]
        public void ProjectCampaignAssets_HaveNoContentErrors()
        {
            var issues = ContentValidator.Validate(ContentValidator.LoadDefaultRules());
            var errors = issues
                .Where(issue => issue.Severity == ContentIssueSeverity.Error)
                .Select(issue => issue.AssetPath + ": " + issue.Message)
                .ToArray();

            Assert.IsEmpty(errors, string.Join("\n", errors));
        }
    }
}

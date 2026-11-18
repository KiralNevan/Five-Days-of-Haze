using System.Collections.Generic;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class DocumentSystemTests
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
        private DocumentSystem _docs;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _meters = new MeterSystem(_bus, new FakeRuleSource(
                new MeterRule("doc.approve", 4f, 2f),
                new MeterRule("doc.reject", 0f, 3f)));
            _docs = new DocumentSystem(_bus, _meters);
            _docs.LoadDay(new[] { MakeDoc("doc-01", "doc.approve", "doc.reject"), MakeDoc("doc-02", "", "") });
        }

        [Test]
        public void OpenNext_ReturnsFirstDocumentAndSetsCurrent()
        {
            var ok = _docs.OpenNext();

            Assert.IsTrue(ok);
            Assert.IsNotNull(_docs.Current);
            Assert.AreEqual("doc-01", _docs.Current.Id);
        }

        [Test]
        public void StampApprove_PublishesDocumentStampedApprovedAndAdvances()
        {
            DocumentStamped? captured = null;
            _bus.Subscribe<DocumentStamped>(e => captured = e);

            _docs.OpenNext();
            _docs.Stamp(true, "alasan");

            Assert.IsNotNull(captured);
            Assert.AreEqual("doc-01", captured.Value.DocumentId);
            Assert.IsTrue(captured.Value.Approved);
            Assert.IsNull(_docs.Current);
        }

        [Test]
        public void StampReject_PublishesDocumentStampedNotApproved()
        {
            DocumentStamped? captured = null;
            _bus.Subscribe<DocumentStamped>(e => captured = e);

            _docs.OpenNext();
            _docs.Stamp(false, "alasan");

            Assert.IsNotNull(captured);
            Assert.AreEqual("doc-01", captured.Value.DocumentId);
            Assert.IsFalse(captured.Value.Approved);
        }

        [Test]
        public void OpenNext_WhenQueueEmpty_ReturnsFalseAndCurrentNull()
        {
            _docs.OpenNext();
            _docs.Stamp(true);
            _docs.OpenNext();
            _docs.Stamp(true);

            var ok = _docs.OpenNext();

            Assert.IsFalse(ok);
            Assert.IsNull(_docs.Current);
        }

        private static DocumentDefinition MakeDoc(string id, string approveRule, string rejectRule)
        {
            var def = ScriptableObject.CreateInstance<DocumentDefinition>();
            def.Configure(id, id, DocumentType.Memo, "", 0, approveRule, rejectRule, "", "");
            return def;
        }
    }
}

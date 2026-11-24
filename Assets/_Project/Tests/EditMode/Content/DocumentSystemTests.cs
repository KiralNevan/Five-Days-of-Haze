using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests.Content
{
    public sealed class DocumentSystemTests
    {
        private EventBus _bus;
        private MeterSystem _meters;
        private DocumentSystem _system;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            var catalog = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            catalog.SetRules(new[]
            {
                new MeterRule("doc.test.approve", 4f, 2f),
                new MeterRule("doc.test.reject", 0f, -1f)
            });
            _meters = new MeterSystem(_bus, catalog);
            _system = new DocumentSystem(_bus, _meters);
        }

        [TearDown]
        public void TearDown()
        {
            _bus.Clear();
        }

        private static DocumentDefinition MakeDocument(string id, string approveRule, string rejectRule)
        {
            var document = ScriptableObject.CreateInstance<DocumentDefinition>();
            document.Configure(id, id, DocumentType.Memo, "body", 0, approveRule, rejectRule, "approved", "rejected");
            return document;
        }

        [Test]
        public void Queue_PreservesOrder()
        {
            var first = MakeDocument("d1", "doc.test.approve", "doc.test.reject");
            var second = MakeDocument("d2", "doc.test.approve", "doc.test.reject");

            _system.LoadDay(new[] { first, second });

            Assert.IsTrue(_system.OpenNext());
            Assert.AreSame(first, _system.Current);

            _system.Stamp(true);

            Assert.IsTrue(_system.OpenNext());
            Assert.AreSame(second, _system.Current);
        }

        [Test]
        public void StampApprove_AppliesApproveRule()
        {
            _system.LoadDay(new[] { MakeDocument("d1", "doc.test.approve", "doc.test.reject") });
            _system.OpenNext();

            var result = _system.Stamp(true);

            Assert.IsTrue(result.RuleApplied);
            Assert.AreEqual(4f, _meters.Corruption);
            Assert.AreEqual(2f, _meters.Suspicion);
        }

        [Test]
        public void StampReject_AppliesRejectRule()
        {
            _meters.Set(MeterType.Suspicion, 10f);
            _system.LoadDay(new[] { MakeDocument("d1", "doc.test.approve", "doc.test.reject") });
            _system.OpenNext();

            var result = _system.Stamp(false);

            Assert.IsTrue(result.RuleApplied);
            Assert.AreEqual(0f, _meters.Corruption);
            Assert.AreEqual(9f, _meters.Suspicion);
        }

        [Test]
        public void Stamp_WithEmptyRule_DoesNotChangeMeters()
        {
            _system.LoadDay(new[] { MakeDocument("d1", string.Empty, string.Empty) });
            _system.OpenNext();

            var result = _system.Stamp(true);

            Assert.IsFalse(result.RuleApplied);
            Assert.AreEqual(0f, _meters.Corruption);
            Assert.AreEqual(0f, _meters.Suspicion);
        }

        [Test]
        public void Stamp_PublishesDocumentStampedOnce()
        {
            var count = 0;
            var lastId = string.Empty;
            var lastApproved = false;

            _bus.Subscribe<DocumentStamped>(evt =>
            {
                count++;
                lastId = evt.DocumentId;
                lastApproved = evt.Approved;
            });

            _system.LoadDay(new[] { MakeDocument("d1", "doc.test.approve", string.Empty) });
            _system.OpenNext();
            _system.Stamp(true);

            Assert.AreEqual(1, count);
            Assert.AreEqual("d1", lastId);
            Assert.IsTrue(lastApproved);
        }

        [Test]
        public void Stamp_PublishesConfiguredStoryFlag()
        {
            var state = new GameState(_bus);
            var document = ScriptableObject.CreateInstance<DocumentDefinition>();
            document.Configure(
                "d1",
                "d1",
                DocumentType.Memo,
                "body",
                0,
                "doc.test.approve",
                "doc.test.reject",
                "approved",
                "rejected",
                0,
                "KambingHitam",
                "VendorSelamat");
            _system.LoadDay(new[] { document });
            _system.OpenNext();

            _system.Stamp(false);

            Assert.IsTrue(state.HasFlag("VendorSelamat"));
            Assert.IsFalse(state.HasFlag("KambingHitam"));
        }
    }
}

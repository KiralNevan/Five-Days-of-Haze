using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class AssistantSystemTests
    {
        private sealed class EmptyRules : IMeterRuleSource
        {
            public bool TryGet(string ruleId, out MeterRule rule)
            {
                rule = default;
                return false;
            }
        }

        private EventBus _bus;
        private DocumentSystem _documents;
        private GameClock _clock;
        private AssistantSystem _assistant;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            var config = ScriptableObject.CreateInstance<GameConfig>();
            config.Configure(540, 1020, 1f);
            _clock = new GameClock(_bus, config);
            _clock.StartDay(1);
            _documents = new DocumentSystem(_bus, new MeterSystem(_bus, new EmptyRules()), _clock);
            _documents.RequireDelivery = true;
            _assistant = new AssistantSystem(_documents, _clock);
        }

        [Test]
        public void TryBeginDelivery_WaitsForDocumentMinute()
        {
            _documents.LoadDay(new[] { MakeDocument("doc-1", 600), MakeDocument("doc-2", 660) });

            Assert.AreEqual("doc-1", _assistant.NextDocument.Id);
            Assert.AreEqual(600, _assistant.NextDeliveryMinute);
            Assert.IsFalse(_assistant.TryBeginDelivery(out _));

            _clock.SetMinuteOfDay(600);

            Assert.IsTrue(_assistant.TryBeginDelivery(out var document));
            Assert.AreEqual("doc-1", document.Id);
        }

        [Test]
        public void CompleteDelivery_UnlocksDocumentAndSkipsItForNextDelivery()
        {
            _documents.LoadDay(new[] { MakeDocument("doc-1", 600), MakeDocument("doc-2", 660) });
            _clock.SetMinuteOfDay(660);

            Assert.IsTrue(_assistant.TryBeginDelivery(out var document));
            Assert.IsTrue(_assistant.CompleteDelivery(document));
            Assert.IsTrue(_documents.IsDelivered("doc-1"));
            Assert.IsTrue(_documents.OpenNext());
            Assert.AreEqual("doc-1", _documents.Current.Id);

            Assert.AreEqual("doc-2", _assistant.NextDocument.Id);
        }

        [Test]
        public void DeliverDueNow_DeliversEveryDueDocument()
        {
            _documents.LoadDay(new[] { MakeDocument("doc-1", 600), MakeDocument("doc-2", 660), MakeDocument("doc-3", 900) });
            _clock.SetMinuteOfDay(660);

            Assert.AreEqual(2, _assistant.DeliverDueNow());
            Assert.IsTrue(_documents.IsDelivered("doc-1"));
            Assert.IsTrue(_documents.IsDelivered("doc-2"));
            Assert.IsFalse(_documents.IsDelivered("doc-3"));
            Assert.AreEqual("doc-3", _assistant.NextDocument.Id);
        }

        [Test]
        public void LoadDay_ClearsDeliveryState()
        {
            _documents.LoadDay(new[] { MakeDocument("doc-1", 600) });
            _clock.SetMinuteOfDay(600);
            Assert.IsTrue(_assistant.TryBeginDelivery(out var document));
            Assert.IsTrue(_assistant.CompleteDelivery(document));

            _documents.LoadDay(new[] { MakeDocument("doc-1", 600) });

            Assert.IsFalse(_documents.IsDelivered("doc-1"));
            Assert.AreEqual("doc-1", _assistant.NextDocument.Id);
        }

        [Test]
        public void ZeroMinuteDocument_IsDueAtShiftStart()
        {
            _documents.LoadDay(new[] { MakeDocument("doc-1", 0) });

            Assert.IsTrue(_assistant.TryBeginDelivery(out var document));
            Assert.AreEqual("doc-1", document.Id);
        }

        private static DocumentDefinition MakeDocument(string id, int minute)
        {
            var definition = ScriptableObject.CreateInstance<DocumentDefinition>();
            definition.Configure(id, id, DocumentType.Memo, string.Empty, 0, string.Empty, string.Empty, string.Empty, string.Empty, minute);
            return definition;
        }
    }
}

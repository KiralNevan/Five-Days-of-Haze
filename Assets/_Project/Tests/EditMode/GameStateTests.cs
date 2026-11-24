using FiveDaysOfHaze.Core;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class GameStateTests
    {
        private EventBus _bus;
        private GameState _state;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _state = new GameState(_bus);
        }

        [Test]
        public void DayStarted_UpdatesDay()
        {
            _bus.Publish(new DayStarted(3));

            Assert.AreEqual(3, _state.Day);
        }

        [Test]
        public void SetFlag_NewFlag_PublishesFlagChanged()
        {
            FlagChanged received = default;
            var count = 0;
            _bus.Subscribe<FlagChanged>(evt =>
            {
                received = evt;
                count++;
            });

            var changed = _state.SetFlag("BudiRejected_D1");

            Assert.IsTrue(changed);
            Assert.IsTrue(_state.HasFlag("BudiRejected_D1"));
            Assert.AreEqual(1, count);
            Assert.AreEqual("BudiRejected_D1", received.FlagId);
            Assert.IsTrue(received.Value);
        }

        [Test]
        public void SetFlag_SameValue_DoesNotPublishAgain()
        {
            var count = 0;
            _bus.Subscribe<FlagChanged>(_ => count++);

            _state.SetFlag("KoperDiterima");
            _state.SetFlag("KoperDiterima");

            Assert.AreEqual(1, count);
        }

        [Test]
        public void SetFlag_False_RemovesFlagAndPublishes()
        {
            FlagChanged received = default;
            _state.SetFlag("MayaTrust");

            _bus.Subscribe<FlagChanged>(evt => received = evt);
            var changed = _state.SetFlag("MayaTrust", false);

            Assert.IsTrue(changed);
            Assert.IsFalse(_state.HasFlag("MayaTrust"));
            Assert.AreEqual("MayaTrust", received.FlagId);
            Assert.IsFalse(received.Value);
        }

        [Test]
        public void SetFlag_EmptyId_ReturnsFalseAndDoesNotPublish()
        {
            var count = 0;
            _bus.Subscribe<FlagChanged>(_ => count++);

            Assert.IsFalse(_state.SetFlag(""));
            Assert.IsFalse(_state.SetFlag(null));
            Assert.AreEqual(0, count);
        }

        [Test]
        public void PublishedFlagChanged_UpdatesState()
        {
            _bus.Publish(new FlagChanged("MayaSekutu", true));
            Assert.IsTrue(_state.HasFlag("MayaSekutu"));

            _bus.Publish(new FlagChanged("MayaSekutu", false));
            Assert.IsFalse(_state.HasFlag("MayaSekutu"));
        }

        [Test]
        public void MarkDocumentProcessed_OnlyAddsOnce()
        {
            Assert.IsTrue(_state.MarkDocumentProcessed("doc.damkar_memo"));
            Assert.IsFalse(_state.MarkDocumentProcessed("doc.damkar_memo"));
            Assert.IsTrue(_state.IsDocumentProcessed("doc.damkar_memo"));
            Assert.IsFalse(_state.IsDocumentProcessed("doc.missing"));
        }

        [Test]
        public void AddMoney_AccumulatesAndClampsAtZero()
        {
            _state.AddMoney(-500);
            Assert.AreEqual(0L, _state.PersonalMoney);

            _state.AddMoney(1_500_000);
            _state.AddMoney(-500_000);
            Assert.AreEqual(1_000_000L, _state.PersonalMoney);

            _state.AddMoney(-2_000_000);
            Assert.AreEqual(0L, _state.PersonalMoney);
        }

        [Test]
        public void Reset_ClearsSessionData()
        {
            _bus.Publish(new DayStarted(4));
            _state.SetFlag("RatnaSekutu");
            _state.MarkDocumentProcessed("doc.seal");
            _state.AddMoney(250);

            _state.Reset();

            Assert.AreEqual(0, _state.Day);
            Assert.AreEqual(0L, _state.PersonalMoney);
            Assert.AreEqual(0, _state.Flags.Count);
            Assert.AreEqual(0, _state.ProcessedDocuments.Count);
        }
    }
}

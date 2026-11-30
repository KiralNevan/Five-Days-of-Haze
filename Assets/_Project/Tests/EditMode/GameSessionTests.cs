using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Meters;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class GameSessionTests
    {
        private MeterRuleCatalog _rules;
        private GameConfig _config;

        [SetUp]
        public void SetUp()
        {
            _rules = ScriptableObject.CreateInstance<MeterRuleCatalog>();
            _config = ScriptableObject.CreateInstance<GameConfig>();
            _config.Configure(540, 1020, 1f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_rules);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void StartNewGame_SyncsDayAndResetsSessionData()
        {
            var session = new GameSession(_rules, _config);
            session.State.SetFlag("KoperDiterima");
            session.State.MarkDocumentProcessed("doc.seal");
            session.State.AddMoney(500_000_000);
            session.Meters.Add(MeterType.Suspicion, 100f, "test");

            session.StartNewGame(4);

            Assert.AreEqual(4, session.State.Day);
            Assert.IsFalse(session.State.HasFlag("KoperDiterima"));
            Assert.AreEqual(0, session.State.ProcessedDocuments.Count);
            Assert.AreEqual(0L, session.State.PersonalMoney);
            Assert.AreEqual(0f, session.Meters.Suspicion);
            Assert.IsFalse(session.Meters.IsBusted);

            session.EndSession();
        }

        [Test]
        public void EndSession_StopsClockAndClearsSubscriptions()
        {
            var session = new GameSession(_rules, _config);
            session.StartNewGame(2);
            var eventsAfterEnd = 0;
            session.Bus.Subscribe<DayStarted>(_ => eventsAfterEnd++);

            session.EndSession();
            session.Bus.Publish(new DayStarted(3));

            Assert.IsFalse(session.Clock.IsRunning);
            Assert.AreEqual(0, eventsAfterEnd);
        }

        [Test]
        public void SuspicionMax_PublishesInstantBusted()
        {
            var session = new GameSession(_rules, _config);
            session.StartNewGame(3);

            InstantBusted? received = null;
            session.Bus.Subscribe<InstantBusted>(evt => received = evt);
            session.Meters.Add(MeterType.Suspicion, 100f, "test");

            Assert.IsTrue(received.HasValue);
            Assert.AreEqual(3, received.Value.Day);
            Assert.AreEqual(100f, received.Value.Suspicion);
            session.EndSession();
        }
    }
}

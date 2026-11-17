using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using FiveDaysOfHaze.Gameplay;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class FireConditionTests
    {
        private EventBus _bus;
        private GameState _state;
        private BudgetManager _budget;
        private FireCondition _fire;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _state = new GameState(_bus);
            _budget = new BudgetManager(_bus, BudgetSettings.Default);
            _fire = new FireCondition(_bus, _budget, _state);
        }

        [Test]
        public void NewSession_Uncommitted_NoContainmentYet()
        {
            Assert.AreEqual(0f, _fire.Containment, 0.0001f);
            Assert.IsFalse(_fire.ApiTertangani);
        }

        [Test]
        public void CommitDefaultAllocations_HandlesFire()
        {
            _budget.Commit();

            Assert.IsTrue(_fire.ApiTertangani);
            Assert.AreEqual(100f, _fire.Containment, 0.0001f);
        }

        [Test]
        public void CommitWithoutFirefighting_LeavesFireUnhandled()
        {
            _budget.SetAllocations(0L, 0L, 265_000_000L, 45_000_000L);
            _budget.Commit();

            Assert.AreEqual(0f, _fire.Containment, 0.0001f);
            Assert.IsFalse(_fire.ApiTertangani);
        }

        [Test]
        public void Skim_ReducesContainmentAfterCommit()
        {
            _budget.SetSkimPercent(15f);
            _budget.Commit();

            Assert.AreEqual(85f, _fire.Containment, 0.01f);
        }

        [Test]
        public void ResidentsIgnored_BlocksHandledEvenWhenFunded()
        {
            _budget.Commit();
            Assert.IsTrue(_fire.ApiTertangani);

            _state.SetFlag(FireCondition.ResidentsIgnoredFlagId);

            Assert.IsFalse(_fire.ApiTertangani);
        }

        [Test]
        public void Commit_PublishesFireConditionChanged()
        {
            FireConditionChanged received = default;
            var count = 0;
            _bus.Subscribe<FireConditionChanged>(evt =>
            {
                received = evt;
                count++;
            });

            _budget.Commit();

            Assert.AreEqual(1, count);
            Assert.AreEqual(100f, received.Containment, 0.0001f);
            Assert.IsTrue(received.ApiTertangani);
        }
    }
}

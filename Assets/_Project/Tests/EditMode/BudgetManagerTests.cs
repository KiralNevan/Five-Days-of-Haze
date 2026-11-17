using System.Collections.Generic;
using FiveDaysOfHaze.Budgeting;
using FiveDaysOfHaze.Core;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class BudgetManagerTests
    {
        private EventBus _bus;
        private BudgetManager _budget;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
            _budget = new BudgetManager(_bus, BudgetSettings.Default);
        }

        [Test]
        public void Defaults_SplitExistingAnggaranAndRemainUncommitted()
        {
            Assert.AreEqual(310_000_000L, _budget.TotalBudget);
            Assert.AreEqual(62_000_000L, _budget.Allocated(BudgetCategory.Damkar));
            Assert.AreEqual(120_000_000L, _budget.Allocated(BudgetCategory.WaterBombing));
            Assert.AreEqual(85_000_000L, _budget.Allocated(BudgetCategory.Logistik));
            Assert.AreEqual(43_000_000L, _budget.Allocated(BudgetCategory.LainLain));
            Assert.AreEqual(310_000_000L, _budget.TotalAllocated);
            Assert.IsFalse(_budget.IsCommitted);
        }

        [Test]
        public void SetAllocations_RejectsOverBudget()
        {
            var changed = _budget.SetAllocations(200_000_000L, 120_000_000L, 85_000_000L, 45_000_000L);

            Assert.IsFalse(changed);
            Assert.AreEqual(62_000_000L, _budget.Allocated(BudgetCategory.Damkar));
        }

        [Test]
        public void Skim_ReducesEffectiveAllocation()
        {
            Assert.IsTrue(_budget.SetSkimPercent(10f));

            Assert.AreEqual(31_000_000L, _budget.SkimAmount);
            Assert.AreEqual(279_000_000L, _budget.EffectiveTotal);
            Assert.AreEqual(55_800_000L, _budget.Effective(BudgetCategory.Damkar));
        }

        [Test]
        public void Commit_PublishesEachPostAndLocksChanges()
        {
            var allocated = new List<BudgetAllocated>();
            var committed = 0;
            _bus.Subscribe<BudgetAllocated>(allocated.Add);
            _bus.Subscribe<BudgetCommitted>(_ => committed++);

            Assert.IsTrue(_budget.Commit());

            Assert.AreEqual(4, allocated.Count);
            Assert.AreEqual(1, committed);
            Assert.IsTrue(_budget.IsCommitted);
            Assert.IsFalse(_budget.SetAllocations(70_000_000L, 110_000_000L, 85_000_000L, 45_000_000L));
            Assert.IsFalse(_budget.SetSkimPercent(5f));
        }

        [Test]
        public void Reset_RestoresDefaultsAfterCommit()
        {
            _budget.SetSkimPercent(15f);
            _budget.SetAllocations(100_000_000L, 100_000_000L, 65_000_000L, 45_000_000L);
            _budget.Commit();

            _budget.Reset();

            Assert.AreEqual(62_000_000L, _budget.Allocated(BudgetCategory.Damkar));
            Assert.AreEqual(120_000_000L, _budget.Allocated(BudgetCategory.WaterBombing));
            Assert.AreEqual(0f, _budget.SkimPercent);
            Assert.IsFalse(_budget.IsCommitted);
        }
    }
}

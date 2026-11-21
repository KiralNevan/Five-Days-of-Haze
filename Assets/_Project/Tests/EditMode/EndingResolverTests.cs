using FiveDaysOfHaze.Gameplay;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class EndingResolverTests
    {
        [Test]
        public void ZeroCorruption_Handled_IsHappy()
        {
            Assert.AreEqual(EndingKind.Happy, EndingResolver.Resolve(0f, true));
        }

        [Test]
        public void ZeroCorruption_NotHandled_IsNegeriDalamKabut()
        {
            Assert.AreEqual(EndingKind.NegeriDalamKabut, EndingResolver.Resolve(0f, false));
        }

        [Test]
        public void OnePercent_IsBad()
        {
            Assert.AreEqual(EndingKind.Bad, EndingResolver.Resolve(1f, true));
        }

        [Test]
        public void SeventyPercent_IsBad()
        {
            Assert.AreEqual(EndingKind.Bad, EndingResolver.Resolve(70f, true));
        }

        [Test]
        public void SeventyOnePercent_IsWealthyButParanoid()
        {
            Assert.AreEqual(EndingKind.WealthyButParanoid, EndingResolver.Resolve(71f, true));
        }

        [Test]
        public void HundredPercent_IsWealthyButParanoid()
        {
            Assert.AreEqual(EndingKind.WealthyButParanoid, EndingResolver.Resolve(100f, true));
        }

        [Test]
        public void FractionalCorruption_RoundsToNearestPercent()
        {
            Assert.AreEqual(EndingKind.Bad, EndingResolver.Resolve(70.4f, true));
            Assert.AreEqual(EndingKind.WealthyButParanoid, EndingResolver.Resolve(70.6f, true));
        }

        [Test]
        public void OutOfRangeValues_AreClamped()
        {
            Assert.AreEqual(EndingKind.Happy, EndingResolver.Resolve(-5f, true));
            Assert.AreEqual(EndingKind.WealthyButParanoid, EndingResolver.Resolve(150f, true));
        }
    }
}

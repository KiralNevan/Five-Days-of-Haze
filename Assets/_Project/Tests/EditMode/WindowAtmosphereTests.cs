using FiveDaysOfHaze.Environment;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class WindowAtmosphereTests
    {
        [Test]
        public void Severity_IncreasesWithHotspotsAndDropsWhenFireIsHandled()
        {
            var clearDay = WindowAtmosphere.CalculateSeverity(12, 100f, false);
            var severeDay = WindowAtmosphere.CalculateSeverity(41, 0f, false);
            var handledDay = WindowAtmosphere.CalculateSeverity(41, 100f, true);

            Assert.AreEqual(0f, clearDay);
            Assert.AreEqual(1f, severeDay);
            Assert.Less(handledDay, severeDay);
        }
    }
}

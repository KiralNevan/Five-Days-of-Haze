using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.UI;
using NUnit.Framework;
using UnityEngine;

namespace FiveDaysOfHaze.Tests
{
    public sealed class ReportContentTests
    {
        [Test]
        public void DayOne_DetectedHotspotField_MatchesConfiguredCount()
        {
            var config = ScriptableObject.CreateInstance<DayConfig>();
            config.Configure(
                1,
                "test",
                12,
                "Sedang",
                new ObjectiveDefinition[0]);

            var claims = SipdDemoData.CreateClaims(config);
            var field = claims[1];

            Assert.AreEqual("Titik panas terdeteksi", field.Label);
            Assert.AreEqual(0, field.TruthIndex);
            Assert.AreEqual("12 titik", field.Options[0]);
            Assert.AreEqual("12", field.Placeholder);

            var facts = SipdDemoData.CreateFacts(config);
            StringAssert.Contains("Titik panas terdeteksi : 12", facts);
            StringAssert.Contains("Kualitas udara          : Sedang", facts);

            Object.DestroyImmediate(config);
        }
    }
}

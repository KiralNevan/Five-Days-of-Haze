using FiveDaysOfHaze.Gameplay;
using NUnit.Framework;

namespace FiveDaysOfHaze.Tests
{
    public sealed class DailyReportInputTests
    {
        private static readonly string[] SaldoOptions =
        {
            "Rp 190.000.000",
            "Rp 128.000.000",
            "Rp 310.000.000"
        };

        private static readonly string[] TitikOptions =
        {
            "12 titik",
            "8 titik",
            "4 titik",
            "0 titik"
        };

        private static readonly string[] StatusOptions =
        {
            "Terkendali",
            "Sebagian",
            "Masih membara"
        };

        private static readonly string[] IspaOptions =
        {
            "0 kasus",
            "< 10 kasus",
            "10-50 kasus",
            "> 50 kasus"
        };

        [Test]
        public void Rupiah_FormattedInput_MatchesOption()
        {
            Assert.IsTrue(DailyReportInput.TryParse(
                DailyReportFieldKind.Rupiah,
                "Rp 190.000.000",
                SaldoOptions,
                out var optionIndex,
                out var error));

            Assert.AreEqual(0, optionIndex);
            Assert.IsNull(error);
        }

        [Test]
        public void Rupiah_PlainDigits_MatchesOption()
        {
            Assert.IsTrue(DailyReportInput.TryParse(
                DailyReportFieldKind.Rupiah,
                "190000000",
                SaldoOptions,
                out var optionIndex,
                out _));

            Assert.AreEqual(0, optionIndex);
        }

        [Test]
        public void Rupiah_CustomAmount_IsValidLie()
        {
            Assert.IsTrue(DailyReportInput.TryParse(
                DailyReportFieldKind.Rupiah,
                "150.000.000",
                SaldoOptions,
                out var optionIndex,
                out var error));

            Assert.AreEqual(-1, optionIndex);
            Assert.IsNull(error);
        }

        [Test]
        public void Rupiah_NonNumeric_IsRejected()
        {
            Assert.IsFalse(DailyReportInput.TryParse(
                DailyReportFieldKind.Rupiah,
                "banyak",
                SaldoOptions,
                out _,
                out var error));

            Assert.IsNotEmpty(error);
        }

        [Test]
        public void Integer_PlainNumber_MatchesOption()
        {
            Assert.IsTrue(DailyReportInput.TryParse(
                DailyReportFieldKind.Integer,
                "8",
                TitikOptions,
                out var optionIndex,
                out _));

            Assert.AreEqual(1, optionIndex);
        }

        [Test]
        public void Choice_IsCaseInsensitive()
        {
            Assert.IsTrue(DailyReportInput.TryParse(
                DailyReportFieldKind.Choice,
                "sebagian",
                StatusOptions,
                out var optionIndex,
                out _));

            Assert.AreEqual(1, optionIndex);
        }

        [Test]
        public void Choice_InvalidValue_IsRejected()
        {
            Assert.IsFalse(DailyReportInput.TryParse(
                DailyReportFieldKind.Choice,
                "hampir",
                StatusOptions,
                out _,
                out var error));

            StringAssert.Contains("Pilih salah satu", error);
        }

        [Test]
        public void IspaRange_MapsNumberToBand()
        {
            Assert.IsTrue(DailyReportInput.TryParse(DailyReportFieldKind.IspaRange, "0", IspaOptions, out var zero, out _));
            Assert.IsTrue(DailyReportInput.TryParse(DailyReportFieldKind.IspaRange, "5", IspaOptions, out var low, out _));
            Assert.IsTrue(DailyReportInput.TryParse(DailyReportFieldKind.IspaRange, "28", IspaOptions, out var middle, out _));
            Assert.IsTrue(DailyReportInput.TryParse(DailyReportFieldKind.IspaRange, "60", IspaOptions, out var high, out _));

            Assert.AreEqual(0, zero);
            Assert.AreEqual(1, low);
            Assert.AreEqual(2, middle);
            Assert.AreEqual(3, high);
        }

        [Test]
        public void Empty_IsRejected()
        {
            Assert.IsFalse(DailyReportInput.TryParse(
                DailyReportFieldKind.Choice,
                "   ",
                StatusOptions,
                out _,
                out var error));

            Assert.AreEqual("Wajib diisi.", error);
        }
    }
}

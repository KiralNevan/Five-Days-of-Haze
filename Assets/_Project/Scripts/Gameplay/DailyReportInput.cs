using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FiveDaysOfHaze.Gameplay
{
    public enum DailyReportFieldKind
    {
        Rupiah,
        Integer,
        Choice,
        IspaRange
    }

    public static class DailyReportInput
    {
        public static bool TryParse(
            DailyReportFieldKind kind,
            string raw,
            IReadOnlyList<string> options,
            out int optionIndex,
            out string error)
        {
            optionIndex = -1;
            error = null;
            var value = raw?.Trim();
            if (string.IsNullOrEmpty(value))
            {
                error = "Wajib diisi.";
                return false;
            }

            switch (kind)
            {
                case DailyReportFieldKind.Rupiah:
                    if (!TryParseRupiah(value, out var rupiah))
                    {
                        error = "Masukkan angka rupiah, contoh 190.000.000.";
                        return false;
                    }

                    optionIndex = MatchNumber(options, rupiah);
                    return true;

                case DailyReportFieldKind.Integer:
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer) || integer < 0)
                    {
                        error = "Masukkan angka bulat, contoh 8.";
                        return false;
                    }

                    optionIndex = MatchNumber(options, integer);
                    return true;

                case DailyReportFieldKind.Choice:
                    optionIndex = MatchChoice(options, value);
                    if (optionIndex < 0)
                    {
                        error = "Pilih salah satu: " + string.Join(" / ", options) + ".";
                        return false;
                    }

                    return true;

                case DailyReportFieldKind.IspaRange:
                    if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var cases) || cases < 0)
                    {
                        error = "Masukkan angka kasus, contoh 28.";
                        return false;
                    }

                    optionIndex = MapIspaRange(cases);
                    return true;

                default:
                    error = "Jenis isian tidak dikenal.";
                    return false;
            }
        }

        private static bool TryParseRupiah(string raw, out long value)
        {
            value = 0;
            var digits = new StringBuilder();
            foreach (var c in raw)
            {
                if (char.IsDigit(c))
                {
                    digits.Append(c);
                    continue;
                }

                if (char.IsWhiteSpace(c) || c == '.' || c == ',' || c == 'r' || c == 'R' || c == 'p' || c == 'P')
                {
                    continue;
                }

                return false;
            }

            if (digits.Length == 0)
            {
                return false;
            }

            return long.TryParse(digits.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
        }

        private static int MatchNumber(IReadOnlyList<string> options, long value)
        {
            for (var i = 0; i < options.Count; i++)
            {
                if (TryExtractNumber(options[i], out var optionValue) && optionValue == value)
                {
                    return i;
                }
            }

            return -1;
        }

        private static bool TryExtractNumber(string text, out long value)
        {
            value = 0;
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            var digits = new StringBuilder();
            foreach (var c in text)
            {
                if (char.IsDigit(c))
                {
                    digits.Append(c);
                }
            }

            if (digits.Length == 0)
            {
                return false;
            }

            return long.TryParse(digits.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out value);
        }

        private static int MatchChoice(IReadOnlyList<string> options, string value)
        {
            var normalized = NormalizeWhitespace(value);
            for (var i = 0; i < options.Count; i++)
            {
                if (string.Equals(NormalizeWhitespace(options[i]), normalized, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        private static string NormalizeWhitespace(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var builder = new StringBuilder(value.Length);
            var previousWasSpace = false;
            foreach (var c in value.Trim())
            {
                if (char.IsWhiteSpace(c))
                {
                    if (!previousWasSpace)
                    {
                        builder.Append(' ');
                        previousWasSpace = true;
                    }

                    continue;
                }

                builder.Append(c);
                previousWasSpace = false;
            }

            return builder.ToString();
        }

        private static int MapIspaRange(int cases)
        {
            if (cases == 0)
            {
                return 0;
            }

            if (cases < 10)
            {
                return 1;
            }

            if (cases <= 50)
            {
                return 2;
            }

            return 3;
        }
    }
}

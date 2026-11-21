using System;

namespace FiveDaysOfHaze.Gameplay
{
    public static class EndingResolver
    {
        public const int BadUpperBound = 70;

        public static EndingKind Resolve(float corruption, bool apiTertangani)
        {
            var percent = (int)Math.Round(Math.Clamp(corruption, 0f, 100f), MidpointRounding.AwayFromZero);
            if (percent <= 0)
            {
                return apiTertangani ? EndingKind.Happy : EndingKind.NegeriDalamKabut;
            }

            return percent <= BadUpperBound ? EndingKind.Bad : EndingKind.WealthyButParanoid;
        }
    }
}

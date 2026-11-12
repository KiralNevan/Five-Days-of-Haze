namespace FiveDaysOfHaze.Meters
{
    public readonly struct MeterChanged
    {
        public readonly MeterType Type;
        public readonly float Before;
        public readonly float After;
        public readonly float Delta;
        public readonly string Reason;

        public MeterChanged(MeterType type, float before, float after, float delta, string reason)
        {
            Type = type;
            Before = before;
            After = after;
            Delta = delta;
            Reason = reason;
        }
    }

    public readonly struct MeterMaxed
    {
        public readonly MeterType Type;

        public MeterMaxed(MeterType type)
        {
            Type = type;
        }
    }
}

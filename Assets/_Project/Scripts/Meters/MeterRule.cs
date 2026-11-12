using System;

namespace FiveDaysOfHaze.Meters
{
    [Serializable]
    public struct MeterRule
    {
        public string id;
        public float corruptionDelta;
        public float suspicionDelta;

        public MeterRule(string id, float corruptionDelta, float suspicionDelta)
        {
            this.id = id;
            this.corruptionDelta = corruptionDelta;
            this.suspicionDelta = suspicionDelta;
        }
    }
}

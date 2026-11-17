using System;

namespace FiveDaysOfHaze.Gameplay
{
    [Serializable]
    public struct FireParameterSettings
    {
        public float requiredContainmentPercent;

        public static FireParameterSettings Default => new FireParameterSettings
        {
            requiredContainmentPercent = 80f
        };
    }
}

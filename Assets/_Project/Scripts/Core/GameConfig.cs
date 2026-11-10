using UnityEngine;

namespace FiveDaysOfHaze.Core
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Game Config", fileName = "GameConfig")]
    public sealed class GameConfig : ScriptableObject
    {
        [SerializeField] private int dayStartMinutes = 540;
        [SerializeField] private int dayEndMinutes = 1020;
        [SerializeField] private float minutesPerRealSecond = 1f;

        public int DayStartMinutes => dayStartMinutes;
        public int DayEndMinutes => dayEndMinutes;
        public float MinutesPerRealSecond => minutesPerRealSecond;

        public void Configure(int startMinutes, int endMinutes, float rate)
        {
            dayStartMinutes = startMinutes;
            dayEndMinutes = endMinutes;
            minutesPerRealSecond = rate;
        }
    }
}

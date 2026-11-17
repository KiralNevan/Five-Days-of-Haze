using System;
using System.Collections.Generic;
using UnityEngine;

namespace FiveDaysOfHaze.Gameplay
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Day Config", fileName = "SO_Day")]
    public sealed class DayConfig : ScriptableObject
    {
        [SerializeField] private int day = 1;
        [SerializeField] private string subtitle;
        [SerializeField] private int hotspotCount = 12;
        [SerializeField] private string airQuality = "Sedang";
        [SerializeField] private ObjectiveDefinition[] objectives = Array.Empty<ObjectiveDefinition>();
        [SerializeField] private int reportOpenMinute = 930;
        [SerializeField] private MeetingDefinition meeting;

        public int Day => day;

        public string Subtitle => subtitle;

        public int HotspotCount => hotspotCount;

        public string AirQuality => airQuality;

        public IReadOnlyList<ObjectiveDefinition> Objectives => objectives;

        public int ReportOpenMinute => reportOpenMinute;

        public MeetingDefinition Meeting => meeting;

        public void Configure(
            int value,
            string daySubtitle,
            int hotspots,
            string quality,
            ObjectiveDefinition[] definitions,
            int reportMinute = 930,
            MeetingDefinition dayMeeting = null)
        {
            day = value;
            subtitle = daySubtitle;
            hotspotCount = hotspots;
            airQuality = quality;
            objectives = definitions ?? Array.Empty<ObjectiveDefinition>();
            reportOpenMinute = reportMinute;
            meeting = dayMeeting;
        }
    }
}

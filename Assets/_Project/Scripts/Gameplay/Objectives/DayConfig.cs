using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Phone;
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
        [SerializeField] private DocumentDefinition[] documents = Array.Empty<DocumentDefinition>();
        [SerializeField] private PhoneCallDefinition[] calls = Array.Empty<PhoneCallDefinition>();

        public int Day => day;

        public string Subtitle => subtitle;

        public int HotspotCount => hotspotCount;

        public string AirQuality => airQuality;

        public IReadOnlyList<ObjectiveDefinition> Objectives => objectives;

        public int ReportOpenMinute => reportOpenMinute;

        public MeetingDefinition Meeting => meeting;

        public IReadOnlyList<DocumentDefinition> Documents => documents;

        public IReadOnlyList<PhoneCallDefinition> Calls => calls;

        public void Configure(
            int value,
            string daySubtitle,
            int hotspots,
            string quality,
            ObjectiveDefinition[] definitions,
            int reportMinute = 930,
            MeetingDefinition dayMeeting = null,
            DocumentDefinition[] dayDocuments = null,
            PhoneCallDefinition[] dayCalls = null)
        {
            day = value;
            subtitle = daySubtitle;
            hotspotCount = hotspots;
            airQuality = quality;
            objectives = definitions ?? Array.Empty<ObjectiveDefinition>();
            reportOpenMinute = reportMinute;
            meeting = dayMeeting;
            documents = dayDocuments ?? Array.Empty<DocumentDefinition>();
            calls = dayCalls ?? Array.Empty<PhoneCallDefinition>();
        }
    }
}

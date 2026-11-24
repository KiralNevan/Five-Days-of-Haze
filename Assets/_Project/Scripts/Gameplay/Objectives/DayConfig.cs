using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Documents;
using FiveDaysOfHaze.Phone;
using UnityEngine;

namespace FiveDaysOfHaze.Gameplay
{
    [Serializable]
    public sealed class HotspotRegionData
    {
        [SerializeField] private string id;
        [SerializeField] private string regionName;
        [SerializeField] private string province;
        [SerializeField] private Vector2 mapPosition;
        [SerializeField] private int hotspotCount;
        [SerializeField] private int intensity;
        [SerializeField] private int pm25;
        [SerializeField] private string wind;
        [SerializeField] private string status;
        [SerializeField] private string trend;
        [SerializeField] private long estimatedCost;

        public string Id => id;
        public string RegionName => regionName;
        public string Province => province;
        public Vector2 MapPosition => mapPosition;
        public int HotspotCount => hotspotCount;
        public int Intensity => intensity;
        public int Pm25 => pm25;
        public string Wind => wind;
        public string Status => status;
        public string Trend => trend;
        public long EstimatedCost => estimatedCost;

        public void Configure(
            string regionId,
            string name,
            string regionProvince,
            Vector2 position,
            int count,
            int regionIntensity,
            int regionPm25,
            string regionWind,
            string regionStatus,
            string regionTrend,
            long cost)
        {
            id = regionId;
            regionName = name;
            province = regionProvince;
            mapPosition = position;
            hotspotCount = count;
            intensity = regionIntensity;
            pm25 = regionPm25;
            wind = regionWind;
            status = regionStatus;
            trend = regionTrend;
            estimatedCost = cost;
        }
    }

    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Day Config", fileName = "SO_Day")]
    public sealed class DayConfig : ScriptableObject
    {
        [SerializeField] private int day = 1;
        [SerializeField] private string subtitle;
        [SerializeField] private int hotspotCount = 12;
        [SerializeField] private string airQuality = "Sedang";
        [SerializeField] private HotspotRegionData[] hotspotRegions = Array.Empty<HotspotRegionData>();
        [SerializeField] private ObjectiveDefinition[] objectives = Array.Empty<ObjectiveDefinition>();
        [SerializeField] private int reportOpenMinute = 930;
        [SerializeField] private MeetingDefinition meeting;
        [SerializeField] private DocumentDefinition[] documents = Array.Empty<DocumentDefinition>();
        [SerializeField] private PhoneCallDefinition[] calls = Array.Empty<PhoneCallDefinition>();

        public int Day => day;

        public string Subtitle => subtitle;

        public int HotspotCount => hotspotCount;

        public string AirQuality => airQuality;

        public IReadOnlyList<HotspotRegionData> HotspotRegions => hotspotRegions;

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
            PhoneCallDefinition[] dayCalls = null,
            HotspotRegionData[] dayHotspotRegions = null)
        {
            day = value;
            subtitle = daySubtitle;
            hotspotCount = hotspots;
            airQuality = quality;
            hotspotRegions = dayHotspotRegions ?? Array.Empty<HotspotRegionData>();
            objectives = definitions ?? Array.Empty<ObjectiveDefinition>();
            reportOpenMinute = reportMinute;
            meeting = dayMeeting;
            documents = dayDocuments ?? Array.Empty<DocumentDefinition>();
            calls = dayCalls ?? Array.Empty<PhoneCallDefinition>();
        }

        public void SetHotspotRegions(HotspotRegionData[] regions)
        {
            hotspotRegions = regions ?? Array.Empty<HotspotRegionData>();
        }
    }
}

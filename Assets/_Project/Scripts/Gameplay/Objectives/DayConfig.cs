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

        public int Day => day;

        public string Subtitle => subtitle;

        public int HotspotCount => hotspotCount;

        public string AirQuality => airQuality;

        public IReadOnlyList<ObjectiveDefinition> Objectives => objectives;

        public void Configure(
            int value,
            string daySubtitle,
            int hotspots,
            string quality,
            ObjectiveDefinition[] definitions)
        {
            day = value;
            subtitle = daySubtitle;
            hotspotCount = hotspots;
            airQuality = quality;
            objectives = definitions ?? Array.Empty<ObjectiveDefinition>();
        }
    }
}

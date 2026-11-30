using System;

namespace FiveDaysOfHaze.Core
{
    [Serializable]
    public sealed class SaveData
    {
        public int version = SaveSystem.CurrentVersion;
        public int day = 1;
        public float corruption;
        public float suspicion;
        public bool busted;
        public long personalMoney;
        public string[] flags = Array.Empty<string>();
        public string[] processedDocuments = Array.Empty<string>();
        public int pendingInspectorDay;
        public bool ended;
        public int endingKind;
    }
}

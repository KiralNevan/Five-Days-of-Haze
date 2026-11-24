using System;
using System.Collections.Generic;
using UnityEngine;

namespace FiveDaysOfHaze.Documents
{
    [Serializable]
    public sealed class AssistantTopic
    {
        [SerializeField] private string id;
        [SerializeField] private string label;

        public string Id => id;

        public string Label => label;

        public void Configure(string topicId, string topicLabel)
        {
            id = topicId;
            label = topicLabel;
        }
    }

    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Assistant", fileName = "SO_Assistant")]
    public sealed class AssistantDefinition : ScriptableObject
    {
        [SerializeField] private string assistantName = "Bu Ratna";
        [SerializeField] private string role = "Asisten Pimpinan";
        [SerializeField, TextArea(2, 4)] private string[] greetings = Array.Empty<string>();
        [SerializeField] private GameObject modelPrefab;
        [SerializeField, TextArea(1, 3)] private string morningClosing = "Kalau Bapak perlu sesuatu, tanya saja. Saya ke meja saya dulu.";
        [SerializeField] private AssistantTopic[] topics = Array.Empty<AssistantTopic>();

        public string AssistantName => assistantName;

        public string Role => role;

        public GameObject ModelPrefab => modelPrefab;

        public string MorningClosing => string.IsNullOrEmpty(morningClosing)
            ? "Kalau Bapak perlu sesuatu, tanya saja. Saya ke meja saya dulu."
            : morningClosing;

        public IReadOnlyList<AssistantTopic> Topics => topics ?? Array.Empty<AssistantTopic>();

        public string Greeting(int day)
        {
            if (greetings == null || greetings.Length == 0)
            {
                return "Selamat pagi, Pak Arya.";
            }

            var index = Mathf.Clamp(day - 1, 0, greetings.Length - 1);
            return greetings[index];
        }

        public void Configure(string name, string assistantRole, string[] dailyGreetings)
        {
            assistantName = name;
            role = assistantRole;
            greetings = dailyGreetings ?? Array.Empty<string>();
        }
    }
}

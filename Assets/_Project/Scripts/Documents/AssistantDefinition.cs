using System;
using UnityEngine;

namespace FiveDaysOfHaze.Documents
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Assistant", fileName = "SO_Assistant")]
    public sealed class AssistantDefinition : ScriptableObject
    {
        [SerializeField] private string assistantName = "Bu Ratna";
        [SerializeField] private string role = "Asisten Pimpinan";
        [SerializeField, TextArea(2, 4)] private string[] greetings = Array.Empty<string>();
        [SerializeField] private GameObject modelPrefab;

        public string AssistantName => assistantName;

        public string Role => role;

        public GameObject ModelPrefab => modelPrefab;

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

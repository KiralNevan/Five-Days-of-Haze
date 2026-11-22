using System;
using UnityEngine;

namespace FiveDaysOfHaze.Gameplay
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Ending", fileName = "SO_Ending")]
    public sealed class EndingDefinition : ScriptableObject
    {
        [SerializeField] private EndingKind kind;
        [SerializeField] private string title;
        [SerializeField, TextArea(4, 12)] private string description;
        [SerializeField] private string sceneName;

        public EndingKind Kind => kind;

        public string Title => title;

        public string Description => description;

        public string SceneName => sceneName;

        public void Configure(EndingKind endingKind, string endingTitle, string endingDescription, string endingScene)
        {
            kind = endingKind;
            title = endingTitle;
            description = endingDescription;
            sceneName = endingScene;
        }
    }

    [Serializable]
    public readonly struct EndingResolved
    {
        public readonly EndingKind Kind;
        public readonly float Corruption;
        public readonly bool ApiTertangani;

        public EndingResolved(EndingKind kind, float corruption, bool apiTertangani)
        {
            Kind = kind;
            Corruption = corruption;
            ApiTertangani = apiTertangani;
        }
    }
}

using System;
using UnityEngine;

namespace FiveDaysOfHaze.Gameplay
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Meeting", fileName = "SO_Meeting")]
    public sealed class MeetingDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private int day = 1;
        [SerializeField] private int startMinute = 660;
        [SerializeField] private string title;
        [SerializeField] private string location;
        [SerializeField, TextArea(3, 8)] private string contextText;
        [SerializeField] private string[] participants = Array.Empty<string>();
        [SerializeField] private string[] agenda = Array.Empty<string>();
        [SerializeField] private MeetingChoice[] choices = Array.Empty<MeetingChoice>();
        [SerializeField, TextArea(3, 8)] private string closingText;
        [SerializeField] private string missedRuleId;

        public string Id => id;

        public int Day => day;

        public int StartMinute => startMinute;

        public string Title => title;

        public string Location => location;

        public string ContextText => contextText;

        public string[] Participants => participants;

        public string[] Agenda => agenda;

        public MeetingChoice[] Choices => choices;

        public string ClosingText => closingText;

        public string MissedRuleId => missedRuleId;

        public MeetingChoice FindChoice(string choiceId)
        {
            if (choices == null)
            {
                return null;
            }

            for (var i = 0; i < choices.Length; i++)
            {
                if (choices[i] != null && string.Equals(choices[i].Id, choiceId, StringComparison.Ordinal))
                {
                    return choices[i];
                }
            }

            return null;
        }

        public void Configure(
            string meetingId,
            int meetingDay,
            int minuteOfDay,
            string meetingTitle,
            string meetingLocation,
            string context,
            string[] meetingParticipants,
            string[] meetingAgenda,
            MeetingChoice[] meetingChoices,
            string closing,
            string missedRule)
        {
            id = meetingId;
            day = meetingDay;
            startMinute = minuteOfDay;
            title = meetingTitle;
            location = meetingLocation;
            contextText = context;
            participants = meetingParticipants ?? Array.Empty<string>();
            agenda = meetingAgenda ?? Array.Empty<string>();
            choices = meetingChoices ?? Array.Empty<MeetingChoice>();
            closingText = closing;
            missedRuleId = missedRule;
        }
    }
}

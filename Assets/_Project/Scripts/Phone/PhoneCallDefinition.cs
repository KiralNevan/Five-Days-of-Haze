using UnityEngine;
using FiveDaysOfHaze.Core;

namespace FiveDaysOfHaze.Phone
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Phone Call", fileName = "SO_Call")]
    public sealed class PhoneCallDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private int day = 1;
        [SerializeField] private int ringHour = 9;
        [SerializeField] private int ringMinute;
        [SerializeField] private string callerName;
        [SerializeField] private string callerRole;
        [SerializeField] private string openingLine;
        [SerializeField, TextArea(2, 6)] private string[] dialogLines = new string[0];
        [SerializeField] private CallChoice[] choices = new CallChoice[0];
        [SerializeField] private string missedRuleId;
        [SerializeField] private int ringJitterMinutes;
        [SerializeField] private int ringTimeoutMinutes;
        [SerializeField] private string objectiveId;
        [SerializeField] private string[] requiredFlagIds = new string[0];
        [SerializeField] private string[] requiredAnyFlagIds = new string[0];
        [SerializeField] private string[] excludedFlagIds = new string[0];

        public string Id => id;

        public int Day => day;

        public int RingHour => ringHour;

        public int RingMinute => ringMinute;

        public string CallerName => callerName;

        public string CallerRole => callerRole;

        public string OpeningLine => openingLine;

        public string[] DialogLines => dialogLines;

        public CallChoice[] Choices => choices;

        public string MissedRuleId => missedRuleId;

        public int RingJitterMinutes => ringJitterMinutes;

        public string ObjectiveId => string.IsNullOrEmpty(objectiveId) ? id : objectiveId;

        public int RingTimeoutMinutes => ringTimeoutMinutes;

        public bool TryGetChoice(string choiceId, out CallChoice choice)
        {
            if (choices != null)
            {
                for (var i = 0; i < choices.Length; i++)
                {
                    if (choices[i] != null && choices[i].id == choiceId)
                    {
                        choice = choices[i];
                        return true;
                    }
                }
            }

            choice = null;
            return false;
        }

        public void Configure(
            string callId,
            int callDay,
            int hour,
            int minute,
            string name,
            string role,
            string opening,
            string[] lines,
            CallChoice[] callChoices,
            string missedRule,
            int jitterMinutes = 0,
            int timeoutMinutes = 0,
            string callObjectiveId = null,
            string[] requiredFlags = null,
            string[] requiredAnyFlags = null,
            string[] excludedFlags = null)
        {
            id = callId;
            day = callDay;
            ringHour = hour;
            ringMinute = minute;
            callerName = name;
            callerRole = role;
            openingLine = opening;
            dialogLines = lines ?? new string[0];
            choices = callChoices ?? new CallChoice[0];
            missedRuleId = missedRule;
            ringJitterMinutes = Mathf.Max(0, jitterMinutes);
            ringTimeoutMinutes = Mathf.Max(0, timeoutMinutes);
            objectiveId = callObjectiveId;
            requiredFlagIds = requiredFlags ?? new string[0];
            requiredAnyFlagIds = requiredAnyFlags ?? new string[0];
            excludedFlagIds = excludedFlags ?? new string[0];
        }

        public bool IsAvailable(GameState state)
        {
            if (state == null)
            {
                throw new System.ArgumentNullException(nameof(state));
            }

            for (var i = 0; requiredFlagIds != null && i < requiredFlagIds.Length; i++)
            {
                if (!state.HasFlag(requiredFlagIds[i]))
                {
                    return false;
                }
            }

            if (requiredAnyFlagIds != null && requiredAnyFlagIds.Length > 0)
            {
                var hasRequiredFlag = false;
                for (var i = 0; i < requiredAnyFlagIds.Length; i++)
                {
                    if (state.HasFlag(requiredAnyFlagIds[i]))
                    {
                        hasRequiredFlag = true;
                        break;
                    }
                }

                if (!hasRequiredFlag)
                {
                    return false;
                }
            }

            for (var i = 0; excludedFlagIds != null && i < excludedFlagIds.Length; i++)
            {
                if (state.HasFlag(excludedFlagIds[i]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}

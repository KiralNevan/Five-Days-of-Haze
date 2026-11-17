using System;
using UnityEngine;

namespace FiveDaysOfHaze.Gameplay
{
    [Serializable]
    public sealed class ObjectiveDefinition
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField] private ObjectiveKind kind;
        [SerializeField] private string targetId;
        [SerializeField] private long targetAmount;
        [SerializeField] private int targetCount = 1;
        [SerializeField] private bool optional;
        [SerializeField] private bool hidden;
        [SerializeField] private string missedRuleId;
        [SerializeField] private int scheduledMinute;
        [SerializeField] private int order;

        public string Id => id;

        public string Title => title;

        public ObjectiveKind Kind => kind;

        public string TargetId => targetId;

        public long TargetAmount => targetAmount;

        public int TargetCount => targetCount;

        public bool Optional => optional;

        public bool Hidden => hidden;

        public string MissedRuleId => missedRuleId;

        public int ScheduledMinute => scheduledMinute;

        public int Order => order;

        public void Configure(
            string objectiveId,
            string objectiveTitle,
            ObjectiveKind objectiveKind,
            string target,
            long amount,
            int count,
            bool isOptional,
            bool isHidden,
            string missedRule,
            int minuteOfDay = 0,
            int sequence = 0)
        {
            id = objectiveId;
            title = objectiveTitle;
            kind = objectiveKind;
            targetId = target;
            targetAmount = amount;
            targetCount = Math.Max(1, count);
            optional = isOptional;
            hidden = isHidden;
            missedRuleId = missedRule;
            scheduledMinute = minuteOfDay;
            order = sequence;
        }
    }
}

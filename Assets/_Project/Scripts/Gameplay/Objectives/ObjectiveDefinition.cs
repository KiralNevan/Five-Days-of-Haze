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

        public string Id => id;

        public string Title => title;

        public ObjectiveKind Kind => kind;

        public string TargetId => targetId;

        public long TargetAmount => targetAmount;

        public int TargetCount => targetCount;

        public bool Optional => optional;

        public bool Hidden => hidden;

        public string MissedRuleId => missedRuleId;

        public void Configure(
            string objectiveId,
            string objectiveTitle,
            ObjectiveKind objectiveKind,
            string target,
            long amount,
            int count,
            bool isOptional,
            bool isHidden,
            string missedRule)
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
        }
    }
}

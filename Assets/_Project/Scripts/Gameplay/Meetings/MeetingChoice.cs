using System;
using UnityEngine;

namespace FiveDaysOfHaze.Gameplay
{
    [Serializable]
    public sealed class MeetingChoice
    {
        [SerializeField] private string id;
        [SerializeField] private string label;
        [SerializeField] private string detail;
        [SerializeField] private string ruleId;
        [SerializeField] private string responseText;
        [SerializeField] private string flagId;

        public string Id => id;

        public string Label => label;

        public string Detail => detail;

        public string RuleId => ruleId;

        public string ResponseText => responseText;

        public string FlagId => flagId;

        public MeetingChoice()
        {
        }

        public MeetingChoice(
            string choiceId,
            string choiceLabel,
            string choiceDetail,
            string choiceRuleId,
            string response,
            string choiceFlagId)
        {
            id = choiceId;
            label = choiceLabel;
            detail = choiceDetail;
            ruleId = choiceRuleId;
            responseText = response;
            flagId = choiceFlagId;
        }

        public void Configure(
            string choiceId,
            string choiceLabel,
            string choiceDetail,
            string choiceRuleId,
            string response,
            string choiceFlagId)
        {
            id = choiceId;
            label = choiceLabel;
            detail = choiceDetail;
            ruleId = choiceRuleId;
            responseText = response;
            flagId = choiceFlagId;
        }
    }
}

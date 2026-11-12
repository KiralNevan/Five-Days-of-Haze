using System;

namespace FiveDaysOfHaze.Phone
{
    [Serializable]
    public sealed class CallChoice
    {
        public string id;
        public string label;
        public string ruleId;
        public string responseText;
        public string flagId;

        public CallChoice()
        {
        }

        public CallChoice(string choiceId, string choiceLabel, string choiceRuleId, string response, string choiceFlagId)
        {
            id = choiceId;
            label = choiceLabel;
            ruleId = choiceRuleId;
            responseText = response;
            flagId = choiceFlagId;
        }
    }
}

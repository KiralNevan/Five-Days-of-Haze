namespace FiveDaysOfHaze.Phone
{
    public readonly struct CallResult
    {
        public readonly string CallId;
        public readonly string ChoiceId;
        public readonly string RuleId;
        public readonly bool RuleApplied;

        public CallResult(string callId, string choiceId, string ruleId, bool ruleApplied)
        {
            CallId = callId;
            ChoiceId = choiceId;
            RuleId = ruleId;
            RuleApplied = ruleApplied;
        }
    }
}

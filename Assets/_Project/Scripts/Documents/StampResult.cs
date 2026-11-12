namespace FiveDaysOfHaze.Documents
{
    public readonly struct StampResult
    {
        public readonly string DocumentId;
        public readonly bool Approved;
        public readonly string RuleId;
        public readonly bool RuleApplied;

        public StampResult(string documentId, bool approved, string ruleId, bool ruleApplied)
        {
            DocumentId = documentId;
            Approved = approved;
            RuleId = ruleId;
            RuleApplied = ruleApplied;
        }
    }
}

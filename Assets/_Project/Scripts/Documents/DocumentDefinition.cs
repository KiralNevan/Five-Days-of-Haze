using UnityEngine;

namespace FiveDaysOfHaze.Documents
{
    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Document", fileName = "SO_Document")]
    public sealed class DocumentDefinition : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField] private DocumentType type;
        [SerializeField, TextArea(4, 20)] private string bodyText;
        [SerializeField] private int amountRupiah;
        [SerializeField] private string approveRuleId;
        [SerializeField] private string rejectRuleId;
        [SerializeField] private string approveFlagId;
        [SerializeField] private string rejectFlagId;
        [SerializeField] private string consequenceOnApprove;
        [SerializeField] private string consequenceOnReject;
        [SerializeField] private int availableMinute;

        public string Id => id;

        public string Title => title;

        public DocumentType Type => type;

        public string BodyText => bodyText;

        public int AmountRupiah => amountRupiah;

        public string ApproveRuleId => approveRuleId;

        public string RejectRuleId => rejectRuleId;

        public string FlagIdFor(bool approved)
        {
            return approved ? approveFlagId : rejectFlagId;
        }

        public string ConsequenceOnApprove => consequenceOnApprove;

        public string ConsequenceOnReject => consequenceOnReject;

        public int AvailableMinute => availableMinute;

        public string ApproveFlagId => approveFlagId;

        public string RejectFlagId => rejectFlagId;

        public bool HasRule(bool approved)
        {
            return !string.IsNullOrEmpty(RuleIdFor(approved));
        }

        public string RuleIdFor(bool approved)
        {
            return approved ? approveRuleId : rejectRuleId;
        }

        public void Configure(
            string documentId,
            string documentTitle,
            DocumentType documentType,
            string body,
            int amount,
            string approveRule,
            string rejectRule,
            string consequenceApprove,
            string consequenceReject,
            int minuteOfDay = 0,
            string flagOnApprove = null,
            string flagOnReject = null)
        {
            id = documentId;
            title = documentTitle;
            type = documentType;
            bodyText = body;
            amountRupiah = amount;
            approveRuleId = approveRule;
            rejectRuleId = rejectRule;
            consequenceOnApprove = consequenceApprove;
            consequenceOnReject = consequenceReject;
            availableMinute = minuteOfDay;
            approveFlagId = flagOnApprove ?? string.Empty;
            rejectFlagId = flagOnReject ?? string.Empty;
        }
    }
}

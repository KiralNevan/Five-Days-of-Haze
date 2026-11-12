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
        [SerializeField] private string consequenceOnApprove;
        [SerializeField] private string consequenceOnReject;

        public string Id => id;

        public string Title => title;

        public DocumentType Type => type;

        public string BodyText => bodyText;

        public int AmountRupiah => amountRupiah;

        public string ApproveRuleId => approveRuleId;

        public string RejectRuleId => rejectRuleId;

        public string ConsequenceOnApprove => consequenceOnApprove;

        public string ConsequenceOnReject => consequenceOnReject;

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
            string consequenceReject)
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
        }
    }
}

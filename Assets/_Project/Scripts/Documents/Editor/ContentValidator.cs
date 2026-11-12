using System.Collections.Generic;
using FiveDaysOfHaze.Meters;
using FiveDaysOfHaze.Phone;
using UnityEditor;

namespace FiveDaysOfHaze.Documents.Editor
{
    public enum ContentIssueSeverity
    {
        Warning,
        Error
    }

    public sealed class ContentIssue
    {
        public ContentIssue(ContentIssueSeverity severity, string assetPath, string message)
        {
            Severity = severity;
            AssetPath = assetPath;
            Message = message;
        }

        public ContentIssueSeverity Severity { get; }

        public string AssetPath { get; }

        public string Message { get; }
    }

    public static class ContentValidator
    {
        public const string DocumentSearchFolder = "Assets/_Project/Data/Documents";
        public const string CallSearchFolder = "Assets/_Project/Data/Calls";
        public const string MeterCatalogPath = "Assets/_Project/Data/Config/MeterConfig.asset";

        public static IReadOnlyList<ContentIssue> Validate(IMeterRuleSource rules)
        {
            var documents = LoadAll<DocumentDefinition>(DocumentSearchFolder);
            var calls = LoadAll<PhoneCallDefinition>(CallSearchFolder);
            return Validate(documents, calls, rules);
        }

        public static IReadOnlyList<ContentIssue> Validate(
            IEnumerable<DocumentDefinition> documents,
            IEnumerable<PhoneCallDefinition> calls,
            IMeterRuleSource rules)
        {
            var issues = new List<ContentIssue>();
            var ids = new Dictionary<string, string>();

            if (documents != null)
            {
                foreach (var document in documents)
                {
                    if (document == null)
                    {
                        continue;
                    }

                    var path = AssetDatabase.GetAssetPath(document);
                    ValidateId(issues, ids, path, document.Id);

                    if (string.IsNullOrEmpty(document.Title))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Title is empty."));
                    }

                    ValidateRule(issues, rules, path, document.ApproveRuleId, "approveRuleId");
                    ValidateRule(issues, rules, path, document.RejectRuleId, "rejectRuleId");
                }
            }

            if (calls != null)
            {
                foreach (var call in calls)
                {
                    if (call == null)
                    {
                        continue;
                    }

                    var path = AssetDatabase.GetAssetPath(call);
                    ValidateId(issues, ids, path, call.Id);

                    if (call.Day < 1 || call.Day > 5)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Day " + call.Day + " is outside 1-5."));
                    }

                    if (call.RingHour < 9 || call.RingHour > 17)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "ringHour " + call.RingHour + " is outside 9-17."));
                    }

                    ValidateRule(issues, rules, path, call.MissedRuleId, "missedRuleId");

                    if (call.Choices == null || call.Choices.Length == 0)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Call has no choices."));
                        continue;
                    }

                    foreach (var choice in call.Choices)
                    {
                        if (choice == null)
                        {
                            continue;
                        }

                        if (string.IsNullOrEmpty(choice.id))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Choice id is empty."));
                        }

                        ValidateRule(issues, rules, path, choice.ruleId, "choice '" + choice.id + "' ruleId");
                    }
                }
            }

            return issues;
        }

        public static IMeterRuleSource LoadDefaultRules()
        {
            return AssetDatabase.LoadAssetAtPath<MeterRuleCatalog>(MeterCatalogPath);
        }

        private static List<T> LoadAll<T>(string folder) where T : UnityEngine.Object
        {
            var results = new List<T>();
            var guids = AssetDatabase.FindAssets("t:" + typeof(T).Name, new[] { folder });

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset != null)
                {
                    results.Add(asset);
                }
            }

            return results;
        }

        private static void ValidateId(List<ContentIssue> issues, Dictionary<string, string> ids, string path, string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Id is empty."));
                return;
            }

            if (ids.TryGetValue(id, out var existing))
            {
                issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Duplicate id '" + id + "' also used by " + existing + "."));
                return;
            }

            ids.Add(id, path);
        }

        private static void ValidateRule(
            List<ContentIssue> issues,
            IMeterRuleSource rules,
            string path,
            string ruleId,
            string label)
        {
            if (string.IsNullOrEmpty(ruleId))
            {
                issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, label + " is empty."));
                return;
            }

            if (rules == null)
            {
                issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Meter catalog is missing; cannot resolve " + label + " '" + ruleId + "'."));
                return;
            }

            if (!rules.TryGet(ruleId, out _))
            {
                issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, label + " '" + ruleId + "' is not defined in MeterConfig."));
            }
        }
    }
}

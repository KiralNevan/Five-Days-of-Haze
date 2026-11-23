using System;
using System.Collections.Generic;
using FiveDaysOfHaze.Gameplay;
using FiveDaysOfHaze.Investigation;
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
        public const string DaySearchFolder = "Assets/_Project/Data/Days";
        public const string InvestigationSearchFolder = "Assets/_Project/Data/Investigations";
        public const string EndingSearchFolder = "Assets/_Project/Data/Endings";
        public const string MeterCatalogPath = "Assets/_Project/Data/Config/MeterConfig.asset";

        private const int DayStartMinute = 540;
        private const int DayEndMinute = 1020;

        public static IReadOnlyList<ContentIssue> Validate(IMeterRuleSource rules)
        {
            var documents = LoadAll<DocumentDefinition>(DocumentSearchFolder);
            var calls = LoadAll<PhoneCallDefinition>(CallSearchFolder);
            var days = LoadAll<DayConfig>(DaySearchFolder);
            var investigations = LoadAll<InvestigationDefinition>(InvestigationSearchFolder);
            var endings = LoadAll<EndingDefinition>(EndingSearchFolder);
            var issues = new List<ContentIssue>(Validate(documents, calls, rules, days, investigations, endings));
            issues.AddRange(ValidateNoSoftLocks(days, endings, investigations));
            return issues;
        }

        public static IReadOnlyList<ContentIssue> Validate(
            IEnumerable<DocumentDefinition> documents,
            IEnumerable<PhoneCallDefinition> calls,
            IMeterRuleSource rules)
        {
            return Validate(documents, calls, rules, null, null, null);
        }

        public static IReadOnlyList<ContentIssue> Validate(
            IEnumerable<DocumentDefinition> documents,
            IEnumerable<PhoneCallDefinition> calls,
            IMeterRuleSource rules,
            IEnumerable<DayConfig> days,
            IEnumerable<InvestigationDefinition> investigations = null,
            IEnumerable<EndingDefinition> endings = null)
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

            ValidateDays(issues, ids, days, rules);
            ValidateInvestigations(issues, ids, investigations);
            ValidateEndings(issues, endings);

            return issues;
        }

        public static IReadOnlyList<ContentIssue> ValidateNoSoftLocks(
            IEnumerable<DayConfig> days,
            IEnumerable<EndingDefinition> endings = null,
            IEnumerable<InvestigationDefinition> investigations = null)
        {
            var issues = new List<ContentIssue>();
            var daysByNumber = new Dictionary<int, DayConfig>();

            if (days != null)
            {
                foreach (var day in days)
                {
                    if (day == null)
                    {
                        continue;
                    }

                    var path = AssetDatabase.GetAssetPath(day);
                    if (!daysByNumber.ContainsKey(day.Day))
                    {
                        daysByNumber.Add(day.Day, day);
                    }

                    ValidateDayReachability(issues, day, path);
                }
            }

            for (var d = 1; d <= 5; d++)
            {
                if (!daysByNumber.ContainsKey(d))
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, DaySearchFolder, "Missing DayConfig for day " + d + "."));
                }
            }

            if (endings != null)
            {
                ValidateEndings(issues, endings);
            }

            if (investigations != null)
            {
                ValidateInvestigationReachability(issues, investigations);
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
            if (!AssetDatabase.IsValidFolder(folder))
            {
                return results;
            }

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

        private static void ValidateDays(
            List<ContentIssue> issues,
            Dictionary<string, string> ids,
            IEnumerable<DayConfig> days,
            IMeterRuleSource rules)
        {
            if (days == null)
            {
                return;
            }

            var seenDays = new Dictionary<int, string>();
            foreach (var day in days)
            {
                if (day == null)
                {
                    continue;
                }

                var path = AssetDatabase.GetAssetPath(day);
                if (day.Day < 1 || day.Day > 5)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Day " + day.Day + " is outside 1-5."));
                }
                else if (seenDays.TryGetValue(day.Day, out var existingDay))
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Duplicate day " + day.Day + " also defined by " + existingDay + "."));
                }
                else
                {
                    seenDays.Add(day.Day, path);
                }

                if (string.IsNullOrEmpty(day.Subtitle))
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Subtitle is empty."));
                }

                if (day.ReportOpenMinute < DayStartMinute || day.ReportOpenMinute > DayEndMinute)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "reportOpenMinute " + day.ReportOpenMinute + " is outside " + DayStartMinute + "-" + DayEndMinute + "."));
                }

                if (day.Meeting == null)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Day has no meeting."));
                }

                if (day.Documents != null && day.Documents.Count < 3)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Day has fewer than 3 documents."));
                }

                if (day.Calls != null && day.Calls.Count < 2)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Day has fewer than 2 calls."));
                }

                var objectives = day.Objectives;
                if (objectives == null)
                {
                    continue;
                }

                for (var i = 0; i < objectives.Count; i++)
                {
                    var objective = objectives[i];
                    if (objective == null)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Objective entry " + i + " is null."));
                        continue;
                    }

                    ValidateId(issues, ids, path, objective.Id);

                    if (string.IsNullOrEmpty(objective.Title))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' has an empty title."));
                    }

                    if (objective.TargetAmount < 0L)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' has a negative targetAmount."));
                    }

                    if (objective.ScheduledMinute != 0
                        && (objective.ScheduledMinute < DayStartMinute || objective.ScheduledMinute > DayEndMinute))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' scheduledMinute " + objective.ScheduledMinute + " is outside " + DayStartMinute + "-" + DayEndMinute + "."));
                    }

                    if ((objective.Kind == ObjectiveKind.DocumentOpened || objective.Kind == ObjectiveKind.DocumentApproved)
                        && string.IsNullOrEmpty(objective.TargetId))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' needs a targetId for kind " + objective.Kind + "."));
                    }

                    ValidateRule(issues, rules, path, objective.MissedRuleId, "objective '" + objective.Id + "' missedRuleId");
                }
            }
        }

        private static void ValidateInvestigations(
            List<ContentIssue> issues,
            Dictionary<string, string> ids,
            IEnumerable<InvestigationDefinition> investigations)
        {
            if (investigations == null)
            {
                return;
            }

            foreach (var investigation in investigations)
            {
                if (investigation == null)
                {
                    continue;
                }

                var path = AssetDatabase.GetAssetPath(investigation);
                ValidateId(issues, ids, path, investigation.DefinitionId);

                if (investigation.SuspicionThreshold <= 0f || investigation.SuspicionThreshold > 100f)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "suspicionThreshold must be within 1-100."));
                }

                if (investigation.FirstTriggerDay < 1 || investigation.FirstTriggerDay > 5
                    || investigation.LastTriggerDay < investigation.FirstTriggerDay || investigation.LastTriggerDay > 5)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Trigger days must be ordered within 1-5."));
                }

                var questions = investigation.Questions;
                if (questions == null || questions.Length != 4)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Investigation should have 4 questions."));
                }

                if (questions == null)
                {
                    continue;
                }

                var questionIds = new HashSet<string>();
                for (var i = 0; i < questions.Length; i++)
                {
                    var question = questions[i];
                    if (question == null)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Question entry " + i + " is null."));
                        continue;
                    }

                    if (string.IsNullOrEmpty(question.Id))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Question entry " + i + " has an empty id."));
                    }
                    else if (!questionIds.Add(question.Id))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Duplicate question id '" + question.Id + "'."));
                    }

                    var answers = question.Answers;
                    if (answers == null || answers.Length != 3)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Question '" + question.Id + "' should have 3 answers."));
                    }

                    if (answers == null)
                    {
                        continue;
                    }

                    var answerIds = new HashSet<string>();
                    for (var j = 0; j < answers.Length; j++)
                    {
                        var answer = answers[j];
                        if (answer == null)
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Warning, path, "Answer entry " + j + " in question '" + question.Id + "' is null."));
                            continue;
                        }

                        if (string.IsNullOrEmpty(answer.Id))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Answer entry " + j + " in question '" + question.Id + "' has an empty id."));
                        }
                        else if (!answerIds.Add(answer.Id))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Duplicate answer id '" + answer.Id + "' in question '" + question.Id + "'."));
                        }
                    }
                }
            }
        }

        private static void ValidateDayReachability(List<ContentIssue> issues, DayConfig day, string path)
        {
            if (day.ReportOpenMinute < DayStartMinute || day.ReportOpenMinute >= DayEndMinute)
            {
                issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "reportOpenMinute " + day.ReportOpenMinute + " leaves no submission window before 17:00."));
            }

            var docIds = new HashSet<string>(StringComparer.Ordinal);
            var validDocCount = 0;
            if (day.Documents != null)
            {
                for (var i = 0; i < day.Documents.Count; i++)
                {
                    var doc = day.Documents[i];
                    if (doc == null)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Day " + day.Day + " contains a null DocumentDefinition entry."));
                        continue;
                    }

                    validDocCount++;
                    if (!string.IsNullOrEmpty(doc.Id))
                    {
                        docIds.Add(doc.Id);
                    }

                    if (doc.AvailableMinute != 0 && (doc.AvailableMinute < DayStartMinute || doc.AvailableMinute >= DayEndMinute))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Document '" + doc.Id + "' availableMinute " + doc.AvailableMinute + " is unreachable inside 09:00-17:00."));
                    }
                }
            }

            var callIds = new HashSet<string>(StringComparer.Ordinal);
            if (day.Calls != null)
            {
                for (var i = 0; i < day.Calls.Count; i++)
                {
                    var call = day.Calls[i];
                    if (call == null)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Day " + day.Day + " contains a null PhoneCallDefinition entry."));
                        continue;
                    }

                    if (call.Day != day.Day)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Call '" + call.Id + "' day " + call.Day + " mismatches DayConfig day " + day.Day + "."));
                    }

                    var ringMinute = call.RingHour * 60 + call.RingMinute;
                    if (ringMinute < DayStartMinute || ringMinute >= DayEndMinute)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Call '" + call.Id + "' ring time is outside 09:00-16:59."));
                    }

                    if (call.Choices == null || call.Choices.Length == 0)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Call '" + call.Id + "' has no choices."));
                    }

                    if (!string.IsNullOrEmpty(call.Id))
                    {
                        callIds.Add(call.Id);
                    }
                }
            }

            if (day.Meeting != null)
            {
                if (day.Meeting.StartMinute < DayStartMinute || day.Meeting.StartMinute >= DayEndMinute)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Meeting '" + day.Meeting.Id + "' startMinute is outside 09:00-16:59."));
                }

                if (day.Meeting.Choices == null || day.Meeting.Choices.Length == 0)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Meeting '" + day.Meeting.Id + "' has no choices."));
                }
            }

            var objectives = day.Objectives;
            if (objectives == null)
            {
                return;
            }

            for (var i = 0; i < objectives.Count; i++)
            {
                var objective = objectives[i];
                if (objective == null)
                {
                    continue;
                }

                switch (objective.Kind)
                {
                    case ObjectiveKind.DocumentOpened:
                    case ObjectiveKind.DocumentApproved:
                        if (!docIds.Contains(objective.TargetId))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' targets missing document '" + objective.TargetId + "' in DayConfig."));
                        }
                        break;

                    case ObjectiveKind.DocumentCount:
                        if (validDocCount < objective.TargetCount)
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' requires " + objective.TargetCount + " documents, but DayConfig only has " + validDocCount + "."));
                        }
                        break;

                    case ObjectiveKind.CallResolved:
                        if (!callIds.Contains(objective.TargetId))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' targets missing call '" + objective.TargetId + "' in DayConfig."));
                        }
                        break;

                    case ObjectiveKind.MeetingResolved:
                        if (day.Meeting == null || (!string.IsNullOrEmpty(objective.TargetId) && !string.Equals(day.Meeting.Id, objective.TargetId, StringComparison.Ordinal)))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Objective '" + objective.Id + "' targets missing or mismatched meeting '" + objective.TargetId + "'."));
                        }
                        break;
                }
            }
        }

        private static void ValidateEndings(List<ContentIssue> issues, IEnumerable<EndingDefinition> endings)
        {
            if (endings == null)
            {
                return;
            }

            var seen = new Dictionary<EndingKind, string>();
            foreach (var ending in endings)
            {
                if (ending == null)
                {
                    continue;
                }

                var path = AssetDatabase.GetAssetPath(ending);
                if (string.IsNullOrEmpty(ending.Title))
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Ending '" + ending.Kind + "' has an empty title."));
                }

                if (string.IsNullOrEmpty(ending.Description))
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Ending '" + ending.Kind + "' has an empty description."));
                }

                if (seen.TryGetValue(ending.Kind, out var existing))
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Duplicate ending kind '" + ending.Kind + "' also defined by " + existing + "."));
                }
                else
                {
                    seen.Add(ending.Kind, path);
                }
            }

            var allKinds = (EndingKind[])Enum.GetValues(typeof(EndingKind));
            for (var i = 0; i < allKinds.Length; i++)
            {
                if (!seen.ContainsKey(allKinds[i]))
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, EndingSearchFolder, "Missing EndingDefinition asset for EndingKind." + allKinds[i] + "."));
                }
            }
        }

        private static void ValidateInvestigationReachability(List<ContentIssue> issues, IEnumerable<InvestigationDefinition> investigations)
        {
            foreach (var investigation in investigations)
            {
                if (investigation == null)
                {
                    continue;
                }

                var path = AssetDatabase.GetAssetPath(investigation);
                var questions = investigation.Questions;
                if (questions == null || questions.Length == 0)
                {
                    issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Investigation has no questions."));
                    continue;
                }

                for (var i = 0; i < questions.Length; i++)
                {
                    var question = questions[i];
                    if (question == null)
                    {
                        continue;
                    }

                    if (string.IsNullOrEmpty(question.Text))
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Question '" + question.Id + "' has empty text."));
                    }

                    var answers = question.Answers;
                    if (answers == null || answers.Length == 0)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Question '" + question.Id + "' has no answers."));
                        continue;
                    }

                    var hasNonFatalAnswer = false;
                    for (var j = 0; j < answers.Length; j++)
                    {
                        var answer = answers[j];
                        if (answer == null)
                        {
                            continue;
                        }

                        if (!answer.ArrestsPlayer)
                        {
                            hasNonFatalAnswer = true;
                        }

                        if (string.IsNullOrEmpty(answer.Text))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Answer '" + answer.Id + "' in question '" + question.Id + "' has empty text."));
                        }

                        if (string.IsNullOrEmpty(answer.ReactionText))
                        {
                            issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Answer '" + answer.Id + "' in question '" + question.Id + "' has empty reactionText."));
                        }
                    }

                    if (!hasNonFatalAnswer)
                    {
                        issues.Add(new ContentIssue(ContentIssueSeverity.Error, path, "Question '" + question.Id + "' has no survivable non-arrest answer."));
                    }
                }
            }
        }
    }
}

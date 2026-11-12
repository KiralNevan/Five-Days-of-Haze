using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace FiveDaysOfHaze.Documents.Editor
{
    public static class ContentValidatorWindow
    {
        [MenuItem("Tools/Five Days of Haze/Validate Content")]
        public static void ValidateContent()
        {
            var rules = ContentValidator.LoadDefaultRules();
            var issues = ContentValidator.Validate(rules);

            var errors = 0;
            var warnings = 0;
            var offenders = new List<UnityEngine.Object>();
            var report = new StringBuilder();

            foreach (var issue in issues)
            {
                if (issue.Severity == ContentIssueSeverity.Error)
                {
                    errors++;
                }
                else
                {
                    warnings++;
                }

                report.AppendLine("[" + issue.Severity + "] " + issue.AssetPath + ": " + issue.Message);

                if (string.IsNullOrEmpty(issue.AssetPath))
                {
                    continue;
                }

                var asset = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(issue.AssetPath);
                if (asset != null && !offenders.Contains(asset))
                {
                    offenders.Add(asset);
                }
            }

            var summary = "Content validation: " + errors + " errors, " + warnings + " warnings";

            if (errors == 0)
            {
                Debug.Log(summary + (warnings > 0 ? "\n" + report : string.Empty));
            }
            else
            {
                Debug.LogError(summary + "\n" + report);
            }

            Selection.objects = offenders.ToArray();
        }
    }
}

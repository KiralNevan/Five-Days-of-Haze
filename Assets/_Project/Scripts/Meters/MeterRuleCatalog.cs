using System.Collections.Generic;
using UnityEngine;

namespace FiveDaysOfHaze.Meters
{
    public interface IMeterRuleSource
    {
        bool TryGet(string ruleId, out MeterRule rule);
    }

    [CreateAssetMenu(menuName = "FiveDaysOfHaze/Meter Rule Catalog", fileName = "MeterConfig")]
    public sealed class MeterRuleCatalog : ScriptableObject, IMeterRuleSource
    {
        [SerializeField] private List<MeterRule> rules = new List<MeterRule>();

        private Dictionary<string, MeterRule> _lookup;

        public IReadOnlyList<MeterRule> Rules => rules;

        public bool TryGet(string ruleId, out MeterRule rule)
        {
            if (string.IsNullOrEmpty(ruleId))
            {
                rule = default;
                return false;
            }

            EnsureLookup();
            return _lookup.TryGetValue(ruleId, out rule);
        }

        public void SetRules(IEnumerable<MeterRule> newRules)
        {
            rules.Clear();
            if (newRules != null)
            {
                rules.AddRange(newRules);
            }

            _lookup = null;
        }

        private void OnEnable()
        {
            _lookup = null;
        }

        private void EnsureLookup()
        {
            if (_lookup != null)
            {
                return;
            }

            _lookup = new Dictionary<string, MeterRule>(rules.Count);
            foreach (var rule in rules)
            {
                if (!string.IsNullOrEmpty(rule.id))
                {
                    _lookup[rule.id] = rule;
                }
            }
        }
    }
}

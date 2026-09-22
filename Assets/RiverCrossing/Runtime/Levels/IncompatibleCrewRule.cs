using System;
using System.Collections.Generic;

namespace RiverCrossing.Levels
{
    /// <summary>Boat-only passenger conflicts. Sharing a bank remains allowed.</summary>
    [Serializable]
    public sealed class IncompatibleCrewRule
    {
        public string firstId, secondId;

        public static string Restriction(IncompatibleCrewRule[] rules, IEnumerable<string> crew)
        {
            if (rules == null || rules.Length == 0) return null;
            var aboard = new HashSet<string>(crew);
            foreach (var rule in rules)
                if (rule != null && aboard.Contains(rule.firstId) && aboard.Contains(rule.secondId))
                    return rule.firstId + " and " + rule.secondId + " cannot travel together. Unload one before GO.";
            return null;
        }
    }
}

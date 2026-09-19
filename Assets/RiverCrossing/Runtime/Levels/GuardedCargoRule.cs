using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class GuardedCargoRule
    {
        public string cargoId, ownerId;
        public string[] thiefIds;
        public static string Failure(GuardedCargoRule[] rules, IEnumerable<string> occupants)
        {
            if(rules==null||rules.Length==0)return null;
            var present=new HashSet<string>(occupants);
            foreach(var rule in rules)
            {
                if(!present.Contains(rule.cargoId)||present.Contains(rule.ownerId))continue;
                foreach(var thief in rule.thiefIds)
                    if(present.Contains(thief))return thief+" stole "+rule.cargoId+" while "+rule.ownerId+" was absent.";
            }
            return null;
        }
    }
}

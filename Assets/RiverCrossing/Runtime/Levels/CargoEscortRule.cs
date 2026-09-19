using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class CargoEscortRule
    {
        public string cargoId;
        public string[] escortIds;
        public string explanation;
        public bool IsSafe(IEnumerable<string> crew)
        {
            var present=new HashSet<string>(crew);
            if(!present.Contains(cargoId))return true;
            if(escortIds!=null)foreach(var id in escortIds)if(present.Contains(id))return true;
            return false;
        }
        public static string Restriction(CargoEscortRule[] rules,IEnumerable<string> crew)
        {
            if(rules!=null)foreach(var rule in rules)if(rule!=null&&!rule.IsSafe(crew))return string.IsNullOrEmpty(rule.explanation)?"This cargo needs an escort.":rule.explanation;
            return null;
        }
    }
}

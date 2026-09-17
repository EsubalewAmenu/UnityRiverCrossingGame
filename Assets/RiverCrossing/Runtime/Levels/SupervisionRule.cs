using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class SupervisionRule
    {
        public string supervisorId, subjectId;
        public string[] protectedIds;
        public string failureExplanation;
        public bool checkBoat;
        public bool IsSafe(IEnumerable<string> people)
        {
            var present=new HashSet<string>(people);
            if(!present.Contains(subjectId)||present.Contains(supervisorId))return true;
            foreach(string id in protectedIds)if(present.Contains(id))return false;
            return true;
        }
    }
}

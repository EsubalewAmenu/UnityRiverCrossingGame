using System;
using System.Collections.Generic;

namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class ClanFeudRule
    {
        public string mediatorId;
        public string[] clanA, clanB, clanC;
        public bool Active => !string.IsNullOrEmpty(mediatorId) && clanA != null && clanA.Length > 0
            && clanB != null && clanB.Length > 0 && clanC != null && clanC.Length > 0;

        // Shared by live bank validation and the hint search. Absent targets cannot be attacked.
        public string Failure(IEnumerable<string> occupants)
        {
            if (!Active) return null;
            var present = new HashSet<string>(occupants);
            if (present.Contains(mediatorId)) return null;
            int Count(string[] clan) { int n = 0; foreach (string id in clan) if (present.Contains(id)) n++; return n; }
            int a = Count(clanA), b = Count(clanB), c = Count(clanC);
            if (b > 0 && a > b) return "Clan A outnumbers Clan B without the Mediator.";
            if (c > 0 && b > c) return "Clan B outnumbers Clan C without the Mediator.";
            if (a > 0 && c > a) return "Clan C outnumbers Clan A without the Mediator.";
            return null;
        }
    }
}

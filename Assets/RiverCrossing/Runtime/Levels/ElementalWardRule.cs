using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class ElementalWardRule
    {
        public string summonerId,totemId;
        public string[] elementalIds;
        public bool Active=>!string.IsNullOrEmpty(summonerId)&&!string.IsNullOrEmpty(totemId)&&elementalIds!=null&&elementalIds.Length==3;
        public string CrewRestriction(IEnumerable<string> crew)
        {
            var present=new HashSet<string>(crew);int n=0;foreach(var id in elementalIds)if(present.Contains(id))n++;
            return n>1?"Only one elemental fits. The separate slot is for the totem.":null;
        }
        public string Failure(IEnumerable<string> occupants)
        {
            var present=new HashSet<string>(occupants);
            if(present.Contains(summonerId)||present.Contains(totemId))return null;
            bool fire=present.Contains(elementalIds[0]),water=present.Contains(elementalIds[1]),air=present.Contains(elementalIds[2]);
            if(fire&&water)return "Fire and Water extinguished each other without protection.";
            if(fire&&air)return "Air and Fire created a firestorm without protection.";
            if(water&&air)return "Air and Water created a hurricane without protection.";
            return null;
        }
    }
}

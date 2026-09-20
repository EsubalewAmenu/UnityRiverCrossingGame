using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable] public sealed class HungryCrewRule
    {
        public string captainId;
        public string[] sailorIds,caskIds;
        public bool Active=>!string.IsNullOrEmpty(captainId)&&sailorIds!=null&&sailorIds.Length>0&&caskIds!=null&&caskIds.Length>0;
        public string Failure(IEnumerable<string> occupants)
        {
            if(!Active)return null;var present=new HashSet<string>(occupants);int sailors=0,casks=0;
            foreach(string id in sailorIds)if(present.Contains(id))sailors++;
            foreach(string id in caskIds)if(present.Contains(id))casks++;
            if(sailors==0||casks==0)return null;
            if(casks>sailors)return "Rum casks outnumber sailors, so the crew drinks the rum.";
            if(sailors==1&&!present.Contains(captainId))return "Only the Captain can be trusted alone with rum.";
            return null;
        }
    }
}

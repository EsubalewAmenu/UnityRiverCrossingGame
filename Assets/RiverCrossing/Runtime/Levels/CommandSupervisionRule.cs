using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class CommandSupervisionRule
    {
        public string commanderId, radioId;
        public string[] soldierIds;
        public bool Active=>!string.IsNullOrEmpty(commanderId)&&!string.IsNullOrEmpty(radioId)&&soldierIds!=null&&soldierIds.Length>0;
        public string Failure(IEnumerable<string> occupants)
        {
            if(!Active)return null;
            var present=new HashSet<string>(occupants);
            if(present.Contains(commanderId)||present.Contains(radioId))return null;
            int soldiers=0;foreach(var id in soldierIds)if(present.Contains(id))soldiers++;
            return soldiers>1?"Two or more soldiers were left without the General or Command Radio.":null;
        }
    }
}

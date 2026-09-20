using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable] public sealed class CourtRule
    {
        public string king,queen,knight,jester;
        public bool Active=>!string.IsNullOrEmpty(king)&&!string.IsNullOrEmpty(queen)&&!string.IsNullOrEmpty(knight)&&!string.IsNullOrEmpty(jester);
        public string Failure(IEnumerable<string> occupants,bool boat)
        {
            var present=new HashSet<string>(occupants);int humans=0;foreach(string id in new[]{king,queen,knight,jester})if(present.Contains(id))humans++;
            if(!boat&&humans!=2)return null;
            if(present.Contains(king)&&present.Contains(jester))return "King and Jester cannot "+(boat?"share the boat.":"be left alone together. The Crown cannot keep the peace.");
            if(present.Contains(queen)&&present.Contains(knight))return "Queen and Knight cannot "+(boat?"share the boat.":"be left alone together. The Crown cannot keep the peace.");
            return null;
        }
    }
}

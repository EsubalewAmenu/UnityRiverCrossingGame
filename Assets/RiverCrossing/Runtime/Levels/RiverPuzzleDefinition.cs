using System;
using UnityEngine;

namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class PuzzlePassengerDefinition
    {
        public string id, displayName;
        public GameObject prefab;
    }
    [CreateAssetMenu(menuName="River Crossing/One Item Puzzle")]
    public sealed class RiverPuzzleDefinition : CrossingLevelDefinition
    {
        public PuzzlePassengerDefinition[] passengers;
        public UnattendedRule[] unattendedRules;
        public RiverPuzzleSession CreateSession()
        {
            var ids=new string[passengers.Length];
            for(int i=0;i<ids.Length;i++) ids[i]=passengers[i].id;
            return new RiverPuzzleSession(ids,unattendedRules);
        }
        public string NameOf(string id)
        {
            if(id==null) return "Farmer only";
            foreach(var passenger in passengers) if(passenger.id==id) return passenger.displayName;
            return id;
        }
    }
}

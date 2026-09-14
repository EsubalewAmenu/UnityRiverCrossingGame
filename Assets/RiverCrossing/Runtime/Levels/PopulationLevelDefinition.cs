using System;
using System.Collections.Generic;
using UnityEngine;
namespace RiverCrossing.Levels
{
    [Serializable] public sealed class FerryPersonDefinition
    {
        public string id;
        public FerryRole role;
        public string spouseId;
        public GameObject prefab;
    }
    [CreateAssetMenu(menuName="River Crossing/Population Puzzle")]
    public sealed class PopulationLevelDefinition : CrossingLevelDefinition
    {
        public int capacity=2;
        public bool jealousCouples;
        public FerryPersonDefinition[] people;
        public PopulationCrossingSession CreateSession()
        {
            var roles=new Dictionary<string,FerryRole>(); foreach(var person in people) roles.Add(person.id,person.role);
            Dictionary<string,string> spouses=null;
            if(jealousCouples)
            {
                spouses=new Dictionary<string,string>();
                foreach(var person in people)
                {
                    if(string.IsNullOrEmpty(person.spouseId)||!roles.ContainsKey(person.spouseId)||roles[person.spouseId]==person.role)
                        throw new InvalidOperationException("Each person needs a spouse of the other role.");
                    spouses.Add(person.id,person.spouseId);
                }
                foreach(var person in people) if(spouses[person.spouseId]!=person.id) throw new InvalidOperationException("Spouse links must be reciprocal.");
            }
            return new PopulationCrossingSession(roles,capacity,spouses);
        }
    }
}

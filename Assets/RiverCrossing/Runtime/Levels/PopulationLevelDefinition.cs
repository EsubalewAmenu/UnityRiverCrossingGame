using System;
using System.Collections.Generic;
using UnityEngine;
namespace RiverCrossing.Levels
{
    [Serializable] public sealed class FerryPersonDefinition
    {
        public string id;
        public FerryRole role;
        public GameObject prefab;
    }
    [CreateAssetMenu(menuName="River Crossing/Population Puzzle")]
    public sealed class PopulationLevelDefinition : CrossingLevelDefinition
    {
        public int capacity=2;
        public FerryPersonDefinition[] people;
        public PopulationCrossingSession CreateSession()
        {
            var roles=new Dictionary<string,FerryRole>(); foreach(var person in people) roles.Add(person.id,person.role);
            return new PopulationCrossingSession(roles,capacity);
        }
    }
}

using System;
using UnityEngine;

namespace RiverCrossing.Levels
{
    [Serializable] public sealed class LevelCatalogEntry
    {
        public int number; public bool scoreInMinutes; public int minimumScore;
        public string title, sceneName;
    }
    [CreateAssetMenu(menuName="River Crossing/Level Catalog")]
    public sealed class LevelCatalog : ScriptableObject
    {
        public LevelCatalogEntry[] levels;
        public LevelCatalogEntry Find(int number)
        {
            if(levels!=null) foreach(var level in levels) if(level.number==number) return level;
            return null;
        }
    }
}

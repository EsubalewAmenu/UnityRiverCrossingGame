using UnityEngine;
namespace RiverCrossing.Levels
{
    [CreateAssetMenu(menuName="River Crossing/Island Puzzle")]
    public sealed class IslandDefinition : CrossingLevelDefinition
    {
        public bool relay;
        public IslandSession CreateSession()=>new IslandSession(relay);
    }
}

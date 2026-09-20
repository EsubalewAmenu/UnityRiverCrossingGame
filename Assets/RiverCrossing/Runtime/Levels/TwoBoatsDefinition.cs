using UnityEngine;
namespace RiverCrossing.Levels
{
    [CreateAssetMenu(menuName="River Crossing/Two Boats Puzzle")]
    public sealed class TwoBoatsDefinition : CrossingLevelDefinition
    {
        public int[] weights={90,70,50,30};
        public int[] capacities={2,1};
        public int[] weightLimits={100,70};
        // Bit i grants person i permission to row this boat.
        public int[] rowerMasks={3,14};
    }
}

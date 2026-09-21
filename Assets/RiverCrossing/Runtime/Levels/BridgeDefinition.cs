namespace RiverCrossing.Levels
{
    [UnityEngine.CreateAssetMenu(menuName="River Crossing/Bridge Puzzle")]
    public sealed class BridgeDefinition : CrossingLevelDefinition
    {
        public int[] crossingTimes={1,2,5,8};
        public int batteryMinutes=17;
        public bool dualTorches;
        public bool timeBomb;
        public int weightCapacityKg;
        public int[] weights;
        public string[] travelerNames;
        public bool WeightMode=>weightCapacityKg>0;
        public BridgeSession CreateSession()=>new BridgeSession(crossingTimes,batteryMinutes,dualTorches,WeightMode?weights:null,weightCapacityKg,travelerNames,timeBomb);
    }
}

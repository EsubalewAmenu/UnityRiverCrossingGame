namespace RiverCrossing.Levels
{
    [UnityEngine.CreateAssetMenu(menuName="River Crossing/Bridge Puzzle")]
    public sealed class BridgeDefinition : CrossingLevelDefinition
    {
        public int[] crossingTimes={1,2,5,8};
        public int batteryMinutes=17;
        public bool dualTorches;
        public BridgeSession CreateSession()=>new BridgeSession(crossingTimes,batteryMinutes,dualTorches);
    }
}

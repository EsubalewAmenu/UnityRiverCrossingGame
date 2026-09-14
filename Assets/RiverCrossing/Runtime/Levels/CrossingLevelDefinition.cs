using UnityEngine;

namespace RiverCrossing.Levels
{
    [CreateAssetMenu(menuName = "River Crossing/Level Definition")]
    public class CrossingLevelDefinition : ScriptableObject
    {
        [Min(0)] public int levelNumber = 0;
        public string completionId;
        public string displayTitle = "THE FIRST CROSSING";
        [TextArea] public string objective = "Help the traveller reach the right bank.";
        [Min(.1f)] public float boardingDuration = 1.4f;
        [Min(.1f)] public float crossingDuration = 6f;
        [Min(.1f)] public float disembarkingDuration = 1.4f;
        public string menuScene = "LandingPage";
        [Tooltip("Leave empty until the next level exists in Build Settings.")]
        public string nextLevelScene;
        public string CompletionKey => "RiverCrossing.Progress." + (string.IsNullOrEmpty(completionId)?"Level"+levelNumber:completionId);
    }
}

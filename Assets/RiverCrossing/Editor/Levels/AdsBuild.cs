using System.IO;
using System.Linq;
using RiverCrossing.Ads;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
    public sealed class AdsBuild : IPreprocessBuildWithReport
    {
        public int callbackOrder=>-100;
        public void OnPreprocessBuild(BuildReport report)
        {
            var settings=Resources.Load<AdSettings>("AdSettings");
            if(settings==null)throw new BuildFailedException("Create River Crossing ad settings before building.");
            if(!settings.useTestAds&&(!settings.audienceConfirmed||string.IsNullOrWhiteSpace(settings.Banner)||string.IsNullOrWhiteSpace(settings.Interstitial)||string.IsNullOrWhiteSpace(settings.Hint)||string.IsNullOrWhiteSpace(settings.Undo)))
                throw new BuildFailedException("Confirm audience settings and supply all four production ad unit IDs before enabling live ads.");
        }
        [MenuItem("River Crossing/Ads/Build Android Test APK")]
        public static void Build()
        {
            if(EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/ads-verification");File.WriteAllText("work/ads-verification/build.txt","RUNNING");
            bool prior=EditorUserBuildSettings.buildAppBundle;EditorUserBuildSettings.buildAppBundle=false;
            try
            {
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),locationPathName="work/ads-verification/RiverCrossing-TestAds.apk",target=BuildTarget.Android,options=BuildOptions.Development});
                File.WriteAllText("work/ads-verification/build.txt",report.summary.result+"; errors="+report.summary.totalErrors+"; duration="+report.summary.totalTime);
            }
            finally{EditorUserBuildSettings.buildAppBundle=prior;}
        }
    }
}

using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEngine;
#if UNITY_IOS
using UnityEditor.iOS.Xcode;
#endif

namespace RiverCrossing.Editor.Levels
{
    public static class IOSRelease
    {
        [MenuItem("River Crossing/Release/Build iOS App Store Project")]
        public static void Build()=>Export(false);

        [MenuItem("River Crossing/Release/Build iOS Simulator Project")]
        public static void BuildSimulator()=>Export(true);

        static void Export(bool simulator)
        {
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.herma.rivercrossinggame");
            PlayerSettings.iOS.appleDeveloperTeamID = "827LZW9HU5";
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            if (string.IsNullOrWhiteSpace(PlayerSettings.iOS.buildNumber) || PlayerSettings.iOS.buildNumber == "0")
                PlayerSettings.iOS.buildNumber = "1";
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.sdkVersion = simulator ? iOSSdkVersion.SimulatorSDK : iOSSdkVersion.DeviceSDK;
            if (simulator) PlayerSettings.iOS.simulatorSdkArchitecture = AppleMobileArchitectureSimulator.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP);
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/RiverCrossing/Art/Branding/RiverCrossingIcon.png");
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.iOS,
                PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.iOS).Select(_ => icon).ToArray());
            AssetDatabase.SaveAssets();
            string folder = simulator ? "work/ios-simulator" : "work/ios-release";
            Directory.CreateDirectory(folder);
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = folder + "/Xcode", target = BuildTarget.iOS, options = BuildOptions.None
            });
            File.WriteAllText(folder + "/build.txt", report.summary.result + "; errors=" + report.summary.totalErrors);
            if (report.summary.result != BuildResult.Succeeded) throw new BuildFailedException("iOS export failed.");
        }

        // EDM4U writes the Podfile at 40 and installs pods at 50.
        [PostProcessBuild(45)]
        public static void ConfigureXcode(BuildTarget target, string path)
        {
#if UNITY_IOS
            if (target != BuildTarget.iOS) return;
            string podfilePath = Path.Combine(path, "Podfile");
            if (File.Exists(podfilePath))
                File.WriteAllText(podfilePath, File.ReadAllText(podfilePath)
                    .Replace("source 'https://github.com/CocoaPods/Specs'\n", ""));
            string plistPath = Path.Combine(path, "Info.plist");
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            plist.root.SetString("NSUserTrackingUsageDescription", "Your permission helps show relevant ads and supports River Crossing. You can keep playing if you decline.");
            plist.root.SetBoolean("GADDelayAppMeasurementInit", true);
            plist.WriteToFile(plistPath);
            string projectPath = PBXProject.GetPBXProjectPath(path);
            var project = new PBXProject();
            project.ReadFromFile(projectPath);
            project.AddFrameworkToProject(project.GetUnityFrameworkTargetGuid(), "AppTrackingTransparency.framework", false);
            project.WriteToFile(projectPath);
#endif
        }
    }
}

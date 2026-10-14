using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
    public static class IosRelease
    {
        [MenuItem("River Crossing/Release/Export iOS Xcode Project")]
        public static void Export()
        {
            if(EditorApplication.isPlaying||EditorApplication.isCompiling)throw new InvalidOperationException("Stop Play mode and finish compilation first.");
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.iOS,BuildTarget.iOS))throw new InvalidOperationException("Install iOS Build Support for this Unity version through Unity Hub on your Mac.");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,"com.herma.rivercrossinggame");
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.iOS,ScriptingImplementation.IL2CPP);
            PlayerSettings.iOS.sdkVersion=iOSSdkVersion.DeviceSDK;
            PlayerSettings.iOS.targetOSVersionString="15.0";
            string folder=EditorUtility.SaveFolderPanel("Export Xcode project to an empty folder","","RiverCrossing-iOS");
            if(string.IsNullOrEmpty(folder))return;
            if(Directory.EnumerateFileSystemEntries(folder).Any())throw new InvalidOperationException("Choose an empty export folder to preserve previous builds.");
            AssetDatabase.SaveAssets();
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                locationPathName=folder,target=BuildTarget.iOS,options=BuildOptions.None});
            if(report.summary.result!=BuildResult.Succeeded)throw new BuildFailedException("iOS export failed. See the Unity Console.");
            Debug.Log("iOS export ready. On your Mac, open the generated Xcode workspace, select your Apple signing team, and test on iPhone before archiving.");
        }
    }
}

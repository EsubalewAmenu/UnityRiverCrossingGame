using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace RiverCrossing.Editor.Levels
{
    public static class InternalRelease
    {
        const string Folder="work/release/";
        [MenuItem("River Crossing/Release/Configure Branding")]
        public static void Configure()
        {
            const string iconPath="Assets/RiverCrossing/Art/Branding/RiverCrossingIcon.png";
            AssetDatabase.ImportAsset(iconPath);
            var importer=(TextureImporter)AssetImporter.GetAtPath(iconPath);
            importer.textureType=TextureImporterType.Default;importer.maxTextureSize=2048;
            importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.SaveAndReimport();
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>(iconPath);
            PlayerSettings.productName="River Crossing";PlayerSettings.companyName="Herma";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.herma.rivercrossinggame");
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Unknown,new[]{icon});
            var sizes=PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Android);
            PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android,sizes.Select(_=>icon).ToArray());
            Directory.CreateDirectory(Folder);
            var target=RenderTexture.GetTemporary(512,512,0,RenderTextureFormat.ARGB32);
            var previous=RenderTexture.active;Graphics.Blit(icon,target);RenderTexture.active=target;
            var resized=new Texture2D(512,512,TextureFormat.RGB24,false);
            resized.ReadPixels(new Rect(0,0,512,512),0,0);resized.Apply();
            File.WriteAllBytes(Folder+"play-icon-512.png",resized.EncodeToPNG());
            RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(resized);
            AssetDatabase.SaveAssets();
        }

        [MenuItem("River Crossing/Release/Build Internal Test AAB")]
        public static void QueueBuild()=>Build(false);
        [MenuItem("River Crossing/Release/Build Production AAB")]
        public static void ProductionBuild()=>Build(true);
        static void Build(bool production)
        {
            if(EditorApplication.isPlaying||EditorApplication.isCompiling)throw new InvalidOperationException("Stop Play mode and allow compilation to finish first.");
            string key=Path.GetFullPath(".local-tools/signing/river-crossing-upload.keystore");
            string passwordPath=Path.GetFullPath(".local-tools/signing/upload-password.txt");
            if(!File.Exists(key)||!File.Exists(passwordPath))throw new InvalidOperationException("Local upload signing key is missing.");
            var ads=Resources.Load<RiverCrossing.Ads.AdSettings>("AdSettings");
            // Ad mode follows AdSettings; AdsBuild validates the production IDs.
            Directory.CreateDirectory(Folder);
            File.WriteAllText(Folder+"build.txt","RUNNING "+PlayerSettings.bundleVersion+" ("+PlayerSettings.Android.bundleVersionCode+")");
            bool oldBundle=EditorUserBuildSettings.buildAppBundle;
            var oldSymbols=EditorUserBuildSettings.androidCreateSymbols;
            if(production){
                if(ads==null||ads.useTestAds)throw new InvalidOperationException("Production build requires live ad configuration.");
                EditorUserBuildSettings.androidCreateSymbols=AndroidCreateSymbols.Debugging;
            }
            PlayerSettings.Android.useCustomKeystore=true;PlayerSettings.Android.keystoreName=key;
            PlayerSettings.Android.keyaliasName="river-crossing-upload";
            PlayerSettings.Android.keystorePass=PlayerSettings.Android.keyaliasPass=File.ReadAllText(passwordPath).Trim();
            EditorUserBuildSettings.buildAppBundle=true;
            try
            {
                var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{
                    scenes=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray(),
                    locationPathName=Folder+"RiverCrossing-"+PlayerSettings.bundleVersion+(production?"-production.aab":"-internal.aab"),target=BuildTarget.Android,options=BuildOptions.None});
                File.WriteAllText(Folder+"build.txt",report.summary.result+"; errors="+report.summary.totalErrors+"; duration="+report.summary.totalTime);
            }
            catch(Exception e){File.WriteAllText(Folder+"build.txt","FAILED: "+e.Message);throw;}
            finally{EditorUserBuildSettings.androidCreateSymbols=oldSymbols;EditorUserBuildSettings.buildAppBundle=oldBundle;PlayerSettings.Android.keystorePass="";PlayerSettings.Android.keyaliasPass="";}
        }
    }
}

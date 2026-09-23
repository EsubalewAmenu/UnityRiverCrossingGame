using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
    public static class UltimateChallengeSetup
    {
        public const string ScenePath="Assets/Scenes/Level50_UltimateChallenge.unity";
        [MenuItem("River Crossing/Levels/Create Ultimate Challenge")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level15_JealousyIntensifies.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();var d=Object.Instantiate(game.Puzzle);
            d.name="UltimateChallenge";d.levelNumber=50;d.completionId="Level51";d.displayTitle="THE ULTIMATE CHALLENGE";d.nextLevelScene="";
            d.capacity=3;d.weightCapacityKg=240;d.maxTrips=9;d.jealousCouples=true;d.noBankRestrictions=false;
            d.tripLimitFailure="Nine crossings used, but not everyone is across. Undo or restart to find the optimal route.";
            d.objective="Bring all four couples across within 9 crossings.";
            d.capacityText="BOAT: 3 PEOPLE / 240 KG | HUSBANDS + W1 CAN ROW";
            d.ruleText=new[]{"A wife cannot share a bank with another husband unless her own husband is present. Wives-only banks are safe.","Only H1-H4 and W1 can row. W2-W4 need a rower aboard.","Husbands weigh 80 kg; wives weigh 50 kg. Carry up to 3 people (240 kg).", "Finish within 9 one-way crossings, including returns. Planning and boarding use no crossings."};
            d.helpText=d.ruleText;d.hintNudge="W1 is the only wife who can bring the boat back. Every crossing counts.";
            d.failureAdvice="Check both banks and keep a rower available. Complete all eight deliveries within 9 crossings.";
            d.completionText="All four couples are safe! You completed the final challenge and all 50 levels.";
            for(int i=0;i<d.people.Length;i++){
                var p=d.people[i];p.weightKg=p.role==FerryRole.Husband?80:50;p.cannotRow=p.role==FerryRole.Wife&&p.id!="W1";
                foreach(var actor in game.people)if(actor.id==p.id){actor.badge.text=p.id+(p.id=="W1"?" ROW":"");PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);}
            }
            game.definition=d;game.name="Level 50 Controller";AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/UltimateChallenge.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/LyingGuards.asset");previous.nextLevelScene="Level50_UltimateChallenge";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=50,minimumScore=9,title="The Ultimate Challenge",sceneName="Level50_UltimateChallenge"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level50.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
    }
}


using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
    public static class ShiftingGoalSetup
    {
        public const string ScenePath="Assets/Scenes/Level48_ShiftingGoal.unity";
        [MenuItem("River Crossing/Levels/Create Shifting Goal")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            var d=Object.Instantiate(game.Puzzle);d.name="ShiftingGoal";d.levelNumber=48;d.completionId="Level49";d.displayTitle="THE SHIFTING GOAL";d.nextLevelScene="";
            d.shiftingGoal=true;d.capacity=3;d.maxTrips=0;
            d.objective="Bring everyone across, even after the storm.";
            d.capacityText="BOAT: 3 PEOPLE - EVERYONE CAN ROW";
            d.ruleText=new[]{"Cannibals must not outnumber missionaries on either bank. Banks with no missionaries are safe.","At the first landing with 4 or more people across, one storm returns two people to Start.","The pair is chosen randomly, but both banks stay safe. Watch their highlighted names before they return.","The boat stays put. The storm happens once and costs no extra trip. Bring everyone across."};
            d.helpText=d.ruleText;d.hintNudge="Plan for the storm, then balance both banks.";
            d.completionText="All eight travellers are safely across after the storm!";
            d.failureAdvice="Keep both banks safe, including while passengers are aboard.";
            game.definition=d;game.name="Level 48 Controller";
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/ShiftingGoal.asset");
            game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<IslandDefinition>("Assets/RiverCrossing/Levels/IslandRelay.asset");previous.nextLevelScene="Level48_ShiftingGoal";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=48,minimumScore=11,title="The Shifting Goal",sceneName="Level48_ShiftingGoal"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level48.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
    }
}


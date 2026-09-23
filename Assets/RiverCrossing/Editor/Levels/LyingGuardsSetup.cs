using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class LyingGuardsSetup
    {
        public const string ScenePath="Assets/Scenes/Level49_LyingGuards.unity";
        [MenuItem("River Crossing/Levels/Create Lying Guards")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level07_TheUnskilledLaborer.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();d.name="LyingGuards";d.levelNumber=49;d.completionId="Level50";d.displayTitle="THE LYING GUARDS";
            d.lyingGuards=true;d.capacity=2;d.noBankRestrictions=true;d.fixedRowerId="You";
            d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
            d.objective="Deduce the safe lever and bring both guards across.";
            d.capacityText="BOAT: YOU + ONE GUARD - ONLY YOU CAN ROW";
            d.ruleText=new[]{"One guard always tells the truth; the other always lies. Their identities are hidden.","Ask ONE yes/no question for the whole attempt. Choose a guard ashore on your bank, then a question.","One lever is safe; the other sinks the boat. Select a lever before GO. Levers stay fixed for this attempt.","Your answer stays visible. Undo keeps it and never changes the guards or levers. Restart gives a fresh puzzle."};
            d.helpText=d.ruleText;d.completionText="You and both guards are safely across!";
            d.failureAdvice="Undo to try the other lever, or restart for a fresh question. Undo does not restore your question.";
            d.people=new FerryPersonDefinition[3];game.definition=d;game.name="Level 49 Controller";game.people=new FerryPerson[3];var slots=Group("Guards shore positions");
            for(int i=0;i<3;i++){
                string id=i==0?"You":i==1?"A":"B";var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i==0?"Husband":"Knight")+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.role=FerryRole.Family;actor.badge.text=i==0?"YOU":"GUARD "+id;actor.transform.localScale=Vector3.one*.76f;actor.Character.idleOffset=i*.63f;
                actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);float z=3.8f-i*3.0f;
                actor.leftSlot.position=new Vector3(-7.7f,.43f,z);actor.rightSlot.position=new Vector3(7.7f,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                d.people[i]=new FerryPersonDefinition{id=id,role=FerryRole.Family,cannotRow=i>0,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);
            }
            var metal=Material("GuardLeverMetal",new Color(.28f,.32f,.34f));var gold=Material("GuardLeverHandle",new Color(.9f,.67f,.23f));
            for(int i=0;i<2;i++){float z=i==0?-.3f:.3f;Cube(i==0?"Left lever base":"Right lever base",game.boat.visuals,new Vector3(.5f,.18f,z),new Vector3(.2f,.12f,.2f),metal);Cube("Lever stem",game.boat.visuals,new Vector3(.5f,.4f,z),new Vector3(.05f,.4f,.05f),metal);Cube("Lever grip",game.boat.visuals,new Vector3(.5f,.6f,z),new Vector3(.18f,.08f,.08f),gold);}
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/LyingGuards.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ShiftingGoal.asset");previous.nextLevelScene="Level49_LyingGuards";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=49,minimumScore=3,title="The Lying Guards",sceneName="Level49_LyingGuards"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level49.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
    }
}


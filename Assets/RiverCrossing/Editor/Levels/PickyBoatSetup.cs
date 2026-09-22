using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class PickyBoatSetup
    {
        public const string ScenePath="Assets/Scenes/Level44_PickyBoat.unity";
        [MenuItem("River Crossing/Levels/Create Picky Boat")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            d.name="PickyBoat";d.levelNumber=44;d.completionId="Level45";d.displayTitle="THE PICKY BOAT";
            d.objective="Bring all five people to the right bank.";d.capacity=3;d.noBankRestrictions=true;
            d.incompatibleCrew=new[]{new IncompatibleCrewRule{firstId="A",secondId="B"}};
            d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
            d.capacityText="BOAT: 1–3 PEOPLE | EVERYONE CAN ROW";
            d.ruleText=new[]{"A and B cannot travel in the boat together, even with a third person.","They may share either bank. Everyone can row; the boat cannot cross empty."};
            d.helpText=new[]{"Tap up to three people to board, then press GO. Tap someone aboard to unload.","If A and B are both aboard, unload one to enable GO. No trips are lost while choosing."};
            d.hintNudge="Send A and B on separate trips. Use someone else to return the boat.";
            d.completionText="All five people are safely across!";d.failureAdvice="Keep A and B on separate boat trips.";
            d.people=new FerryPersonDefinition[5];game.definition=d;game.name="Level 44 Controller";game.people=new FerryPerson[5];
            var slots=Group("Picky boat shore positions");
            string[] prefabs={"Husband","Wife","MissionSpy","ScientistWoman","SeniorDeveloper"};
            Color[] colors={new Color(.85f,.22f,.17f),new Color(.25f,.45f,.88f),new Color(.25f,.67f,.40f),new Color(.64f,.30f,.72f),new Color(.92f,.64f,.15f)};
            for(int i=0;i<5;i++)
            {
                string id=((char)('A'+i)).ToString();var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
                actor.id=id;actor.name="Person "+id;actor.role=FerryRole.Family;actor.isCargo=false;actor.transform.localScale=Vector3.one*.72f;
                actor.badge.text=i<2?id+" (not with "+(i==0?"B":"A")+")":id;actor.badge.characterSize=i<2?.044f:.065f;
                actor.Character.idleOffset=i*.63f;var cloth=Material("PickyBoatPerson"+id,colors[i]);
                foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i<2?2.2f:1.1f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
                float x=i==4?10.4f:7.8f,z=i==4?1.2f:4.5f-i*2.6f;
                actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                d.people[i]=new FerryPersonDefinition{id=id,role=FerryRole.Family,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/PickyBoat.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/TimeBomb.asset");previous.nextLevelScene="Level44_PickyBoat";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=44,minimumScore=3,title="The Picky Boat",sceneName="Level44_PickyBoat"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level44.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
    }
}

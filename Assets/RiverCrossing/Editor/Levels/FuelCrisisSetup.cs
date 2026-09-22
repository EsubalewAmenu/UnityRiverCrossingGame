using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class FuelCrisisSetup
    {
        public const string ScenePath="Assets/Scenes/Level45_FuelCrisis.unity";
        [MenuItem("River Crossing/Levels/Create Fuel Crisis")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level07_TheUnskilledLaborer.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            d.name="FuelCrisis";d.levelNumber=45;d.completionId="Level46";d.displayTitle="THE FUEL CRISIS";
            d.objective="Bring all four people and both fuel cans to the right bank.";d.capacity=2;d.noBankRestrictions=true;
            d.fuelCrisis=true;
            d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
            d.capacityText="BOAT: 2 PEOPLE / CANS | TANK: 6 L";
            d.ruleText=new[]{"Start with 3 L in the tank. Every one-way crossing uses 1 L; anyone can row.","F1 and F2 each hold 3 L and take one seat, even when empty.","Refuel only at the right dock with a can there. Its full 3 L must fit in the tank.","Bring everyone AND both cans across. Arriving on zero is allowed. Planning uses no fuel."};
            d.helpText=d.ruleText;d.hintNudge="Deliver fuel to the right dock before the tank runs dry.";
            d.completionText="Everyone and both cans are safely across!";d.failureAdvice="Undo to recover fuel or bring a full can to the right dock.";d.counterLabel="PEOPLE / CANS";
            d.people=new FerryPersonDefinition[6];game.definition=d;game.name="Level 45 Controller";game.people=new FerryPerson[6];
            var slots=Group("Picky boat shore positions");
            string[] prefabs={"Husband","Wife","MissionSpy","ScientistWoman","SeniorDeveloper"};
            Color[] colors={new Color(.85f,.22f,.17f),new Color(.25f,.45f,.88f),new Color(.25f,.67f,.40f),new Color(.64f,.30f,.72f),new Color(.92f,.64f,.15f)};
            for(int i=0;i<6;i++)
            {
                bool cargo=i>=4;string id=cargo?"F"+(i-3):((char)('A'+i)).ToString();var prefab=cargo?CreateCan():AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
                actor.id=id;actor.name="Person "+id;actor.role=cargo?FerryRole.Cargo:FerryRole.Family;actor.isCargo=cargo;actor.transform.localScale=Vector3.one*.72f;
                actor.badge.text=cargo?id+" - 3 L":id;actor.badge.characterSize=.06f;
                if(!cargo)actor.Character.idleOffset=i*.63f;var cloth=Material("FuelCrisisPerson"+id,colors[i%colors.Length]);
                foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.5f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
                float x=cargo?10.4f:7.8f,z=cargo?(i==4?2.2f:-2.2f):4.5f-i*2.6f;
                actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                d.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=cargo,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);if(!cargo)PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/FuelCrisis.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/PickyBoat.asset");previous.nextLevelScene="Level45_FuelCrisis";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=45,minimumScore=9,title="The Fuel Crisis",sceneName="Level45_FuelCrisis"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static GameObject CreateCan()
        {
            const string path="Assets/RiverCrossing/Prefabs/FuelCan.prefab";var prior=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prior!=null)return prior;
            var root=new GameObject("Fuel can");var actor=root.AddComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;
            var metal=Material("FuelCanYellow",new Color(.93f,.61f,.12f));var dark=Material("FuelCanTrim",new Color(.17f,.22f,.23f));
            Cube("Can body",root.transform,new Vector3(0,.55f,0),new Vector3(.8f,1.05f,.48f),metal);
            Cube("Handle",root.transform,new Vector3(0,1.18f,0),new Vector3(.5f,.10f,.16f),dark);
            foreach(float x in new[]{-.2f,.2f})Cube("Handle support",root.transform,new Vector3(x,1.08f,0),new Vector3(.1f,.2f,.16f),dark);
            Cube("Cap",root.transform,new Vector3(.3f,1.12f,0),new Vector3(.18f,.12f,.22f),dark);
            Cube("Fuel stripe",root.transform,new Vector3(0,.6f,.25f),new Vector3(.65f,.16f,.03f),dark);
            var box=root.AddComponent<BoxCollider>();box.center=new Vector3(0,.65f,0);box.size=new Vector3(1.1f,1.4f,.8f);
            var badge=new GameObject("Fuel badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,1.65f,0);actor.badge=badge.GetComponent<TextMesh>();actor.badge.fontSize=64;actor.badge.characterSize=.06f;actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.color=new Color(1,.83f,.3f);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level45.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
    }
}


using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class IslandStopSetup
    {
        public const string ScenePath="Assets/Scenes/Level28_IslandStop.unity";
        [MenuItem("River Crossing/Levels/Create Island Stop")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var old=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in old.people)Object.DestroyImmediate(person.gameObject);
            var root=old.gameObject;var environment=old.environment;var boat=old.boat;var hud=old.hud;Object.DestroyImmediate(old);
            var game=root.AddComponent<IslandController>();game.environment=environment;game.boat=boat;game.hud=hud;root.name="Level 28 Controller";
            var d=ScriptableObject.CreateInstance<IslandDefinition>();d.levelNumber=28;d.completionId="Level29";d.displayTitle="THE ISLAND STOP";d.objective="Bring all five people from Bank A to Bank B, via the island.";d.boardingDuration=.85f;d.crossingDuration=2.5f;d.disembarkingDuration=.85f;game.definition=d;
            var island=Group("Central island");var sand=Material("IslandSand",new Color(.73f,.66f,.39f));var grass=Material("IslandGrass",new Color(.42f,.65f,.22f));
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/FacetedSphere.asset");
            Shape("Sandy island shore",island,new Vector3(0,.04f,3.9f),new Vector3(2.7f,.5f,3.6f),mesh,sand);
            Shape("Grassy island",island,new Vector3(0,.24f,4.1f),new Vector3(2.4f,.3f,3.15f),mesh,grass);
            var wood=Material("IslandDockWood",new Color(.46f,.28f,.13f));
            for(int i=0;i<7;i++)Cube("Island dock plank",island,new Vector3(0,.44f,.6f+i*.22f),new Vector3(2.8f,.12f,.19f),wood);
            game.islandMooring=Group("Island boat stop",island);game.islandMooring.position=new Vector3(0,boat.transform.position.y,-.35f);
            game.people=new FerryPerson[5];game.islandSlots=new Transform[5];var slots=Group("Island traveller positions");
            for(int i=0;i<5;i++)
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i%2==0?"Husband":"Wife")+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=((char)('A'+i)).ToString();actor.badge.text=actor.id;actor.role=FerryRole.Family;actor.transform.localScale=Vector3.one*.68f;actor.Character.idleOffset=i*.6f;
                actor.leftSlot=Group(actor.id+" Bank A",slots);actor.rightSlot=Group(actor.id+" Bank B",slots);float z=4.2f-i*1.85f;
                actor.leftSlot.position=new Vector3(-7.5f,.43f,z);actor.rightSlot.position=new Vector3(7.5f,.43f,z);
                game.islandSlots[i]=Group(actor.id+" island",slots);game.islandSlots[i].position=new Vector3((i-2)*.85f,.55f,3.9f+Mathf.Abs(i-2)*.3f);
                actor.Place(RiverBank.Left);actor.FaceBadge(environment.levelCamera);game.people[i]=actor;
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);
            }
            Label("BANK A",new Vector3(-11,.7f,9),environment.levelCamera,island);Label("ISLAND",new Vector3(0,.8f,7.8f),environment.levelCamera,island);Label("BANK B",new Vector3(11,.7f,9),environment.levelCamera,island);
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/IslandStop.asset");environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/GuardedTreasure.asset");previous.nextLevelScene="Level28_IslandStop";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=28,title="The Island Stop",sceneName="Level28_IslandStop",minimumScore=14}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
            var camera=environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var oldTarget=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level28.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=oldTarget;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
        static void Label(string text,Vector3 at,Camera camera,Transform parent){var root=new GameObject(text,typeof(TextMesh));root.transform.SetParent(parent);root.transform.position=at;root.transform.rotation=camera.transform.rotation;var label=root.GetComponent<TextMesh>();label.text=text;label.fontSize=60;label.characterSize=.09f;label.anchor=TextAnchor.MiddleCenter;label.color=new Color(1,.95f,.75f);}
    }
}

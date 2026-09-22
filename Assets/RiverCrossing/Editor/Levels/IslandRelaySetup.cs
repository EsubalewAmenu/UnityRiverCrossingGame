using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class IslandRelaySetup
    {
        public const string ScenePath="Assets/Scenes/Level47_IslandRelay.unity";
        [MenuItem("River Crossing/Levels/Create Island Relay")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var old=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in old.people)Object.DestroyImmediate(person.gameObject);
            var root=old.gameObject;var environment=old.environment;var boat=old.boat;var hud=old.hud;Object.DestroyImmediate(old);
            var game=root.AddComponent<IslandController>();game.environment=environment;game.boat=boat;game.hud=hud;root.name="Level 47 Controller";
            var d=ScriptableObject.CreateInstance<IslandDefinition>();d.relay=true;d.levelNumber=47;d.completionId="Level48";d.displayTitle="THE ISLAND RELAY";d.objective="Bring all four people to End before the rowers tire.";d.boardingDuration=.85f;d.crossingDuration=2.5f;d.disembarkingDuration=.85f;game.definition=d;
            var island=Group("Relay islands");var sand=Material("IslandSand",new Color(.73f,.66f,.39f));var grass=Material("IslandGrass",new Color(.42f,.65f,.22f));
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/FacetedSphere.asset");
            for(int j=0;j<2;j++){
                float x=j==0?-2.6f:2.6f;
                Shape("Island shore",island,new Vector3(x,.04f,4),new Vector3(2.1f,.5f,2.9f),mesh,sand);
                Shape("Island grass",island,new Vector3(x,.24f,4),new Vector3(1.9f,.3f,2.6f),mesh,grass);
                var wood=Material("IslandDockWood",new Color(.46f,.28f,.13f));
                for(int i=0;i<6;i++)Cube("Dock plank",island,new Vector3(x,.44f,1.0f+i*.22f),new Vector3(1.7f,.12f,.19f),wood);
            }
            game.islandMooring=Group("Island A stop",island);game.islandMooring.position=new Vector3(-2.6f,boat.transform.position.y,-.3f);
            game.secondIslandMooring=Group("Island B stop",island);game.secondIslandMooring.position=new Vector3(2.6f,boat.transform.position.y,-.3f);
            game.secondIslandSlots=new Transform[4];
            game.people=new FerryPerson[4];game.islandSlots=new Transform[4];var slots=Group("Island traveller positions");
            for(int i=0;i<4;i++)
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i%2==0?"Husband":"Wife")+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=((char)('A'+i)).ToString();actor.badge.text=actor.id+(i<2?" ROW":"");actor.role=FerryRole.Family;actor.transform.localScale=Vector3.one*.68f;actor.Character.idleOffset=i*.6f;
                actor.leftSlot=Group(actor.id+" Bank A",slots);actor.rightSlot=Group(actor.id+" Bank B",slots);float z=4.2f-i*1.85f;
                actor.leftSlot.position=new Vector3(-7.5f,.43f,z);actor.rightSlot.position=new Vector3(7.5f,.43f,z);
                game.islandSlots[i]=Group(actor.id+" island",slots);game.islandSlots[i].position=new Vector3(-2.6f+(i-1.5f)*.95f,.55f,4.0f);
                game.secondIslandSlots[i]=Group(actor.id+" island B",slots);game.secondIslandSlots[i].position=game.islandSlots[i].position+Vector3.right*5.2f;
                actor.Place(RiverBank.Left);actor.FaceBadge(environment.levelCamera);game.people[i]=actor;
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);
            }
            Label("START",new Vector3(-12.5f,.7f,10),environment.levelCamera,island);Label("ISLAND A",new Vector3(-2.6f,.8f,10),environment.levelCamera,island);Label("ISLAND B",new Vector3(2.6f,.8f,10),environment.levelCamera,island);Label("END",new Vector3(11,.7f,9),environment.levelCamera,island);
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/IslandRelay.asset");environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ChainOfCommand.asset");previous.nextLevelScene="Level47_IslandRelay";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=47,title="The Island Relay",sceneName="Level47_IslandRelay",minimumScore=15}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
            var camera=environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var oldTarget=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level47.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=oldTarget;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
        static void Label(string text,Vector3 at,Camera camera,Transform parent){var root=new GameObject(text,typeof(TextMesh));root.transform.SetParent(parent);root.transform.position=at;root.transform.rotation=camera.transform.rotation;var label=root.GetComponent<TextMesh>();label.text=text;label.fontSize=60;label.characterSize=.09f;label.anchor=TextAnchor.MiddleCenter;label.color=new Color(1,.95f,.75f);}
    }
}

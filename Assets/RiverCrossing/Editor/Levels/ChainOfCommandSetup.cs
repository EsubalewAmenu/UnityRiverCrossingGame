using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class ChainOfCommandSetup
    {
        public const string ScenePath="Assets/Scenes/Level46_ChainOfCommand.unity";
        [MenuItem("River Crossing/Levels/Create Chain of Command")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level07_TheUnskilledLaborer.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            d.name="ChainOfCommand";d.levelNumber=46;d.completionId="Level47";d.displayTitle="THE CHAIN OF COMMAND";
            d.objective="Bring all four soldiers and the Command Radio across.";d.capacity=2;d.noBankRestrictions=true;
            d.commandSupervision=new CommandSupervisionRule{commanderId="General",radioId="Radio",soldierIds=new[]{"Colonel","Sergeant","Private"}};
            d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
            d.capacityText="BOAT: 2 PEOPLE / ITEMS | ALL SOLDIERS CAN ROW";
            d.ruleText=new[]{"On either bank, two or more soldiers need the General or Command Radio present.","A soldier alone is safe. The radio supervises only its own bank, never from the boat.","The radio takes one seat and needs a soldier to carry it. Bring everyone AND the radio across."};
            d.helpText=d.ruleText;d.hintNudge="Keep the General or radio with each group. Leave a lone soldier if supervision must move.";
            d.completionText="The whole unit and Command Radio are safely across!";d.failureAdvice="Check both banks before GO. Groups need the General or radio; lone soldiers are safe.";d.counterLabel="SOLDIERS / RADIO";
            d.people=new FerryPersonDefinition[5];game.definition=d;game.name="Level 46 Controller";game.people=new FerryPerson[5];
            var slots=Group("Command shore positions");
            string[] names={"General","Colonel","Sergeant","Private","Radio"};
            string[] prefabs={"Husband","MissionSpyWoman","EnemyAgent","MissionSpy"};
            Color[] colors={new Color(.22f,.34f,.15f),new Color(.30f,.43f,.22f),new Color(.38f,.49f,.29f),new Color(.48f,.56f,.33f)};
            for(int i=0;i<5;i++)
            {
                bool cargo=i>=4;string id=names[i];var prefab=cargo?CreateRadio():AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
                actor.id=id;actor.name="Person "+id;actor.role=cargo?FerryRole.Cargo:FerryRole.Family;actor.isCargo=cargo;actor.transform.localScale=Vector3.one*.72f;
                actor.badge.text=id;actor.badge.characterSize=.06f;
                if(!cargo){actor.Character.idleOffset=i*.63f;var gold=Material("CommandInsignia",new Color(.95f,.74f,.21f));for(int rank=0;rank<4-i;rank++)Cube("Rank stripe",actor.Character.body,new Vector3(-.12f+rank*.08f,1.48f,.33f),new Vector3(.04f,.14f,.03f),gold);}var cloth=Material("ChainOfCommandPerson"+id,colors[i%colors.Length]);
                foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(2f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
                float x=cargo?10.4f:7.8f,z=cargo?1.2f:4.5f-i*2.6f;
                actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                d.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=cargo,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);if(!cargo)PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/ChainOfCommand.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/FuelCrisis.asset");previous.nextLevelScene="Level46_ChainOfCommand";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=46,minimumScore=7,title="The Chain of Command",sceneName="Level46_ChainOfCommand"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static GameObject CreateRadio()
        {
            const string path="Assets/RiverCrossing/Prefabs/CommandRadio.prefab";var prior=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prior!=null)return prior;
            var root=new GameObject("Command Radio");var actor=root.AddComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;
            var metal=Material("CommandRadioGreen",new Color(.22f,.30f,.17f));var dark=Material("CommandRadioTrim",new Color(.09f,.12f,.12f));var signal=Material("CommandRadioSignal",new Color(.3f,.95f,.55f));
            Cube("Radio casing",root.transform,new Vector3(0,.5f,0),new Vector3(1.05f,.8f,.48f),metal);
            Cube("Carry handle",root.transform,new Vector3(0,1.02f,0),new Vector3(.5f,.1f,.13f),dark);
            Cube("Antenna",root.transform,new Vector3(.36f,1.25f,0),new Vector3(.045f,.85f,.045f),dark);
            for(int i=0;i<4;i++)Cube("Speaker grille",root.transform,new Vector3(-.17f,.3f+i*.1f,.25f),new Vector3(.48f,.035f,.03f),dark);
            Cube("Signal display",root.transform,new Vector3(.3f,.67f,.25f),new Vector3(.22f,.15f,.03f),signal);
            var box=root.AddComponent<BoxCollider>();box.center=new Vector3(0,.65f,0);box.size=new Vector3(1.3f,1.5f,.8f);
            var badge=new GameObject("Radio badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,1.85f,0);actor.badge=badge.GetComponent<TextMesh>();actor.badge.fontSize=64;actor.badge.characterSize=.06f;actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.color=new Color(.5f,1,.65f);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level46.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}AssetDatabase.Refresh();
        }
    }
}


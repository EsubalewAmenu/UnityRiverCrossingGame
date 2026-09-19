using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class GuardedTreasureSetup
    {
        public const string ScenePath="Assets/Scenes/Level27_GuardedTreasure.unity";
        [MenuItem("River Crossing/Levels/Create Guarded Treasure")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var actor in game.people)Object.DestroyImmediate(actor.gameObject);
            var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            d.levelNumber=27;d.completionId="Level28";d.displayTitle="THE GUARDED TREASURE";
            d.objective="Bring all three guards and all three bags of gold across.";
            d.capacity=2;d.noBankRestrictions=true;d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
            d.capacityText="BOAT: 2 SEATS - EACH BAG USES 1";d.counterLabel="GUARDS / GOLD";
            d.ruleText=new[]{"G1 owns Gold1, G2 owns Gold2, and G3 owns Gold3.","G2 and G3 steal other gold on their bank if its owner is absent.","G1, the honest Captain, never steals - but cannot stop theft.","Only guards row. Gold without any guards is safe."};
            d.helpText=new[]{"Matching colors identify each guard and their gold.","The Captain can safely wait with another guard's gold, but cannot protect it from G2 or G3."};
            d.completionText="All three guards and every bag of gold arrived safely.";
            d.hintNudge="Use the honest Captain to move gold, then plan which guard returns.";
            d.failureAdvice="Only a bag's rightful owner prevents theft. The Captain never steals, but does not stop other guards.";
            d.guardedCargoRules=new[]{
                new GuardedCargoRule{cargoId="Gold1",ownerId="G1",thiefIds=new[]{"G2","G3"}},
                new GuardedCargoRule{cargoId="Gold2",ownerId="G2",thiefIds=new[]{"G3"}},
                new GuardedCargoRule{cargoId="Gold3",ownerId="G3",thiefIds=new[]{"G2"}}};
            game.definition=d;game.name="Level 27 Controller";game.people=new FerryPerson[6];d.people=new FerryPersonDefinition[6];
            var slots=Group("Guard and gold shore positions");var goldPrefab=CreateGoldBag();
            for(int i=0;i<6;i++)
            {
                bool guard=i<3;int number=i%3+1;string id=(guard?"G":"Gold")+number;
                var prefab=guard?AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Knight.prefab"):goldPrefab;
                var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();
                actor.id=id;actor.role=guard?FerryRole.Family:FerryRole.Cargo;actor.isCargo=!guard;root.name=id;root.transform.localScale=Vector3.one*(guard?.72f:.82f);
                actor.badge.text=i==0?"G1 CAPTAIN":id.ToUpperInvariant();actor.badge.characterSize=.055f;
                var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==0?1.65f:guard?.7f:1.2f,.3f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                var color=AssetDatabase.LoadAssetAtPath<Material>("Assets/RiverCrossing/Art/Couple"+number+".mat");
                foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Badge backing"||r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Overall bib"||r.name=="Ownership ribbon"){r.sharedMaterial=color;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
                if(guard){actor.Character.idleOffset=i*.63f;PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);}
                actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
                float x=guard?7.2f:9.8f,z=4.1f-(number-1)*3.7f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                d.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=!guard,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/GuardedTreasure.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ThreeCouplesAgain.asset");previous.nextLevelScene="Level27_GuardedTreasure";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=27,minimumScore=9,title="The Guarded Treasure",sceneName="Level27_GuardedTreasure"}};
            catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static GameObject CreateGoldBag()
        {
            const string path="Assets/RiverCrossing/Prefabs/GuardGoldBag.prefab";
            var prior=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prior!=null)return prior;
            var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/CargoBag.prefab"));
            PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name="Guard gold bag";
            var gold=Material("GuardGold",new Color(.95f,.70f,.16f));
            Cube("Ownership ribbon",root.transform,new Vector3(0,.57f,.39f),new Vector3(.62f,.14f,.06f),gold);
            for(int i=0;i<3;i++)Cube("Gold ingot",root.transform,new Vector3((i-1)*.22f,.91f,.04f),new Vector3(.20f,.13f,.3f),gold);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level27.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
    }
}

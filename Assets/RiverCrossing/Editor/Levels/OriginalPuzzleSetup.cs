using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class OriginalPuzzleSetup
    {
        public const string ScenePath="Assets/Scenes/Level01_TheOriginal.unity";
        public const string EnvironmentPath="Assets/RiverCrossing/Prefabs/RiverValley.prefab";
        [MenuItem("River Crossing/Levels/Create The Original and Shared Valley")]
        public static void Create()
        {
            if(EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode first.");
            if(File.Exists(ScenePath)) { Debug.Log("The Original already exists. Open it from Assets/Scenes."); return; }
            ReusableValleyArt.CreateTrees();
            var wolf=ReusableValleyArt.CreatePassenger("wolf");
            var sheep=ReusableValleyArt.CreatePassenger("sheep");
            var cabbage=ReusableValleyArt.CreatePassenger("cabbage");
            AddCargoSeat();
            var intro=SceneManager.GetSceneByPath(FirstCrossingSetup.ScenePath);
            if(!intro.isLoaded) intro=EditorSceneManager.OpenScene(FirstCrossingSetup.ScenePath,OpenSceneMode.Additive);
            SceneManager.SetActiveScene(intro);
            TutorialCrossing tutorial=null;
            foreach(var root in intro.GetRootGameObjects()) if(root.TryGetComponent(out TutorialCrossing found)) tutorial=found;
            if(tutorial==null) throw new System.InvalidOperationException("Intro controller is missing.");
            if(!File.Exists(EnvironmentPath)) MigrateEnvironment(tutorial,intro);
            tutorial.definition.nextLevelScene="Level01_TheOriginal"; EditorUtility.SetDirty(tutorial.definition);
            EditorSceneManager.MarkSceneDirty(intro); EditorSceneManager.SaveScene(intro);

            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive); SceneManager.SetActiveScene(scene);
            var environment=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(EnvironmentPath))).GetComponent<RiverEnvironment>();
            environment.ApplyLighting();
            var farmer=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Traveller.prefab"))).GetComponent<CrossingCharacter>();
            var boat=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Rowboat.prefab"))).GetComponent<CrossingBoat>();
            farmer.name="Farmer"; farmer.transform.position=environment.leftLanding.position; farmer.transform.rotation=Quaternion.Euler(0,90,0);
            boat.transform.position=environment.leftMooring.position;
            var definition=ScriptableObject.CreateInstance<RiverPuzzleDefinition>();
            definition.levelNumber=1; definition.completionId="Level2"; definition.displayTitle="THE ORIGINAL";
            definition.objective="Bring the farmer, wolf, sheep and cabbage to the right bank.";
            definition.boardingDuration=.95f; definition.crossingDuration=3.6f; definition.disembarkingDuration=.95f;
            definition.passengers=new[]
            {
                new PuzzlePassengerDefinition{id="wolf",displayName="Wolf",prefab=wolf},
                new PuzzlePassengerDefinition{id="sheep",displayName="Sheep",prefab=sheep},
                new PuzzlePassengerDefinition{id="cabbage",displayName="Cabbage",prefab=cabbage}
            };
            definition.unattendedRules=new[]
            {
                new UnattendedRule{predator="wolf",prey="sheep",explanation="Without the farmer, the wolf eats the sheep."},
                new UnattendedRule{predator="sheep",prey="cabbage",explanation="Without the farmer, the sheep eats the cabbage."}
            };
            AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/Level02.asset");
            var controller=new GameObject("Level 02 Controller",typeof(RiverPuzzleController)).GetComponent<RiverPuzzleController>();
            controller.definition=definition; controller.environment=environment; controller.traveller=farmer; controller.boat=boat;
            controller.levelCamera=environment.levelCamera; controller.river=environment.river;
            controller.leftLanding=environment.leftLanding; controller.rightLanding=environment.rightLanding;
            controller.leftMooring=environment.leftMooring; controller.rightMooring=environment.rightMooring;
            controller.music=environment.music; controller.ambience=environment.ambience;
            controller.passengers=new CrossingPassenger[3]; var slots=Group("Passenger bank positions");
            for(int i=0;i<3;i++)
            {
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(definition.passengers[i].prefab)).GetComponent<CrossingPassenger>();
                actor.leftSlot=Group(actor.id+" left slot",slots); actor.leftSlot.position=PassengerPosition(i,false);
                actor.rightSlot=Group(actor.id+" right slot",slots); actor.rightSlot.position=PassengerPosition(i,true);
                actor.transform.position=actor.leftSlot.position; controller.passengers[i]=actor;
            }
            var ui=new GameObject("Puzzle UI",typeof(UIDocument),typeof(PuzzleHud));
            ui.GetComponent<UIDocument>().panelSettings=AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/RiverCrossing/Levels/CrossingPanelSettings.asset");
            controller.hud=ui.GetComponent<PuzzleHud>();
            EditorSceneManager.SaveScene(scene,ScenePath); EditorSceneManager.CloseScene(intro,true);
            var builds=new List<EditorBuildSettingsScene>();
            foreach(var entry in EditorBuildSettings.scenes) if(entry.path!=ScenePath) builds.Add(entry);
            builds.Insert(Mathf.Min(2,builds.Count),new EditorBuildSettingsScene(ScenePath,true)); EditorBuildSettings.scenes=builds.ToArray();
            ConnectCatalog(); AssetDatabase.SaveAssets(); Selection.activeGameObject=controller.gameObject;
            Debug.Log("The Original created. Both levels share RiverValley, Traveller and Rowboat prefabs.");
        }
        private static Vector3 PassengerPosition(int index,bool right)
        {
            float[] z={-2.5f,1.9f,4.2f};
            float distance=index==1?9.2f:7.1f;
            return new Vector3(right?distance+.2f:-distance,.42f,z[index]);
        }
        [MenuItem("River Crossing/Levels/Refresh Original Passenger Staging")]
        public static void RefreshStaging()
        {
            if(EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode first.");
            var scene=EditorSceneManager.OpenScene(ScenePath);
            var controller=Object.FindFirstObjectByType<RiverPuzzleController>();
            for(int i=0;i<controller.passengers.Length;i++)
            {
                var actor=controller.passengers[i];
                actor.leftSlot.position=PassengerPosition(i,false); actor.rightSlot.position=PassengerPosition(i,true);
                actor.transform.position=actor.leftSlot.position;
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);
            }
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        }
        private static void AddCargoSeat()
        {
            const string path="Assets/RiverCrossing/Prefabs/Rowboat.prefab";
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var boat=root.GetComponent<CrossingBoat>();
                if(boat.cargoSeat==null)
                {
                    boat.cargoSeat=Group("One item cargo seat",boat.visuals); boat.cargoSeat.localPosition=new Vector3(.94f,.52f,0);
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static void MigrateEnvironment(TutorialCrossing tutorial,Scene scene)
        {
            var rig=Group("River Valley"); var environment=rig.gameObject.AddComponent<RiverEnvironment>();
            environment.levelCamera=tutorial.levelCamera; environment.river=tutorial.river;
            environment.leftLanding=tutorial.leftLanding; environment.rightLanding=tutorial.rightLanding;
            environment.leftMooring=tutorial.leftMooring; environment.rightMooring=tutorial.rightMooring;
            environment.music=tutorial.music; environment.ambience=tutorial.ambience;
            string[] names={"River environment","Distant valley","Crossing anchors","River audio","Afternoon sunlight","Crossing Camera"};
            foreach(var root in scene.GetRootGameObjects()) foreach(string name in names)
                if(root.name==name) root.transform.SetParent(rig,true);
            var replace=new List<Transform>();
            foreach(var child in rig.GetComponentsInChildren<Transform>()) if(child.name=="Low-poly tree") replace.Add(child);
            for(int i=0;i<replace.Count;i++)
            {
                var old=replace[i];
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(i%4==0?ReusableValleyArt.PinePath:ReusableValleyArt.BroadleafPath);
                var tree=((GameObject)PrefabUtility.InstantiatePrefab(prefab,old.parent)).transform;
                tree.position=old.position; tree.localScale=old.localScale;
                tree.rotation=Quaternion.Euler(0,(i*137)%360,0);
                if(Mathf.Abs(tree.position.x)<10&&tree.position.z>-4.7f&&tree.position.z<5.7f)
                    tree.position+=new Vector3(Mathf.Sign(tree.position.x)*3.2f,0,0);
                Object.DestroyImmediate(old.gameObject);
            }
            foreach(var child in rig.GetComponentsInChildren<Transform>())
                if(child.name=="River rock"&&Mathf.Abs(child.position.x)<8.5f&&Mathf.Abs(child.position.z)<5.7f)
                    child.position+=new Vector3(Mathf.Sign(child.position.x)*2.2f,0,0);
            PrefabUtility.SaveAsPrefabAssetAndConnect(rig.gameObject,EnvironmentPath,InteractionMode.AutomatedAction);
            tutorial.environment=environment;
        }
        private static void ConnectCatalog()
        {
            var catalog=ScriptableObject.CreateInstance<LevelCatalog>();
            catalog.levels=new[]
            {
                new LevelCatalogEntry{number=0,title="Introduction",sceneName="Level00_Introduction"},
                new LevelCatalogEntry{number=1,title="The Original",sceneName="Level01_TheOriginal"}
            };
            AssetDatabase.CreateAsset(catalog,"Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/LandingPage.unity",OpenSceneMode.Additive);
            foreach(var root in scene.GetRootGameObjects())
            {
                var landing=root.GetComponent<LandingPage>(); if(landing==null) continue;
                var serialized=new SerializedObject(landing); serialized.FindProperty("levelCatalog").objectReferenceValue=catalog;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorSceneManager.SaveScene(scene); EditorSceneManager.CloseScene(scene,true);
        }
    }
}

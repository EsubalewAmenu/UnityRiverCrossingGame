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
    public static class FamilySetup
    {
        public const string ScenePath="Assets/Scenes/Level04_FamilyTrip.unity";
        private const string Prefabs="Assets/RiverCrossing/Prefabs/";
        [MenuItem("River Crossing/Levels/Create Family Trip")]
        public static void Create()
        {
            if(EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode first.");

            if(File.Exists(ScenePath)) { EditorSceneManager.OpenScene(ScenePath); return; }
            var father=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"Husband.prefab"); var mother=AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"Wife.prefab"); var son=CreateSon();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var environment=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"RiverValley.prefab"))).GetComponent<RiverEnvironment>();
            environment.ApplyLighting();
            foreach(var child in environment.GetComponentsInChildren<Transform>())
            {
                if(!PrefabUtility.IsAnyPrefabInstanceRoot(child.gameObject)) continue;
                string asset=PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(child.gameObject);
                if((asset.EndsWith("BroadleafTree.prefab")||asset.EndsWith("PineTree.prefab"))&&Mathf.Abs(child.position.z)<11&&Mathf.Abs(child.position.x)<18)
                { var position=child.position; position.x=Mathf.Sign(position.x)*18; child.position=position; PrefabUtility.RecordPrefabInstancePropertyModifications(child); }
            }
            var boat=((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"Rowboat.prefab"))).GetComponent<CrossingBoat>();
            boat.transform.position=environment.leftMooring.position;
            var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            definition.levelNumber=4; definition.completionId="Level5"; definition.displayTitle="THE FAMILY TRIP";
            definition.objective="Bring the whole family safely to the right bank.";
            definition.boardingDuration=.85f; definition.crossingDuration=3.3f; definition.disembarkingDuration=.85f; definition.capacity=2; definition.weightCapacityKg=80;
            definition.people=new FerryPersonDefinition[4];
            var game=new GameObject("Level 4 Controller",typeof(PopulationCrossingController)).GetComponent<PopulationCrossingController>();
            game.definition=definition; game.environment=environment; game.boat=boat; game.people=new FerryPerson[4];
            game.levelCamera=environment.levelCamera; game.leftLanding=environment.leftLanding; game.rightLanding=environment.rightLanding;
            game.leftMooring=environment.leftMooring; game.rightMooring=environment.rightMooring; game.music=environment.music; game.ambience=environment.ambience; game.river=environment.river;
            var slots=Group("Passenger shore positions");
            for(int i=0;i<4;i++)
            {
                string id=new[]{"Dad","Mom","S1","S2"}[i]; int weight=i<2?80:40;
                var prefab=i==0?father:i==1?mother:son;
                definition.people[i]=new FerryPersonDefinition{id=id,role=FerryRole.Family,weightKg=weight,prefab=prefab};
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
                var color=i==0?new Color(.18f,.37f,.62f):i==1?new Color(.67f,.31f,.43f):i==2?new Color(.21f,.52f,.31f):new Color(.78f,.52f,.15f);
                var coupleMaterial=Material("FamilyClothes"+i,color);
                foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())
                    if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib")
                    { renderer.sharedMaterial=coupleMaterial; PrefabUtility.RecordPrefabInstancePropertyModifications(renderer); }
                actor.name=id; actor.id=id; actor.role=FerryRole.Family; actor.badge.text=id.ToUpperInvariant()+" "+weight+" kg";
                actor.badge.characterSize=.055f; actor.badge.transform.Find("Badge backing").localScale=new Vector3(1.4f,.34f,.02f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform.Find("Badge backing"));
                actor.transform.localScale=Vector3.one*(i<2?.78f:.58f); actor.Character.idleOffset=i*.63f;
                actor.leftSlot=Group(id+" left",slots); actor.rightSlot=Group(id+" right",slots);
                float x=i%2==0?7.2f:9.7f,z=i<2?2.2f:-2.6f;
                actor.leftSlot.position=new Vector3(-x,.43f,z); actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left); actor.FaceBadge(environment.levelCamera); game.people[i]=actor;
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor); PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform); PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge); PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/FamilyTrip.asset");
            var ui=new GameObject("Puzzle UI",typeof(UIDocument),typeof(PuzzleHud));
            ui.GetComponent<UIDocument>().panelSettings=AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/RiverCrossing/Levels/CrossingPanelSettings.asset"); game.hud=ui.GetComponent<PuzzleHud>();
            EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); builds.Insert(Mathf.Min(5,builds.Count),new EditorBuildSettingsScene(ScenePath,true)); EditorBuildSettings.scenes=builds.ToArray();
            var original=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/JealousHusbands.asset"); original.nextLevelScene="Level04_FamilyTrip"; EditorUtility.SetDirty(original);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels); entries.Add(new LevelCatalogEntry{number=4,title="The Family Trip",sceneName="Level04_FamilyTrip"}); catalog.levels=entries.ToArray(); EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets(); Debug.Log("FAMILY TRIP CREATED: four passengers, 80 kg limit, shared environment and controller.");
        }
        private static GameObject CreateSon()
        {
            string path=Prefabs+"Son.prefab";
            if(File.Exists(path))return AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var root=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"Husband.prefab"));root.name="Son";
            try
            {
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                {
                    if(renderer.name=="Beard"||renderer.name=="Neckerchief"||renderer.name=="Scarf knot")renderer.gameObject.SetActive(false);
                    if(renderer.name=="Expressive brow")renderer.transform.localScale*=.8f;
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);return AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
            finally{Object.DestroyImmediate(root);}
        }
        [MenuItem("River Crossing/Levels/Polish Family Badges")]
        public static void Polish()
        {
            if(EditorApplication.isPlaying)return;var scene=EditorSceneManager.OpenScene(ScenePath);var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)
            {
                if(person.id=="S1"||person.id=="S2")
                {
                    person.badge.text=person.id+"\n40 kg";person.badge.characterSize=.065f;
                    var backing=person.badge.transform.Find("Badge backing");backing.localScale=new Vector3(.85f,.65f,.02f);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);
                }
                Material shirt=null;foreach(var renderer in person.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Green shirt")shirt=renderer.sharedMaterial;
                foreach(var renderer in person.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Skirt"){renderer.sharedMaterial=shirt;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
            }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        }
    }
}

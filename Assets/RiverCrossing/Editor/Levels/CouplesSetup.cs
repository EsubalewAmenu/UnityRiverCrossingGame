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
    public static class CouplesSetup
    {
        public const string ScenePath="Assets/Scenes/Level03_JealousHusbands.unity";
        private const string Prefabs="Assets/RiverCrossing/Prefabs/";
        [MenuItem("River Crossing/Levels/Create Jealous Husbands")]
        public static void Create()
        {
            if(EditorApplication.isPlaying) throw new System.InvalidOperationException("Stop Play mode first.");
            LandscapeSettings();
            if(File.Exists(ScenePath)) { EditorSceneManager.OpenScene(ScenePath); return; }
            var missionary=PersonPrefab(true); var cannibal=PersonPrefab(false); AddSeat();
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
            definition.levelNumber=3; definition.completionId="Level4"; definition.displayTitle="THE JEALOUS HUSBANDS";
            definition.objective="Bring all six people safely to the right bank.";
            definition.boardingDuration=.85f; definition.crossingDuration=3.3f; definition.disembarkingDuration=.85f; definition.capacity=2; definition.jealousCouples=true;
            definition.people=new FerryPersonDefinition[6];
            var game=new GameObject("Level 3 Controller",typeof(PopulationCrossingController)).GetComponent<PopulationCrossingController>();
            game.definition=definition; game.environment=environment; game.boat=boat; game.people=new FerryPerson[6];
            game.levelCamera=environment.levelCamera; game.leftLanding=environment.leftLanding; game.rightLanding=environment.rightLanding;
            game.leftMooring=environment.leftMooring; game.rightMooring=environment.rightMooring; game.music=environment.music; game.ambience=environment.ambience; game.river=environment.river;
            var slots=Group("Passenger shore positions");
            for(int i=0;i<6;i++)
            {
                bool isMissionary=i<3; int number=i%3+1; string id=(isMissionary?"H":"W")+number;
                var prefab=isMissionary?missionary:cannibal;
                definition.people[i]=new FerryPersonDefinition{id=id,spouseId=(isMissionary?"W":"H")+number,role=isMissionary?FerryRole.Husband:FerryRole.Wife,prefab=prefab};
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
                var color=number==1?new Color(.16f,.42f,.70f):number==2?new Color(.74f,.31f,.18f):new Color(.49f,.28f,.65f);
                var coupleMaterial=Material("Couple"+number,color);
                foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())
                    if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib")
                    { renderer.sharedMaterial=coupleMaterial; PrefabUtility.RecordPrefabInstancePropertyModifications(renderer); }
                actor.name=(isMissionary?"Husband ":"Wife ")+number; actor.id=id; actor.badge.text=id;
                actor.transform.localScale=Vector3.one*.74f; actor.Character.idleOffset=i*.63f;
                actor.leftSlot=Group(id+" left",slots); actor.rightSlot=Group(id+" right",slots);
                float x=isMissionary?7.2f:9.8f,z=(number-2)*3.8f;
                actor.leftSlot.position=new Vector3(-x,.43f,z); actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left); actor.FaceBadge(environment.levelCamera); game.people[i]=actor;
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor); PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform); PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge); PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/JealousHusbands.asset");
            var ui=new GameObject("Puzzle UI",typeof(UIDocument),typeof(PuzzleHud));
            ui.GetComponent<UIDocument>().panelSettings=AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/RiverCrossing/Levels/CrossingPanelSettings.asset"); game.hud=ui.GetComponent<PuzzleHud>();
            EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); builds.Insert(Mathf.Min(4,builds.Count),new EditorBuildSettingsScene(ScenePath,true)); EditorBuildSettings.scenes=builds.ToArray();
            var original=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MissionariesAndCannibals.asset"); original.nextLevelScene="Level03_JealousHusbands"; EditorUtility.SetDirty(original);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels); entries.Add(new LevelCatalogEntry{number=3,title="The Jealous Husbands",sceneName="Level03_JealousHusbands"}); catalog.levels=entries.ToArray(); EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets(); Debug.Log("MISSIONARIES LEVEL CREATED: six people, shared boat and valley, landscape only.");
        }
        private static void LandscapeSettings()
        {
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait=false; PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
            PlayerSettings.allowedAutorotateToLandscapeLeft=true; PlayerSettings.allowedAutorotateToLandscapeRight=true;
            PlayerSettings.defaultScreenWidth=1280; PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.defaultIsNativeResolution=false; PlayerSettings.resizableWindow=false;
        }
        private static void AddSeat()
        {
            string path=Prefabs+"Rowboat.prefab"; var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var boat=root.GetComponent<CrossingBoat>();
                if(boat.companionSeat==null) { boat.companionSeat=Group("Second person seat",boat.visuals); boat.companionSeat.localPosition=new Vector3(-1.04f,-.16f,0); }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static GameObject PersonPrefab(bool missionary)
        {
            string name=missionary?"Husband":"Wife",path=Prefabs+name+".prefab";
            var root=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"Traveller.prefab")); root.name=name;
            try
            {
                var actor=root.GetComponent<CrossingCharacter>(); var person=root.AddComponent<FerryPerson>(); person.role=missionary?FerryRole.Husband:FerryRole.Wife;
                var cream=Material("MissionaryLinen",new Color(.88f,.86f,.70f));
                var blue=Material("MissionaryBlue",new Color(.12f,.35f,.54f));
                var red=Material("CannibalTerracotta",new Color(.67f,.23f,.14f));
                var dark=Material("TravellerCharcoal",new Color(.21f,.24f,.24f));
                var gold=Material("MissionaryPendant",new Color(.90f,.68f,.22f));
                var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    string n=renderer.name;
                    if(!missionary&&n=="Beard") { Object.DestroyImmediate(renderer.gameObject); continue; }
                    if(n=="Woven hat brim"||n=="Woven hat crown"||n=="Hat band") { Object.DestroyImmediate(renderer.gameObject); continue; }
                    if(n=="Green shirt"||n=="Sleeve") renderer.sharedMaterial=missionary?cream:red;
                    if(n=="Overall bib"||n=="Overall strap"||n=="Neckerchief"||n=="Scarf knot") renderer.sharedMaterial=missionary?blue:dark;
                    if(n=="Trouser leg") renderer.sharedMaterial=dark;
                }
                var detail=Group("Group clothing",actor.body);
                if(!missionary)
                {
                    var hair=Material("CoupleHair",new Color(.20f,.10f,.055f));
                    Shape("Hair bun",detail,new Vector3(0,2.13f,-.24f),new Vector3(.20f,.19f,.18f),round,hair);
                }
                var badge=new GameObject("Person badge",typeof(TextMesh)); badge.transform.SetParent(root.transform,false); badge.transform.localPosition=new Vector3(0,2.75f,0);
                var text=badge.GetComponent<TextMesh>(); text.text=missionary?"H":"W"; text.fontSize=64; text.characterSize=.075f; text.anchor=TextAnchor.MiddleCenter; text.fontStyle=FontStyle.Bold; text.color=Color.white;
                Shape("Badge backing",badge.transform,new Vector3(0,0,.025f),new Vector3(.50f,.30f,.02f),round,missionary?blue:red);
                person.badge=text;
                PrefabUtility.SaveAsPrefabAsset(root,path); return AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
            finally { Object.DestroyImmediate(root); }
        }

        [MenuItem("River Crossing/Levels/Polish Couple Characters")]
        public static void PolishCharacters()
        {
            var root=PrefabUtility.LoadPrefabContents(Prefabs+"Wife.prefab");
            try
            {
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>()) if(renderer.name=="Beard") Object.DestroyImmediate(renderer.gameObject);
                var actor=root.GetComponent<CrossingCharacter>();
                if(root.transform.Find("Body/Wife hair")==null)
                {
                    var hair=Material("CoupleHair",new Color(.20f,.10f,.055f));
                    var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
                    var group=Group("Wife hair",actor.body);
                    Shape("Hair back",group,new Vector3(0,1.98f,-.21f),new Vector3(.30f,.32f,.16f),round,hair);
                }
                PrefabUtility.SaveAsPrefabAsset(root,Prefabs+"Wife.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }
}

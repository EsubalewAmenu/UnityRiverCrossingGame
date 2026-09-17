using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class ScientistsAndSlimeSetup
    {
        public const string ScenePath="Assets/Scenes/Level19_ScientistsAndSlime.unity";
        [MenuItem("River Crossing/Levels/Create Scientists and Slime")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            definition.levelNumber=19;definition.completionId="Level20";definition.displayTitle="THE SCIENTISTS AND THE SLIME";
            definition.objective="Bring the scientists and slimes safely across.";definition.capacity=2;definition.capacityText="BOAT: 2 PASSENGERS";definition.counterLabel="PASSENGERS";
            definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
            definition.ruleText=new[]{"Carry up to 2 passengers. Only Scientists can row.","Where Scientists are present, Slimes must not outnumber them.","A bank with only Slimes is safe."};
            definition.helpText=new[]{"S1 and S2 are Scientists; L1 and L2 are Slimes.","Tap passengers to board or unload, then GO. Include a Scientist.","Keep both banks safe. Undo takes back a crossing."};
            definition.completionText="The scientists and their specimens are safely across.";
            definition.hintNudge="A Scientist can escort a Slime. Think about who brings the boat back.";
            definition.failureAdvice="Keep Slimes at or below the Scientist count, or leave no Scientists on that bank.";
            definition.outnumberingFailure="Slimes outnumber Scientists and consume them.";
            definition.people=new FerryPersonDefinition[4];game.definition=definition;game.name="Level 19 Controller";game.people=new FerryPerson[4];
            CreateScientist("Scientist","Husband");CreateScientist("ScientistWoman","Wife");CreateSlime();
            var slots=Group("Laboratory shore positions");string[] ids={"S1","S2","L1","L2"};
            for(int i=0;i<4;i++)
            {
                bool scientist=i<2;var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i==0?"Scientist":i==1?"ScientistWoman":"GelatinousSlime")+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
                actor.id=ids[i];actor.role=scientist?FerryRole.Missionary:FerryRole.Cannibal;actor.name=ids[i];actor.badge.text=ids[i];
                actor.transform.localScale=Vector3.one*(scientist?.82f:.95f);
                if(scientist)actor.Character.idleOffset=i*.63f;else actor.slimeRig.offset=i*.91f;
                actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);
                float x=scientist?7.3f:10.8f,z=3.1f-(i%2)*4.4f;
                actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                definition.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=!scientist,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);
                if(scientist)PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);else PrefabUtility.RecordPrefabInstancePropertyModifications(actor.slimeRig);
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/ScientistsAndSlime.asset");
            game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/OrcsAndGoblins.asset");previous.nextLevelScene="Level19_ScientistsAndSlime";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=19,title="The Scientists and the Slime",sceneName="Level19_ScientistsAndSlime"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
        }
        private static void CreateScientist(string name,string source)
        {
            string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
            var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+source+".prefab"));
            PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name=name;
            var coat=Material("ScientistLabCoat",new Color(.88f,.94f,.95f));var teal=Material("ScientistTeal",new Color(.12f,.40f,.46f));
            var glass=Material("ScientistGoggles",new Color(.20f,.65f,.74f));var rig=root.GetComponent<CrossingCharacter>();Transform head=null;
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            {
                if(r.name=="Neckerchief"||r.name=="Scarf knot"||r.name=="Overall strap"){Object.DestroyImmediate(r.gameObject);continue;}
                if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Overall bib"||r.name=="Skirt")r.sharedMaterial=coat;
                if(r.name=="Badge backing"||r.name=="Trouser leg")r.sharedMaterial=teal;
                if(r.name=="Head")head=r.transform;
            }
            Cube("Lab coat pocket",rig.body,new Vector3(.20f,1.26f,.27f),new Vector3(.17f,.18f,.035f),teal);
            Cube("Lab coat seam",rig.body,new Vector3(0,1.18f,.29f),new Vector3(.025f,.60f,.025f),teal);
            for(int side=-1;side<=1;side+=2)
            {
                var rim=Cube("Goggle frame",rig.body,new Vector3(side*.12f,1.99f,.285f),new Vector3(.23f,.17f,.025f),glass);rim.transform.SetParent(head,true);
                var lens=Cube("Goggle lens",rig.body,new Vector3(side*.12f,1.99f,.305f),new Vector3(.17f,.115f,.018f),coat);lens.transform.SetParent(head,true);
                var pupil=Cube("Goggle pupil",rig.body,new Vector3(side*.12f,1.99f,.32f),new Vector3(.045f,.075f,.01f),teal);pupil.transform.SetParent(head,true);
            }
            PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
        }
        private static void CreateSlime()
        {
            const string path="Assets/RiverCrossing/Prefabs/GelatinousSlime.prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
            var root=new GameObject("Gelatinous Slime");var actor=root.AddComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cannibal;
            var rig=root.AddComponent<FerrySlime>();actor.slimeRig=rig;rig.body=Group("Soft body",root.transform);rig.eyes=new Transform[2];
            var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
            var jelly=Material("SlimeJelly",new Color(.32f,.76f,.59f));jelly.SetFloat("_Smoothness",.65f);EditorUtility.SetDirty(jelly);
            var shine=Material("SlimeHighlight",new Color(.73f,.97f,.77f));var white=Material("SlimeEyes",new Color(.96f,1,.90f));var dark=Material("SlimePupils",new Color(.055f,.15f,.16f));
            Shape("Jelly dome",rig.body,new Vector3(0,.54f,0),new Vector3(.66f,.57f,.53f),round,jelly);
            Shape("Jelly base",rig.body,new Vector3(0,.15f,0),new Vector3(.77f,.18f,.61f),round,jelly);
            Shape("Jelly glint",rig.body,new Vector3(-.30f,.85f,.31f),new Vector3(.11f,.15f,.025f),round,shine);
            for(int side=-1;side<=1;side+=2)
            {
                var eye=Group("Slime eye",rig.body);eye.localPosition=new Vector3(side*.22f,.64f,.44f);rig.eyes[side<0?0:1]=eye;
                Shape("White",eye,Vector3.zero,new Vector3(.16f,.18f,.08f),round,white);
                Shape("Pupil",eye,new Vector3(.015f,-.015f,.073f),new Vector3(.075f,.09f,.025f),round,dark);
                Shape("Eye sparkle",eye,new Vector3(-.015f,.03f,.10f),new Vector3(.025f,.028f,.01f),round,white);
            }
            Shape("Small smile",rig.body,new Vector3(0,.37f,.515f),new Vector3(.12f,.04f,.02f),round,dark);
            var hit=root.AddComponent<BoxCollider>();hit.center=new Vector3(0,.60f,0);hit.size=new Vector3(1.5f,1.2f,1.2f);
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab").GetComponent<FerryPerson>();
            actor.badge=Object.Instantiate(source.badge,root.transform);actor.badge.name="Slime badge";actor.badge.transform.localPosition=new Vector3(0,1.60f,0);actor.badge.text="L1";
            actor.badge.transform.Find("Badge backing").GetComponent<Renderer>().sharedMaterial=Material("SlimeBadge",new Color(.10f,.37f,.27f));
            PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
        }
    }
}

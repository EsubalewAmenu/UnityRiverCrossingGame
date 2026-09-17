using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class OrcsAndGoblinsSetup
    {
        public const string ScenePath="Assets/Scenes/Level18_OrcsAndGoblins.unity";
        [MenuItem("River Crossing/Levels/Create Orcs and Goblins")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            definition.levelNumber=18;definition.completionId="Level19";definition.displayTitle="ORCS AND GOBLINS";
            definition.objective="Bring both clans safely across.";definition.capacity=3;
            definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
            definition.ruleText=new[]{"Carry up to 3. Only Orcs and the Goblin Chief can row.","Where Orcs are present, Goblins must not outnumber them.","The Chief counts as a Goblin. A bank with only Goblins is safe."};
            definition.helpText=new[]{"O1–O4 are Orcs; Chief and G1–G3 are Goblins.","Tap passengers to board, then GO. Include an Orc or the Chief.","Keep both banks safe. Undo takes back a crossing."};
            definition.completionText="Both clans made it across in peace.";definition.counterLabel="PASSENGERS";
            definition.hintNudge="The Chief can ferry Goblins without an Orc. Count the Chief as a Goblin on each bank.";
            definition.failureAdvice="Keep Goblins at or below the Orc count, or leave no Orcs on that bank.";
            definition.outnumberingFailure="Goblins outnumber Orcs and a fight breaks out.";
            definition.people=new FerryPersonDefinition[8];game.definition=definition;game.name="Level 18 Controller";game.people=new FerryPerson[8];
            CreateClanPrefab("Orc",true,false);CreateClanPrefab("Goblin",false,false);CreateClanPrefab("GoblinChief",false,true);
            var slots=Group("Clan shore positions");string[] ids={"O1","O2","O3","O4","Chief","G1","G2","G3"};
            for(int i=0;i<8;i++)
            {
                bool orc=i<4;var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(orc?"Orc":i==4?"GoblinChief":"Goblin")+".prefab");
                var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
                actor.id=ids[i];actor.role=orc?FerryRole.Missionary:FerryRole.Cannibal;actor.name=ids[i];actor.badge.text=ids[i];
                actor.transform.localScale=Vector3.one*(orc?.72f:.60f);actor.Character.idleOffset=i*.63f;
                actor.badge.characterSize=i==4?.080f:.065f;
                var backing=actor.badge.transform.Find("Badge backing");backing.localScale=new Vector3(i==4?1.6f:1.15f,.38f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);
                actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);
                float x=orc?7.1f:9.3f,z=5.6f-(i%4)*2.4f;
                actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);
                actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                definition.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=i>=5,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/OrcsAndGoblins.asset");
            game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/NuclearFamily.asset");previous.nextLevelScene="Level18_OrcsAndGoblins";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=18,title="Orcs and Goblins",sceneName="Level18_OrcsAndGoblins"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
        }

        // Keep the shared animated skeleton and oar reach; only author different visual parts.
        private static void CreateClanPrefab(string name,bool orc,bool chief)
        {
            string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";
            if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
            var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab"));
            PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name=name;
            var skin=Material(orc?"OrcJade":"GoblinLime",orc?new Color(.25f,.48f,.32f):new Color(.53f,.68f,.24f));
            var cloth=Material(orc?"OrcLeather":chief?"GoblinChiefPurple":"GoblinRust",orc?new Color(.28f,.21f,.16f):chief?new Color(.39f,.20f,.50f):new Color(.60f,.27f,.13f));
            var steel=Material("OrcSteel",new Color(.32f,.40f,.43f));var gold=Material("GoblinChiefGold",new Color(.95f,.64f,.16f));var ivory=Material("OrcIvory",new Color(.94f,.88f,.67f));
            Transform head=null;
            foreach(var r in root.GetComponentsInChildren<MeshRenderer>())
            {
                string n=r.name;
                if(n=="Beard"||n=="Hair"||n=="Ear"||n=="Neckerchief"||n=="Scarf knot"||n=="Overall strap"){Object.DestroyImmediate(r.gameObject);continue;}
                if(n=="Head"||n=="Nose"||n=="Forearm"||n=="Hand")r.sharedMaterial=skin;
                if(n=="Head")head=r.transform;
                if(n=="Green shirt"||n=="Sleeve"||n=="Overall bib"||n=="Trouser leg"||n=="Badge backing")r.sharedMaterial=cloth;
                if(!orc&&n=="Nose")r.transform.localScale=new Vector3(.085f,.08f,.14f);
            }
            var rig=root.GetComponent<CrossingCharacter>();var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");var cone=Cone();
            for(int side=-1;side<=1;side+=2)
            {
                var ear=Shape("Pointed ear",rig.body,new Vector3(side*.29f,1.97f,0),new Vector3(.105f,orc?.26f:.37f,.08f),cone,skin);
                ear.transform.localRotation=Quaternion.Euler(0,0,-side*65);
                if(orc)
                {
                    var tusk=Shape("Tusk",rig.body,new Vector3(side*.17f,1.72f,.27f),new Vector3(.05f,.19f,.05f),cone,ivory);tusk.transform.SetParent(head,true);
                    Shape("Shoulder armor",side<0?rig.leftArm:rig.rightArm,new Vector3(0,-.05f,0),new Vector3(.24f,.16f,.24f),mesh,steel);
                }
            }
            if(chief)
            {
                var band=Shape("Chief crown",rig.body,new Vector3(0,2.20f,0),new Vector3(.32f,.08f,.30f),mesh,gold);band.transform.SetParent(head,true);
                for(int i=-1;i<=1;i++){var point=Shape("Crown point",rig.body,new Vector3(i*.21f,2.23f,.15f),new Vector3(.07f,i==0?.25f:.18f,.07f),cone,gold);point.transform.SetParent(head,true);}
            }
            PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
        }
    }
}

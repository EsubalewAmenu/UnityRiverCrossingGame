using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class VampireHuntersSetup
 {
  public const string ScenePath="Assets/Scenes/Level24_VampireHunters.unity";
  [MenuItem("River Crossing/Levels/Create Vampire Hunters")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=24;definition.completionId="Level25";definition.maxTrips=0;definition.displayTitle="VAMPIRE HUNTERS";definition.objective="Bring everyone and the sealed relic across.";definition.capacity=2;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[7];
   definition.capacityText="BOAT: 2 SEATS (RELIC USES 1)";definition.counterLabel="PEOPLE / CARGO";
   definition.ruleText=new[]{"Vampires must not outnumber Hunters on banks with Hunters.","Only Hunters and the Master Vampire (MV) can row.","The relic takes one seat and must cross with a Hunter.","Cargo does not count as either faction. Vampire-only banks are safe."};
   definition.helpText=new[]{"H1-H3 are Hunters; MV is the Master Vampire; V1-V2 cannot row.","The relic is safe on either bank, but only a Hunter can carry it across."};
   definition.cargoEscortRules=new[]{new CargoEscortRule{cargoId="Relic",escortIds=new[]{"H1","H2","H3"},explanation="The relic must cross with a Hunter."}};
   definition.completionText="Everyone and the sealed relic are safely across.";definition.hintNudge="Keep both banks safe, and reserve a Hunter to ferry the relic.";definition.failureAdvice="Keep Hunters from being outnumbered. The Master Vampire can row, but cannot carry the relic.";definition.outnumberingFailure="Vampires outnumber Hunters and turn them into Vampires.";
   game.definition=definition;game.name="Level 24 Controller";game.people=new FerryPerson[7];var slots=Group("Hunter and vampire shore positions");
   string[] ids={"H1","H2","H3","MV","V1","V2","Relic"},prefabs={"VampireHunter","VampireHunterWoman","VampireHunter","MasterVampire","Vampire","VampireWoman","SealedRelic"};
   CreateCharacter("VampireHunter","Husband",true,false);CreateCharacter("VampireHunterWoman","Wife",true,false);CreateCharacter("MasterVampire","Husband",false,true);CreateCharacter("Vampire","Husband",false,false);CreateCharacter("VampireWoman","Wife",false,false);CreateRelic();
   for(int i=0;i<7;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=i==6?FerryRole.Cargo:i<3?FerryRole.Missionary:FerryRole.Cannibal;root.name=ids[i];root.transform.localScale=Vector3.one*.68f;if(!actor.isCargo)actor.Character.idleOffset=i*.63f;
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=.058f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==6?2f:i==3?1.45f:1.15f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i==6?7.4f:i<3?7.2f:9.4f,z=i==6?-4.8f:4.4f-(i%3)*3.1f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=i>=4,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);if(!actor.isCargo)PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/VampireHunters.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TwoRafts.asset");previous.nextLevelScene="Level24_VampireHunters";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=24,minimumScore=15,title="The Vampire Hunters",sceneName="Level24_VampireHunters"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static void CreateCharacter(string name,string source,bool hunter,bool master)
  {
   string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+source+".prefab"));PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name=name;
   var cloth=Material(hunter?"HunterLeather":master?"MasterVampireCrimson":"VampirePurple",hunter?new Color(.31f,.38f,.20f):master?new Color(.50f,.06f,.10f):new Color(.23f,.10f,.35f));
   var pale=Material("VampirePale",new Color(.78f,.81f,.83f));var gold=Material("HunterBrass",new Color(.86f,.67f,.28f));
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Skirt"||r.name=="Overall bib"||r.name=="Badge backing")r.sharedMaterial=cloth;if(!hunter&&(r.name=="Head"||r.name=="Hand"||r.name=="Nose"||r.name=="Ear"))r.sharedMaterial=pale;}
   var rig=root.GetComponent<CrossingCharacter>();
   if(hunter){Cube("Hunter belt",rig.body,new Vector3(0,1.0f,.29f),new Vector3(.57f,.13f,.12f),gold);Cube("Relic insignia",rig.body,new Vector3(.17f,1.39f,.33f),new Vector3(.12f,.20f,.025f),gold);}
   else{Cube("Vampire cape",rig.body,new Vector3(0,1.04f,-.28f),new Vector3(.75f,.98f,.06f),cloth);Cube("High cape collar",rig.body,new Vector3(0,1.62f,-.15f),new Vector3(.65f,.24f,.12f),cloth);if(master)Cube("Master medallion",rig.body,new Vector3(0,1.42f,.33f),new Vector3(.18f,.18f,.04f),gold);}
   PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
  static void CreateRelic()
  {
   const string path="Assets/RiverCrossing/Prefabs/SealedRelic.prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=new GameObject("Sealed relic",typeof(FerryPerson),typeof(BoxCollider));var actor=root.GetComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;actor.seatOffset=new Vector3(0,.38f,0);
   var wood=Material("RelicChestWood",new Color(.30f,.15f,.09f));var gold=Material("RelicChestGold",new Color(.95f,.72f,.25f));
   Cube("Chest",root.transform,new Vector3(0,.38f,0),new Vector3(.95f,.65f,.62f),wood);Cube("Lid",root.transform,new Vector3(0,.73f,0),new Vector3(1,.12f,.67f),wood);
   foreach(float x in new[]{-.32f,.32f})Cube("Gold binding",root.transform,new Vector3(x,.40f,0),new Vector3(.07f,.76f,.68f),gold);Cube("Sealed clasp",root.transform,new Vector3(0,.54f,.34f),new Vector3(.18f,.25f,.05f),gold);
   var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab").GetComponent<FerryPerson>();actor.badge=Object.Instantiate(source.badge,root.transform);actor.badge.transform.localPosition=new Vector3(0,1.5f,0);actor.badge.text="RELIC";actor.badge.transform.Find("Badge backing").GetComponent<Renderer>().sharedMaterial=wood;
   var hit=root.GetComponent<BoxCollider>();hit.center=new Vector3(0,.42f,0);hit.size=new Vector3(1,.85f,.7f);PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
 }
}

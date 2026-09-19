using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class MasterAndApprenticesSetup
 {
  public const string ScenePath="Assets/Scenes/Level22_MasterAndApprentices.unity";
  [MenuItem("River Crossing/Levels/Create Master and Apprentices")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=22;definition.completionId="Level23";definition.maxTrips=0;definition.displayTitle="THE MASTER AND APPRENTICES";definition.objective="Bring the Masters and Apprentices safely across.";definition.capacity=2;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[6];
   definition.ruleText=new[]{"The boat carries 1 or 2 people.","Apprentices must not outnumber Masters on banks with Masters.","An Apprentices-only bank is safe.","Only Masters and the Senior Apprentice (SA) can row."};
   definition.helpText=new[]{"M1-M3 are Masters; SA is Senior; A1 and A2 are junior Apprentices.","The Senior counts as an Apprentice, but can row. Juniors need a rower."};
   definition.completionText="All Masters and Apprentices are safely across.";definition.hintNudge="The Senior can return alone. Keep a rower available and count Apprentices on both banks.";definition.failureAdvice="Keep Apprentices at or below the Master count, or leave no Masters on that bank.";definition.outnumberingFailure="Apprentices outnumber Masters and start a fight.";
   game.definition=definition;game.name="Level 22 Controller";game.people=new FerryPerson[6];var slots=Group("Academy shore positions");
   string[] ids={"M1","M2","M3","SA","A1","A2"},prefabs={"AcademyMaster","AcademyMasterWoman","AcademyMaster","SeniorApprentice","JuniorApprentice","JuniorApprenticeWoman"};
   CreateAcademyPrefab("AcademyMaster","Husband",true,false);CreateAcademyPrefab("AcademyMasterWoman","Wife",true,false);CreateAcademyPrefab("SeniorApprentice","Husband",false,true);CreateAcademyPrefab("JuniorApprentice","Husband",false,false);CreateAcademyPrefab("JuniorApprenticeWoman","Wife",false,false);
   for(int i=0;i<6;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=i<3?FerryRole.Missionary:FerryRole.Cannibal;root.name=ids[i];root.transform.localScale=Vector3.one*.68f;actor.Character.idleOffset=i*.63f;
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=.058f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==3?1.45f:1.15f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i<3?7.2f:9.4f,z=4.4f-(i%3)*3.1f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=i>=4,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/MasterAndApprentices.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TimedMission.asset");previous.nextLevelScene="Level22_MasterAndApprentices";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=22,minimumScore=13,title="The Master and Apprentices",sceneName="Level22_MasterAndApprentices"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static void CreateAcademyPrefab(string name,string source,bool master,bool senior)
  {
   string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+source+".prefab"));PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name=name;
   var cloth=Material(master?"AcademyMasterIndigo":senior?"AcademySeniorAmber":"AcademyJuniorTeal",master?new Color(.24f,.16f,.46f):senior?new Color(.78f,.43f,.12f):new Color(.10f,.43f,.40f));
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Skirt"||r.name=="Overall bib"||r.name=="Badge backing")r.sharedMaterial=cloth;
   var rig=root.GetComponent<CrossingCharacter>();var gold=Material("AcademyGold",new Color(.95f,.77f,.28f));var cream=Material("AcademyCream",new Color(.90f,.86f,.69f));
   Cube("Academy sash",rig.body,new Vector3(0,1.02f,.32f),new Vector3(.54f,.11f,.04f),master||senior?gold:cream);
   for(int i=0;i<(master?3:senior?2:1);i++)Cube("Rank stripe",rig.body,new Vector3(.18f,1.25f+i*.08f,.33f),new Vector3(.15f,.035f,.025f),gold);
   if(master)Cube("Master collar",rig.body,new Vector3(0,1.52f,.30f),new Vector3(.43f,.09f,.055f),cream);
   PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
 }
}

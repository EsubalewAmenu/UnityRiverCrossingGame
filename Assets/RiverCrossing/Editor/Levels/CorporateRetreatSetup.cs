using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class CorporateRetreatSetup
 {
  public const string ScenePath="Assets/Scenes/Level16_CorporateRetreat.unity";
  [MenuItem("River Crossing/Levels/Create Corporate Retreat")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=16;definition.completionId="Level17";definition.displayTitle="THE CORPORATE RETREAT";definition.objective="Bring the whole team safely across.";definition.capacity=2;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[6];
   definition.ruleText=new[]{"Where managers are present, developers must not outnumber them.","A bank with no managers is safe.","Only managers and the senior developer (SD) can row."};definition.helpText=new[]{"M1–M3 are managers; SD is senior; JD1 and JD2 are juniors.","Tap up to two people, then GO. Juniors need a rower.","Count all developers on both banks. Undo takes back a crossing."};definition.completionText="The whole team made it across.";definition.hintNudge="The senior developer can return alone. Juniors need a manager or the senior to row.";definition.failureAdvice="Keep developers at or below the manager count, or leave no managers on that bank.";definition.outnumberingFailure="Developers outnumber Managers and unionize.";
   game.definition=definition;game.name="Level 16 Controller";game.people=new FerryPerson[6];var slots=Group("Team shore positions");
   string[] ids={"M1","M2","M3","SD","JD1","JD2"},prefabs={"Manager","ManagerWoman","Manager","SeniorDeveloper","Developer","DeveloperWoman"};
   CreateOfficePrefab("Manager","Husband",true,false);CreateOfficePrefab("ManagerWoman","Wife",true,false);CreateOfficePrefab("SeniorDeveloper","Husband",false,true);CreateOfficePrefab("Developer","Husband",false,false);CreateOfficePrefab("DeveloperWoman","Wife",false,false);
   for(int i=0;i<6;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=i<3?FerryRole.Missionary:FerryRole.Cannibal;root.name=ids[i];root.transform.localScale=Vector3.one*.68f;actor.Character.idleOffset=i*.63f;
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=.058f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==3?1.45f:1.15f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i<3?7.2f:9.4f,z=4.4f-(i%3)*3.1f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=i>=4,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/CorporateRetreat.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/JealousyIntensifies.asset");previous.nextLevelScene="Level16_CorporateRetreat";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=16,title="The Corporate Retreat",sceneName="Level16_CorporateRetreat"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static void CreateOfficePrefab(string name,string source,bool manager,bool senior)
  {
   string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+source+".prefab"));root.name=name;
   var cloth=Material(manager?"CorporateNavy":senior?"CorporateSeniorAmber":"CorporateDeveloperTeal",manager?new Color(.18f,.28f,.44f):senior?new Color(.70f,.43f,.13f):new Color(.16f,.53f,.48f));
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Skirt"||r.name=="Overall bib"||r.name=="Badge backing"){r.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
   var rig=root.GetComponent<CrossingCharacter>();var accent=Material("CorporateIDCream",new Color(.89f,.92f,.84f));Cube(manager?"Office tie":"ID lanyard",rig.body,new Vector3(0,1.28f,.30f),new Vector3(.075f,.37f,.03f),accent);if(!manager)Cube("Employee ID",rig.body,new Vector3(0,1.05f,.32f),new Vector3(.18f,.14f,.025f),accent);
   PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
 }
}

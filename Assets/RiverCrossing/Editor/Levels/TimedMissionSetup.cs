using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class TimedMissionSetup
 {
  public const string ScenePath="Assets/Scenes/Level21_TimedMission.unity";
  [MenuItem("River Crossing/Levels/Create Timed Mission")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=21;definition.completionId="Level22";definition.maxTrips=11;definition.displayTitle="THE TIMED MISSION";definition.objective="Bring all six across within 11 trips.";definition.capacity=2;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[6];
   definition.ruleText=new[]{"Carry 1 or 2 people. Everyone can row.","Agents must not outnumber Spies on either bank with Spies.","A bank with no Spies is safe.","Finish within 11 trips, including returns. Otherwise the boat self-destructs."};
   definition.helpText=new[]{"S1-S3 are Spies; A1-A3 are enemy Agents.","Tap passengers to board, then GO. Every crossing uses one trip."};
   definition.completionText="All six are across. Self-destruct disarmed!";definition.hintNudge="Every trip counts. Keep both banks safe and plan the return passenger.";definition.failureAdvice="Finish in 11 trips and never leave Spies outnumbered. Undo a trip or restart.";definition.outnumberingFailure="Agents outnumber Spies. The mission is compromised.";
   game.definition=definition;game.name="Level 21 Controller";game.people=new FerryPerson[6];var slots=Group("Mission shore positions");
   string[] ids={"S1","S2","S3","A1","A2","A3"},prefabs={"MissionSpy","MissionSpyWoman","MissionSpy","EnemyAgent","EnemyAgentWoman","EnemyAgent"};
   CreateOfficePrefab("MissionSpy","Husband",true,false);CreateOfficePrefab("MissionSpyWoman","Wife",true,false);CreateOfficePrefab("EnemyAgent","Husband",false,false);CreateOfficePrefab("EnemyAgentWoman","Wife",false,false);
   for(int i=0;i<6;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=i<3?FerryRole.Missionary:FerryRole.Cannibal;root.name=ids[i];root.transform.localScale=Vector3.one*.68f;actor.Character.idleOffset=i*.63f;
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=.058f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==3?1.45f:1.15f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i<3?7.2f:9.4f,z=4.4f-(i%3)*3.1f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=false,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/TimedMission.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/HeavyFamily.asset");previous.nextLevelScene="Level21_TimedMission";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=21,minimumScore=11,title="The Timed Mission",sceneName="Level21_TimedMission"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static void CreateOfficePrefab(string name,string source,bool manager,bool senior)
  {
   string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+source+".prefab"));PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name=name;
   var cloth=Material(manager?"MissionSpyNavy":"MissionEnemyBurgundy",manager?new Color(.07f,.15f,.25f):new Color(.48f,.10f,.14f));
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Skirt"||r.name=="Overall bib"||r.name=="Badge backing"||r.name=="Trouser leg")r.sharedMaterial=cloth;
   var rig=root.GetComponent<CrossingCharacter>();var accent=Material("MissionSilver",new Color(.76f,.86f,.90f));var dark=Material("MissionGlasses",new Color(.025f,.035f,.05f));
   Transform head=null;foreach(var t in root.GetComponentsInChildren<Transform>())if(t.name=="Head"){head=t;break;}
   if(head!=null){var glasses=Cube(manager?"Sunglasses":"Agent visor",rig.body,new Vector3(0,1.99f,.31f),new Vector3(.47f,manager?.12f:.20f,.045f),dark);glasses.transform.SetParent(head,true);var ear=Cube("Radio earpiece",rig.body,new Vector3(.30f,1.98f,0),new Vector3(.10f,.17f,.12f),accent);ear.transform.SetParent(head,true);}
   Cube(manager?"Silver tie":"Agent insignia",rig.body,new Vector3(0,1.28f,.32f),new Vector3(manager?.075f:.20f,manager?.37f:.12f,.035f),accent);
   PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
 }
}

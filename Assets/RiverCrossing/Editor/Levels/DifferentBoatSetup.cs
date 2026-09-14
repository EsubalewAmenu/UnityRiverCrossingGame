using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class DifferentBoatSetup
 {
  public const string ScenePath="Assets/Scenes/Level06_ADifferentBoat.unity";
  [MenuItem("River Crossing/Levels/Save Different Boat Definition")]
  public static void SaveDefinition()
  {
   if(EditorApplication.isPlaying)return;EditorSceneManager.OpenScene(ScenePath);var game=Object.FindFirstObjectByType<PopulationCrossingController>();
   for(int i=0;i<game.people.Length;i++){var p=game.people[i];game.Puzzle.people[i]=new FerryPersonDefinition{id=p.id,role=p.role,prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(p.gameObject))};}
   EditorUtility.SetDirty(game.Puzzle);AssetDatabase.SaveAssets();
  }
  [MenuItem("River Crossing/Levels/Create A Different Boat")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level02_MissionariesAndCannibals.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=Object.Instantiate(game.Puzzle);definition.name="ADifferentBoat";definition.levelNumber=6;definition.completionId="Level7";definition.displayTitle="A DIFFERENT BOAT";definition.objective="Bring four missionaries and four cannibals safely to the right bank.";definition.capacity=3;definition.nextLevelScene="";definition.people=new FerryPersonDefinition[8];
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/ADifferentBoat.asset");game.definition=definition;game.name="Level 6 Controller";game.people=new FerryPerson[8];
   var slots=Group("Eight passenger shore positions");
   for(int i=0;i<8;i++)
   {
    bool missionary=i<4;int n=i%4;string id=(missionary?"M":"C")+(n+1);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(missionary?"Missionary":"Cannibal")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.transform.localScale=Vector3.one*.64f;actor.Character.idleOffset=i*.63f;
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=5.6f-n*2.4f,x=missionary?7.1f:9.1f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   // A prefab variant stretches only the hull and floorboards; rower/oar geometry stays shared.
   var boat=game.boat;boat.name="Three-person rowboat";
   foreach(var t in boat.visuals.GetComponentsInChildren<Transform>())if(t.name=="Open wooden hull"||t.name=="Floorboard"){var scale=t.localScale;scale.x*=1.4f;t.localScale=scale;PrefabUtility.RecordPrefabInstancePropertyModifications(t);}
   boat.companionSeat.localPosition=new Vector3(-1.12f,-.16f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(boat.companionSeat);
   var third=Group("Third person seat",boat.visuals);third.localPosition=new Vector3(.95f,-.16f,0);boat.extraPassengerSeats=new[]{third};PrefabUtility.RecordPrefabInstancePropertyModifications(boat);
   var variant=PrefabUtility.SaveAsPrefabAsset(boat.gameObject,"Assets/RiverCrossing/Prefabs/ThreePersonRowboat.prefab");var position=boat.transform.position;Object.DestroyImmediate(boat.gameObject);game.boat=((GameObject)PrefabUtility.InstantiatePrefab(variant)).GetComponent<CrossingBoat>();game.boat.transform.position=position;PrefabUtility.RecordPrefabInstancePropertyModifications(game.boat.transform);
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/BridgeAndTorch.asset");bridge.nextLevelScene="Level06_ADifferentBoat";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=6,title="A Different Boat",sceneName="Level06_ADifferentBoat"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
 }
}

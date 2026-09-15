using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class WeightWatchersSetup
 {
  public const string ScenePath="Assets/Scenes/Level09_WeightWatchers.unity";
  [MenuItem("River Crossing/Levels/Create Weight Watchers")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var bag=CreateBag();var girl=CreateGirl();var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var p in game.people)Object.DestroyImmediate(p.gameObject);
   var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();d.levelNumber=9;d.completionId="Level10";d.displayTitle="WEIGHT WATCHERS";d.objective="Bring the family and bag safely across.";d.weightCapacityKg=100;d.capacity=2;d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
   d.ruleText=new[]{"Raft limit: 100 kg, including the bag.","Father, Mother, Boy and Girl can row.","The bag cannot cross alone."};d.helpText=new[]{"Tap people or the bag to load. Tap again to unload.","Keep the total at 100 kg or less, then press GO.","Plan a rower for each return trip. Undo restores a crossing."};d.counterLabel="FAMILY & BAG";d.completionText="The family and bag are safely across.";d.hintNudge="The children fit together. Plan who returns the raft after each parent crosses.";
   game.definition=d;game.name="Level 9 Controller";game.people=new FerryPerson[5];d.people=new FerryPersonDefinition[5];var slots=Group("Family and bag shore slots");string[] ids={"Father","Mother","Boy","Girl","Bag"};int[] weights={90,80,60,40,20};
   for(int i=0;i<5;i++)
   {
    var prefab=i==4?bag:i==3?girl:AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i==0?"Husband":i==1?"Wife":"Son")+".prefab");var p=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();p.id=ids[i];p.name=ids[i];p.role=FerryRole.Family;p.transform.localScale=Vector3.one*(i<2?.78f:i<4?.58f:1f);
    if(!p.isCargo)p.Character.idleOffset=i*.63f;p.badge.text=ids[i].ToUpperInvariant()+"\n"+weights[i]+" kg";p.badge.characterSize=i<2?.057f:i<4?.072f:.052f;var backing=p.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i<2?1.45f:1.1f,.65f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    p.leftSlot=Group(ids[i]+" left",slots);p.rightSlot=Group(ids[i]+" right",slots);float x=i==4?7.5f:i%2==0?7.6f:9.5f,z=i==4?-3.3f:i<2?3.6f:0f;p.leftSlot.position=new Vector3(-x,.43f,z);p.rightSlot.position=new Vector3(x,.43f,z);p.Place(RiverBank.Left);p.FaceBadge(game.environment.levelCamera);game.people[i]=p;
    d.people[i]=new FerryPersonDefinition{id=ids[i],role=FerryRole.Family,weightKg=weights[i],cannotRow=i==4,prefab=prefab};PrefabUtility.RecordPrefabInstancePropertyModifications(p);PrefabUtility.RecordPrefabInstancePropertyModifications(p.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(p.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(p.badge.transform);if(!p.isCargo)PrefabUtility.RecordPrefabInstancePropertyModifications(p.Character);
   }
   var boat=game.boat;boat.name="Wooden raft";foreach(var t in boat.visuals.GetComponentsInChildren<Transform>())if(t.name=="Open wooden hull"||t.name=="Floorboard"||t.name=="Bench"){t.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);}
   var wood=Material("RaftTimber",new Color(.43f,.28f,.13f));var rope=Material("RaftRope",new Color(.23f,.16f,.09f));var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
   for(int i=0;i<7;i++)Shape("Timber log",boat.visuals,new Vector3(0,.03f,-.72f+i*.24f),new Vector3(1.55f,.13f,.125f),round,wood);
   for(int i=-1;i<=1;i+=2)Cube("Rope binding",boat.visuals,new Vector3(i*.8f,.17f,0),new Vector3(.055f,.035f,1.72f),rope);
   for(int side=-1;side<=1;side+=2)Cube("Oar support "+side,boat.visuals,new Vector3(.38f,.35f,side*.51f),new Vector3(.12f,.46f,.12f),wood);
   var raft=PrefabUtility.SaveAsPrefabAsset(boat.gameObject,"Assets/RiverCrossing/Prefabs/WoodenRaft.prefab");var pos=boat.transform.position;Object.DestroyImmediate(boat.gameObject);game.boat=((GameObject)PrefabUtility.InstantiatePrefab(raft)).GetComponent<CrossingBoat>();game.boat.transform.position=pos;PrefabUtility.RecordPrefabInstancePropertyModifications(game.boat.transform);
   AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/WeightWatchers.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TheBully.asset");previous.nextLevelScene="Level09_WeightWatchers";EditorUtility.SetDirty(previous);var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=9,title="Weight Watchers",sceneName="Level09_WeightWatchers"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static GameObject CreateBag()
  {
   const string path="Assets/RiverCrossing/Prefabs/CargoBag.prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null)return existing;
   var root=new GameObject("Cargo bag",typeof(FerryPerson),typeof(BoxCollider));var p=root.GetComponent<FerryPerson>();p.isCargo=true;p.seatOffset=new Vector3(0,.38f,0);var collider=root.GetComponent<BoxCollider>();collider.center=new Vector3(0,.5f,0);collider.size=new Vector3(.9f,1,.7f);var cloth=Material("BagCanvas",new Color(.64f,.43f,.20f));var tie=Material("BagTie",new Color(.26f,.16f,.07f));var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");Shape("Canvas sack",root.transform,new Vector3(0,.4f,0),new Vector3(.44f,.41f,.325f),round,cloth);Shape("Gathered opening",root.transform,new Vector3(0,.86f,0),new Vector3(.2f,.125f,.18f),round,cloth);Cube("Tied cord",root.transform,new Vector3(0,.76f,0),new Vector3(.43f,.055f,.36f),tie);
   var badge=new GameObject("Cargo badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,1.5f,0);p.badge=badge.GetComponent<TextMesh>();p.badge.anchor=TextAnchor.MiddleCenter;p.badge.fontSize=64;p.badge.color=Color.white;Cube("Badge backing",badge.transform,new Vector3(0,0,.03f),new Vector3(1.1f,.65f,.02f),tie);var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
  }
  static GameObject CreateGirl()
  {
   const string path="Assets/RiverCrossing/Prefabs/Girl.prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null)return existing;var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Son.prefab"));var c=root.GetComponent<CrossingCharacter>();var cloth=Material("GirlClothes",new Color(.58f,.33f,.60f));var hair=Material("GirlHair",new Color(.22f,.12f,.065f));foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Badge backing"){r.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");Shape("Long hair",c.body,new Vector3(0,1.97f,-.20f),new Vector3(.35f,.425f,.15f),round,hair);var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
  }
 }
}

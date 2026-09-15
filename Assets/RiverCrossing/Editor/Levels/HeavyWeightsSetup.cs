using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class HeavyWeightsSetup
 {
  public const string ScenePath="Assets/Scenes/Level13_HeavyWeights.unity";
  [MenuItem("River Crossing/Levels/Create Heavy Weights")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=13;definition.completionId="Level14";definition.displayTitle="THE HEAVY WEIGHTS";definition.objective="Bring all four golems safely across.";definition.capacity=2;definition.weightCapacityKg=400;definition.noBankRestrictions=true;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[4];
   definition.ruleText=new[]{"Boat limit: 400 kg.","Every golem can row.","The boat cannot cross empty."};
   definition.helpText=new[]{"Tap golems to board or unload. Watch the total weight.","Keep the load at 400 kg or less, then press GO.","Plan who returns the boat. Undo takes back a crossing."};
   definition.completionText="All four golems are safely across.";definition.hintNudge="The lightest golem can accompany the 300 kg golem. Plan a return rower for the 400 kg crossing.";
   definition.counterLabel="GOLEMS";definition.failureAdvice="Keep the total load at 400 kg or less.";
   game.definition=definition;game.name="Level 13 Controller";game.people=new FerryPerson[4];var slots=Group("Golem shore positions");
   string[] ids={"G100","G200","G300","G400"};
   var golem=CreateGolem();
   for(int i=0;i<4;i++)
   {
    var prefab=golem;var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=FerryRole.Family;root.name=ids[i];root.transform.localScale=Vector3.one*(.58f+i*.065f);actor.Character.idleOffset=i*.63f;
    actor.badge.text=((i+1)*100)+" kg";actor.badge.characterSize=.065f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.35f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i%2==0?7.3f:9.4f,z=i<2?1.2f:-2.2f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=FerryRole.Family,weightKg=(i+1)*100,cannotRow=false,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/HeavyWeights.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/GraduatedLicensing.asset");previous.nextLevelScene="Level13_HeavyWeights";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=13,title="The Heavy Weights",sceneName="Level13_HeavyWeights"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static GameObject CreateGolem()
  {
   const string path="Assets/RiverCrossing/Prefabs/StoneGolem.prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null)return existing;
   var root=new GameObject("Stone Golem",typeof(FerryPerson),typeof(CrossingCharacter),typeof(BoxCollider));var actor=root.GetComponent<FerryPerson>();var rig=root.GetComponent<CrossingCharacter>();rig.body=Group("Golem body",root.transform);
   var stone=Material("GolemGranite",new Color(.38f,.45f,.44f));var dark=Material("GolemCrevices",new Color(.13f,.21f,.22f));var glow=Material("GolemCrystal",new Color(.25f,.91f,.82f));var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
   Cube("Body",rig.body,new Vector3(0,1.22f,0),new Vector3(.85f,.9f,.52f),stone);Cube("Chest rune",rig.body,new Vector3(0,1.3f,.28f),new Vector3(.13f,.32f,.04f),glow);
   Cube("Head",rig.body,new Vector3(0,1.98f,0),new Vector3(.64f,.6f,.56f),stone);Cube("Mouth seam",rig.body,new Vector3(0,1.83f,.29f),new Vector3(.28f,.035f,.035f),dark);
   for(int side=-1;side<=1;side+=2){Cube("Eye",rig.body,new Vector3(side*.16f,2.02f,.30f),new Vector3(.12f,.09f,.035f),glow);var arm=Group(side<0?"Left arm":"Right arm",rig.body);arm.localPosition=new Vector3(side*.59f,1.57f,0);Shape("Shoulder stone",arm,Vector3.zero,new Vector3(.27f,.25f,.27f),mesh,stone);Cube("Forearm",arm,new Vector3(0,-.32f,0),new Vector3(.29f,.48f,.32f),stone);Cube("Hand",arm,new Vector3(0,-.63f,0),new Vector3(.34f,.25f,.37f),stone);var leg=Group(side<0?"Left leg":"Right leg",rig.body);leg.localPosition=new Vector3(side*.24f,.81f,0);Cube("Shin",leg,new Vector3(0,-.32f,0),new Vector3(.31f,.56f,.34f),stone);Cube("Foot",leg,new Vector3(0,-.68f,.10f),new Vector3(.39f,.23f,.53f),stone);if(side<0){rig.leftArm=arm;rig.leftLeg=leg;}else{rig.rightArm=arm;rig.rightLeg=leg;}}
   var collider=root.GetComponent<BoxCollider>();collider.center=new Vector3(0,1.15f,0);collider.size=new Vector3(1.6f,2.3f,.65f);var badge=new GameObject("Weight badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,2.75f,0);actor.badge=badge.GetComponent<TextMesh>();actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.fontSize=64;actor.badge.color=Color.white;Cube("Badge backing",badge.transform,new Vector3(0,0,.03f),new Vector3(1.35f,.35f,.025f),dark);
   var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
  }
 }
}

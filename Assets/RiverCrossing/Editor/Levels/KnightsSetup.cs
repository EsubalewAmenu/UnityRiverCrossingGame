using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class KnightsSetup
 {
  public const string ScenePath="Assets/Scenes/Level10_KnightsAndSquires.unity";
  [MenuItem("River Crossing/Levels/Create Knights and Squires")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var knight=CreateKnight();var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var p in game.people)Object.DestroyImmediate(p.gameObject);
   var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();d.levelNumber=10;d.completionId="Level11";d.displayTitle="KNIGHTS AND SQUIRES";d.objective="Bring both pairs safely across.";d.capacity=2;d.jealousCouples=true;d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
   d.ruleText=new[]{"A Squire needs his own Knight when another Knight is on the bank.","Squires may stay together without Knights.","One or two people can cross. Everyone can row."};d.helpText=new[]{"K1 pairs with S1; K2 pairs with S2. Match their colors.","Tap to board or unload, then press GO.","Check both banks. Undo takes back a crossing."};d.completionText="Both Knights and Squires are safely across.";d.hintNudge="Keep each Squire with his Knight when another Knight is nearby. Squires alone are safe.";d.failureAdvice="Keep each Squire with his own Knight, or on a bank without Knights.";
   game.definition=d;game.name="Level 10 Controller";game.people=new FerryPerson[4];d.people=new FerryPersonDefinition[4];var slots=Group("Knight and Squire shore slots");
   for(int i=0;i<4;i++)
   {
    bool isKnight=i%2==0;int pair=i/2+1;string id=(isKnight?"K":"S")+pair;var prefab=isKnight?knight:AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Son.prefab");var p=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();p.id=id;p.name=(isKnight?"Knight ":"Squire ")+pair;p.role=isKnight?FerryRole.Knight:FerryRole.Squire;p.transform.localScale=Vector3.one*(isKnight?.8f:.68f);p.Character.idleOffset=i*.63f;p.badge.text=id;p.badge.characterSize=.09f;var cloth=Material("KnightPair"+pair,pair==1?new Color(.18f,.40f,.68f):new Color(.76f,.35f,.17f));
    foreach(var r in p.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Overall bib"||r.name=="Badge backing"){r.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
    p.leftSlot=Group(id+" left",slots);p.rightSlot=Group(id+" right",slots);float x=isKnight?7.4f:9.4f,z=pair==1?2.8f:-1.8f;p.leftSlot.position=new Vector3(-x,.43f,z);p.rightSlot.position=new Vector3(x,.43f,z);p.Place(RiverBank.Left);p.FaceBadge(game.environment.levelCamera);game.people[i]=p;d.people[i]=new FerryPersonDefinition{id=id,role=p.role,spouseId=(isKnight?"S":"K")+pair,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(p);PrefabUtility.RecordPrefabInstancePropertyModifications(p.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(p.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(p.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(p.badge.transform);
   }
   AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/KnightsAndSquires.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/WeightWatchers.asset");previous.nextLevelScene="Level10_KnightsAndSquires";EditorUtility.SetDirty(previous);var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=10,title="Knights and Squires",sceneName="Level10_KnightsAndSquires"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static GameObject CreateKnight()
  {
   const string path="Assets/RiverCrossing/Prefabs/Knight.prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null)return existing;var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab"));var c=root.GetComponent<CrossingCharacter>();var steel=Material("KnightSteel",new Color(.52f,.59f,.64f));var trim=Material("KnightTrim",new Color(.71f,.57f,.30f));var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
   Shape("Helmet hat",c.body,new Vector3(0,2.22f,0),new Vector3(.35f,.18f,.34f),round,steel);Cube("Helmet hat crest",c.body,new Vector3(0,2.42f,0),new Vector3(.055f,.13f,.48f),trim);
   Shape("Left shoulder armor",c.leftArm,new Vector3(0,-.08f,0),new Vector3(.18f,.15f,.19f),round,steel);Shape("Right shoulder armor",c.rightArm,new Vector3(0,-.08f,0),new Vector3(.18f,.15f,.19f),round,steel);
   var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
  }
 }
}

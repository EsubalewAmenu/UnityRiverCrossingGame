using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class HeavyFamilySetup
 {
  public const string ScenePath="Assets/Scenes/Level20_HeavyFamily.unity";
  [MenuItem("River Crossing/Levels/Create Heavy Family")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=20;definition.completionId="Level21";definition.displayTitle="THE HEAVY FAMILY";definition.objective="Bring the whole family safely across.";definition.capacity=2;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[5];
   definition.weightCapacityKg=120;definition.noBankRestrictions=true;
   definition.ruleText=new[]{"Boat limit: 120 kg, including groceries.","All four family members can row.","The boat cannot cross empty or with groceries alone."};
   definition.helpText=new[]{"Tap family members or groceries to board or unload, then GO.","Watch the total weight. The children fit together; neither fits with a parent.","Plan who returns the boat. Undo takes back a crossing."};
   definition.completionText="The family and groceries are safely across.";
   definition.hintNudge="The children can shuttle the boat. Plan a return rower before sending a parent.";
   definition.failureAdvice="Keep the total at 120 kg or less and include someone who can row.";definition.counterLabel="FAMILY & GROCERIES";
   game.definition=definition;game.name="Level 20 Controller";game.people=new FerryPerson[5];var slots=Group("Family and groceries shore positions");
   string[] ids={"Father","Mother","Son","Daughter","Groceries"},prefabs={"Husband","Wife","Son","Girl","GroceriesBag"};int[] weights={100,80,60,50,20};
   CreateGroceries();
   for(int i=0;i<5;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=FerryRole.Family;root.name=ids[i];root.transform.localScale=Vector3.one*(i<2?.78f:i==4?1f:.58f);if(!actor.isCargo)actor.Character.idleOffset=i*.63f;
    actor.badge.text=ids[i].ToUpperInvariant()+"\n"+weights[i]+" kg";actor.badge.characterSize=i==4?.045f:i<2?.052f:.06f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==4?1.75f:i==3?1.65f:1.45f,.65f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i==4?7.4f:i%2==0?7.3f:9.4f,z=i==4?-4.4f:i<2?3.2f:-.6f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=FerryRole.Family,weightKg=weights[i],cannotRow=i==4,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);if(!actor.isCargo)PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/HeavyFamily.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ScientistsAndSlime.asset");previous.nextLevelScene="Level20_HeavyFamily";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=20,title="The Heavy Family",sceneName="Level20_HeavyFamily"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static void CreateGroceries()
  {
   const string path="Assets/RiverCrossing/Prefabs/GroceriesBag.prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/CargoBag.prefab"));PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name="Bag of groceries";
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Gathered opening"||r.name=="Tied cord")Object.DestroyImmediate(r.gameObject);
   var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
   var green=Material("GroceriesLeaf",new Color(.24f,.48f,.12f));var red=Material("GroceriesApple",new Color(.75f,.16f,.08f));var bread=Material("GroceriesBread",new Color(.80f,.55f,.25f));
   Shape("Leafy vegetables",root.transform,new Vector3(-.19f,.78f,.01f),new Vector3(.23f,.24f,.22f),round,green);
   Shape("Red apple",root.transform,new Vector3(.11f,.76f,.18f),new Vector3(.16f,.15f,.15f),round,red);
   var loaf=Shape("Baguette",root.transform,new Vector3(.16f,.90f,-.12f),new Vector3(.11f,.34f,.11f),round,bread);loaf.transform.localRotation=Quaternion.Euler(0,0,-14);
   PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
 }
}

using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class LaborerSetup
 {
  public const string ScenePath="Assets/Scenes/Level07_TheUnskilledLaborer.unity";
  [MenuItem("River Crossing/Levels/Create The Unskilled Laborer")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=7;definition.completionId="Level8";definition.displayTitle="THE UNSKILLED LABORER";definition.objective="Bring the Boss, two Workers and the Intern to the right bank.";definition.capacity=2;definition.noBankRestrictions=true;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[4];
   game.definition=definition;game.name="Level 7 Controller";game.people=new FerryPerson[4];var slots=Group("Team shore positions");
   string[] ids={"Boss","W1","W2","Intern"},prefabs={"Husband","Traveller","Traveller","Wife"};
   Color[] colors={new Color(.18f,.32f,.55f),new Color(.86f,.51f,.14f),new Color(.23f,.48f,.38f),new Color(.58f,.31f,.62f)};
   for(int i=0;i<4;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=FerryRole.Family;root.name=ids[i];root.transform.localScale=Vector3.one*.78f;actor.Character.idleOffset=i*.63f;
    var cloth=Material("TeamClothes"+i,colors[i]);foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Skirt"||r.name=="Badge backing"){r.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
    if(actor.badge==null){var b=new GameObject("Team badge",typeof(TextMesh));b.transform.SetParent(root.transform,false);b.transform.localPosition=new Vector3(0,3.0f,0);actor.badge=b.GetComponent<TextMesh>();actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.fontSize=64;actor.badge.color=Color.white;Cube("Badge backing",b.transform,new Vector3(0,0,.03f),new Vector3(1.15f,.35f,.02f),cloth);}
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=.058f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==3?1.45f:1.15f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i%2==0?7.3f:9.4f,z=i<2?2.8f:-1.8f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=FerryRole.Family,cannotRow=i==3,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/TheUnskilledLaborer.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ADifferentBoat.asset");previous.nextLevelScene="Level07_TheUnskilledLaborer";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=7,title="The Unskilled Laborer",sceneName="Level07_TheUnskilledLaborer"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
 }
}

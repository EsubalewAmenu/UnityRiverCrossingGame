using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class NuclearFamilySetup
 {
  public const string ScenePath="Assets/Scenes/Level17_NuclearFamily.unity";
  [MenuItem("River Crossing/Levels/Create Nuclear Family")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=17;definition.completionId="Level18";definition.displayTitle="THE NUCLEAR FAMILY";definition.objective="Bring the whole family safely across.";definition.capacity=2;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[5];
   definition.ruleText=new[]{"Only Father and Mother can row. Two passengers maximum.","The dog needs Father whenever anyone else is with it.","The dog may wait alone on a bank."};
   definition.helpText=new[]{"Tap passengers to board or unload, then press GO.","Children and the dog need a parent to row. The dog must travel with Father.","Plan which parent returns the boat. Undo takes back a crossing."};
   definition.completionText="The family and dog are safely across.";definition.hintNudge="Let Mother ferry the children while Father stays with the dog.";
   definition.supervision=new SupervisionRule{supervisorId="Father",subjectId="Dog",protectedIds=new[]{"Mother","Son","Daughter"},checkBoat=true,failureExplanation="The dog bites without Father present."};definition.failureAdvice="Keep Father with the dog whenever others are present, or leave the dog alone.";definition.capacityText="BOAT: 2 PEOPLE / DOG";
   game.definition=definition;game.name="Level 17 Controller";game.people=new FerryPerson[5];var slots=Group("Team shore positions");
   string[] ids={"Father","Mother","Son","Daughter","Dog"},prefabs={"Husband","Wife","Son","Girl","FamilyDog"};
   CreateDog();
   for(int i=0;i<5;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=FerryRole.Family;root.name=ids[i];root.transform.localScale=Vector3.one*(i<2?.78f:i==4?.78f:.58f);if(!actor.isCargo)actor.Character.idleOffset=i*.63f;
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=i<2?.055f:.065f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==3?1.65f:1.45f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i==4?7.4f:i%2==0?7.3f:9.4f,z=i==4?-4.4f:i<2?3.2f:-.6f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=FerryRole.Family,cannotRow=i>=2,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);if(!actor.isCargo)PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/NuclearFamily.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/CorporateRetreat.asset");previous.nextLevelScene="Level17_NuclearFamily";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=17,title="The Nuclear Family",sceneName="Level17_NuclearFamily"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static void CreateDog()
  {
   const string path="Assets/RiverCrossing/Prefabs/FamilyDog.prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Goat.prefab"));PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name="Family Dog";var actor=root.GetComponent<FerryPerson>();var rig=actor.animalRig;
   var coat=Material("FamilyDogCoat",new Color(.64f,.38f,.15f));var ears=Material("FamilyDogEars",new Color(.30f,.16f,.07f));var collar=Material("FamilyDogCollar",new Color(.14f,.43f,.70f));var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
   foreach(var r in root.GetComponentsInChildren<MeshRenderer>()){if(r.name=="Horn"||r.name=="Beard"||r.name=="Ear"){Object.DestroyImmediate(r.gameObject);continue;}if(r.name=="Body"||r.name=="Face"||r.name=="Muzzle"||r.name=="Leg"||r.name=="Paw or hoof"||r.name=="Tail length"){r.sharedMaterial=coat;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}}
   for(int side=-1;side<=1;side+=2)Shape("Floppy ear",rig.head,new Vector3(-.08f,.04f,side*.24f),new Vector3(.11f,.25f,.075f),round,ears);
   Shape("Blue collar",root.transform,new Vector3(.40f,.91f,0),new Vector3(.08f,.25f,.28f),round,collar);Shape("Collar tag",root.transform,new Vector3(.43f,.72f,-.25f),new Vector3(.055f,.065f,.025f),round,Material("FamilyDogTag",new Color(.94f,.75f,.23f)));
   rig.tail.localRotation=Quaternion.Euler(0,0,-45);PrefabUtility.RecordPrefabInstancePropertyModifications(rig.tail);PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
 }
}

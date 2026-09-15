using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class BullySetup
 {
  public const string ScenePath="Assets/Scenes/Level08_TheBully.unity";
  [MenuItem("River Crossing/Levels/Create The Bully")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=8;definition.completionId="Level9";definition.displayTitle="THE BULLY";definition.objective="Bring everyone safely across.";definition.capacity=2;definition.supervision=new SupervisionRule{supervisorId="Adult",subjectId="A",protectedIds=new[]{"B","C","D"}};definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[5];
   game.definition=definition;game.name="Level 8 Controller";game.people=new FerryPerson[5];var slots=Group("Adult and children shore positions");
   string[] ids={"Adult","A","B","C","D"},prefabs={"Husband","Son","Son","Son","Son"};
   Color[] colors={new Color(.18f,.32f,.55f),new Color(.78f,.22f,.15f),new Color(.23f,.48f,.38f),new Color(.58f,.31f,.62f),new Color(.88f,.59f,.15f)};
   for(int i=0;i<5;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=FerryRole.Family;root.name=ids[i];root.transform.localScale=Vector3.one*(i==0?.78f:.58f);actor.Character.idleOffset=i*.63f;
    var cloth=Material("BullyLevelClothes"+i,colors[i]);foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Skirt"||r.name=="Badge backing"){r.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}
    if(actor.badge==null){var b=new GameObject("Team badge",typeof(TextMesh));b.transform.SetParent(root.transform,false);b.transform.localPosition=new Vector3(0,3.0f,0);actor.badge=b.GetComponent<TextMesh>();actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.fontSize=64;actor.badge.color=Color.white;Cube("Badge backing",b.transform,new Vector3(0,0,.03f),new Vector3(1.15f,.35f,.02f),cloth);}
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=i==0?.058f:.095f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==0?1.4f:.7f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=i==0?7.7f:i%2==1?7.5f:9.6f,z=i==0?5f:i<=2?1.6f:-1.8f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=FerryRole.Family,cannotRow=i==1,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/TheBully.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TheUnskilledLaborer.asset");previous.nextLevelScene="Level08_TheBully";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=8,title="The Bully",sceneName="Level08_TheBully"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
 }
}

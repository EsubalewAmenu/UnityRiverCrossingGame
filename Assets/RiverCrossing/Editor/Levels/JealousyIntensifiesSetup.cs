using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class JealousyIntensifiesSetup
 {
  public const string ScenePath="Assets/Scenes/Level15_JealousyIntensifies.unity";
  [MenuItem("River Crossing/Levels/Create Jealousy Intensifies")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=Object.Instantiate(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/JealousHusbands.asset"));definition.name="JealousyIntensifies";definition.levelNumber=15;definition.completionId="Level16";definition.displayTitle="THE JEALOUSY INTENSIFIES";definition.objective="Bring all four couples safely across.";definition.capacity=3;definition.nextLevelScene="";definition.people=new FerryPersonDefinition[8];
   definition.ruleText=new[]{"A wife needs her husband when another husband is on her bank.","A bank with only wives is safe.","Up to three people can cross. Everyone can row."};
   definition.helpText=new[]{"Matching colors and numbers identify couples H1/W1 to H4/W4.","Tap up to three people to board or unload, then press GO.","Check both banks before leaving. Undo takes back a crossing."};definition.completionText="All four couples are safely across.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/JealousyIntensifies.asset");game.definition=definition;game.name="Level 15 Controller";game.people=new FerryPerson[8];
   var slots=Group("Eight passenger shore positions");
   for(int i=0;i<8;i++)
   {
    bool missionary=i<4;int n=i%4;string id=(missionary?"H":"W")+(n+1);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(missionary?"Husband":"Wife")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.transform.localScale=Vector3.one*.64f;actor.Character.idleOffset=i*.63f;
    actor.role=missionary?FerryRole.Husband:FerryRole.Wife;
    Color[] colors={new Color(.16f,.42f,.70f),new Color(.74f,.31f,.18f),new Color(.49f,.28f,.65f),new Color(.20f,.56f,.35f)};var cloth=Material("Couple"+(n+1),colors[n]);
    foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=5.6f-n*2.4f,x=missionary?7.1f:9.1f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,spouseId=(missionary?"W":"H")+(n+1),role=actor.role,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/TorchReturns.asset");bridge.nextLevelScene="Level15_JealousyIntensifies";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=15,title="The Jealousy Intensifies",sceneName="Level15_JealousyIntensifies"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
 }
}

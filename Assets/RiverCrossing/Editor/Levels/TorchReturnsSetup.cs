using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class TorchReturnsSetup
 {
  public const string ScenePath="Assets/Scenes/Level14_TorchReturns.unity";
  [MenuItem("River Crossing/Levels/Create Torch Returns")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level05_BridgeAndTorch.unity");var game=Object.FindFirstObjectByType<BridgeController>();foreach(var p in game.people)Object.DestroyImmediate(p.gameObject);var environment=game.environment;
   var d=ScriptableObject.CreateInstance<BridgeDefinition>();d.levelNumber=14;d.completionId="Level15";d.displayTitle="THE TORCH RETURNS";d.objective="Get all five people across within 30 minutes.";d.crossingTimes=new[]{1,3,6,8,12};d.batteryMinutes=30;game.definition=d;game.name="Level 14 Controller";game.people=new FerryPerson[5];
            string[] prefabs={"Husband","Wife","Husband","Wife","Husband"};var colors=new[]{new Color(.2f,.55f,.65f),new Color(.61f,.34f,.63f),new Color(.62f,.43f,.19f),new Color(.29f,.49f,.29f),new Color(.65f,.28f,.25f)};
            var slots=Group("Bridge shore slots");int[] times={1,3,6,8,12};
            for(int i=0;i<5;i++)
            {
                var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab"));
                var person=root.GetComponent<FerryPerson>();if(person==null)person=root.AddComponent<FerryPerson>();person.id=((char)('A'+i)).ToString();root.name="Person "+person.id;root.transform.localScale=Vector3.one*.76f;
                var cloth=Material("TorchReturnsPerson"+i,colors[i]);
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"||renderer.name=="Badge backing"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                if(person.badge==null){var badge=new GameObject("Person badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,2.8f,0);person.badge=badge.GetComponent<TextMesh>();person.badge.anchor=TextAnchor.MiddleCenter;person.badge.fontSize=64;person.badge.color=Color.white;}
                person.badge.text=person.id+" · "+times[i]+" min";person.badge.characterSize=.06f;
                var backing=person.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.25f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                person.leftSlot=Group(person.id+" left",slots);person.rightSlot=Group(person.id+" right",slots);
                float x=i%2==0?7.6f:9.5f,z=i<2?3.6f:i<4?-.5f:-4.1f;person.leftSlot.position=new Vector3(-x,.65f,z);person.rightSlot.position=new Vector3(x,.65f,z);
                person.Place(RiverBank.Left);person.FaceBadge(environment.levelCamera);game.people[i]=person;
                PrefabUtility.RecordPrefabInstancePropertyModifications(person);PrefabUtility.RecordPrefabInstancePropertyModifications(person.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge.transform);
            }

   AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/TorchReturns.asset");environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/HeavyWeights.asset");previous.nextLevelScene="Level14_TorchReturns";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=14,scoreInMinutes=true,title="The Torch Returns",sceneName="Level14_TorchReturns"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
 }
}

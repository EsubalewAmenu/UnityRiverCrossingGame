using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class WeightBridgeSetup
 {
  public const string ScenePath="Assets/Scenes/Level35_WeightBridge.unity";
  [MenuItem("River Crossing/Levels/Create Weight-Sensitive Bridge")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<BridgeController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level05_BridgeAndTorch.unity");var game=Object.FindFirstObjectByType<BridgeController>();foreach(var p in game.people)Object.DestroyImmediate(p.gameObject);var environment=game.environment;
   var d=ScriptableObject.CreateInstance<BridgeDefinition>();d.levelNumber=35;d.completionId="Level36";d.displayTitle="THE WEIGHT-SENSITIVE BRIDGE";d.objective="Bring all five travelers across with the shared lantern.";d.crossingTimes=new[]{1,1,1,1,1};d.batteryMinutes=17;d.weightCapacityKg=140;d.weights=new[]{85,55,70,120,50};d.travelerNames=new[]{"Knight","Sorceress","Rogue","Dwarf","Elf"};game.definition=d;game.name="Level 35 Controller";game.people=new FerryPerson[5];
            string[] prefabs={"Knight","Wife","Husband","Husband","Wife"};var colors=new[]{new Color(.2f,.55f,.65f),new Color(.61f,.34f,.63f),new Color(.62f,.43f,.19f),new Color(.29f,.49f,.29f),new Color(.65f,.28f,.25f)};
            var slots=Group("Bridge shore slots");int[] weights={85,55,70,120,50};
            for(int i=0;i<5;i++)
            {
                var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab"));
                var person=root.GetComponent<FerryPerson>();if(person==null)person=root.AddComponent<FerryPerson>();person.id=d.travelerNames[i];root.name="Person "+person.id;root.transform.localScale=Vector3.one*.76f;
                var cloth=Material("WeightBridgePerson"+i,colors[i]);
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"||renderer.name=="Badge backing"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                if(person.badge==null){var badge=new GameObject("Person badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,2.8f,0);person.badge=badge.GetComponent<TextMesh>();person.badge.anchor=TextAnchor.MiddleCenter;person.badge.fontSize=64;person.badge.color=Color.white;}
                person.badge.text=person.id+" · "+weights[i]+" kg";person.badge.characterSize=.05f;
                var backing=person.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(2.5f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                person.leftSlot=Group(person.id+" left",slots);person.rightSlot=Group(person.id+" right",slots);
                float x=i%2==0?7.6f:9.5f,z=i<2?3.6f:i<4?-.5f:-4.1f;person.leftSlot.position=new Vector3(-x,.65f,z);person.rightSlot.position=new Vector3(x,.65f,z);
                if(i==3)root.transform.localScale=new Vector3(.9f,.60f,.9f);
                if(i==4)root.transform.localScale=new Vector3(.64f,.82f,.64f);
                if(i==1){Shape("Sorceress hat",person.Character.body,new Vector3(0,2.48f,0),new Vector3(.42f,.70f,.42f),Cone(),cloth);person.badge.transform.localPosition+=Vector3.up*.4f;}
                if(i==3)Shape("Dwarf beard",person.Character.body,new Vector3(0,1.92f,.32f),new Vector3(.30f,.42f,.20f),FacetedSphere(),Material("DwarfBeard",new Color(.40f,.23f,.13f)));
                person.Place(RiverBank.Left);person.FaceBadge(environment.levelCamera);game.people[i]=person;
                PrefabUtility.RecordPrefabInstancePropertyModifications(person);PrefabUtility.RecordPrefabInstancePropertyModifications(person.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge.transform);
            }

   game.torch.name="Shared lantern";var metal=Material("BridgeLanternFrame",new Color(.2f,.18f,.12f));Cube("Lantern base",game.torch,new Vector3(0,.2f,0),new Vector3(.34f,.08f,.34f),metal);Cube("Lantern roof",game.torch,new Vector3(0,.53f,0),new Vector3(.34f,.08f,.34f),metal);foreach(float x in new[]{-.14f,.14f})foreach(float z in new[]{-.14f,.14f})Cube("Lantern frame",game.torch,new Vector3(x,.36f,z),new Vector3(.035f,.32f,.035f),metal);
   AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/WeightBridge.asset");environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/OneWayRaft.asset");previous.nextLevelScene="Level35_WeightBridge";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=35,minimumScore=9,scoreInMinutes=false,title="The Weight-Sensitive Bridge",sceneName="Level35_WeightBridge"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(BridgeController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level35.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

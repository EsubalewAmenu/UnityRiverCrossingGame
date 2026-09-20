using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class UltimateTorchSetup
 {
  public const string ScenePath="Assets/Scenes/Level30_UltimateTorch.unity";
  [MenuItem("River Crossing/Levels/Create Ultimate Torch")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<BridgeController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level05_BridgeAndTorch.unity");var game=Object.FindFirstObjectByType<BridgeController>();foreach(var p in game.people)Object.DestroyImmediate(p.gameObject);var environment=game.environment;
   var d=ScriptableObject.CreateInstance<BridgeDefinition>();d.levelNumber=30;d.completionId="Level31";d.displayTitle="THE ULTIMATE TORCH PROBLEM";d.objective="Bring everyone and both torches to the far bank.";d.crossingTimes=new[]{1,2,7,10};d.batteryMinutes=31;d.dualTorches=true;d.nextLevelScene="";game.definition=d;game.name="Level 30 Controller";game.people=new FerryPerson[4];
            string[] prefabs={"Husband","Wife","Husband","Wife","Husband"};var colors=new[]{new Color(.2f,.55f,.65f),new Color(.61f,.34f,.63f),new Color(.62f,.43f,.19f),new Color(.29f,.49f,.29f),new Color(.65f,.28f,.25f)};
            var slots=Group("Bridge shore slots");int[] times={1,2,7,10};
            for(int i=0;i<4;i++)
            {
                var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab"));
                var person=root.GetComponent<FerryPerson>();if(person==null)person=root.AddComponent<FerryPerson>();person.id=((char)('A'+i)).ToString();root.name="Person "+person.id;root.transform.localScale=Vector3.one*.76f;
                var cloth=Material("UltimateTorchPerson"+i,colors[i]);
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"||renderer.name=="Badge backing"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                if(person.badge==null){var badge=new GameObject("Person badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,2.8f,0);person.badge=badge.GetComponent<TextMesh>();person.badge.anchor=TextAnchor.MiddleCenter;person.badge.fontSize=64;person.badge.color=Color.white;}
                person.badge.text=person.id+" · "+times[i]+" min";person.badge.characterSize=.06f;
                var backing=person.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.25f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                person.leftSlot=Group(person.id+" left",slots);person.rightSlot=Group(person.id+" right",slots);
                float x=i%2==0?7.6f:9.5f,z=i<2?3.6f:i<4?-.5f:-4.1f;person.leftSlot.position=new Vector3(-x,.65f,z);person.rightSlot.position=new Vector3(x,.65f,z);
                person.Place(RiverBank.Left);person.FaceBadge(environment.levelCamera);game.people[i]=person;
                PrefabUtility.RecordPrefabInstancePropertyModifications(person);PrefabUtility.RecordPrefabInstancePropertyModifications(person.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge.transform);
            }

   game.secondTorch=Object.Instantiate(game.torch,game.torch.parent);game.secondTorch.name="Torch T2 - 19 minutes";game.torch.name="Torch T1 - 12 minutes";
   for(int i=0;i<2;i++){var model=i==0?game.torch:game.secondTorch;model.position=new Vector3(i==0?-6.8f:6.8f,1.25f,-1.45f-i*.75f);var badge=new GameObject("Torch battery label",typeof(TextMesh));badge.transform.SetParent(model,false);badge.transform.localPosition=new Vector3(0,1.1f,0);var text=badge.GetComponent<TextMesh>();text.text="T"+(i+1)+"  "+(i==0?12:19)+" min";text.fontSize=64;text.characterSize=.05f;text.anchor=TextAnchor.MiddleCenter;text.color=i==0?new Color(1,.8f,.25f):new Color(.45f,.85f,1);badge.transform.rotation=environment.levelCamera.transform.rotation;}
   AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/UltimateTorch.asset");environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/Elementals.asset");previous.nextLevelScene="Level30_UltimateTorch";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=30,minimumScore=17,scoreInMinutes=true,title="The Ultimate Torch Problem",sceneName="Level30_UltimateTorch"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(BridgeController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level30.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

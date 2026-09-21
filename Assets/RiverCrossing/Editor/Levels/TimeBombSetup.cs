using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class TimeBombSetup
 {
  public const string ScenePath="Assets/Scenes/Level43_TimeBomb.unity";
  [MenuItem("River Crossing/Levels/Create Time Bomb and Torch")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<BridgeController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level05_BridgeAndTorch.unity");var game=Object.FindFirstObjectByType<BridgeController>();foreach(var p in game.people)Object.DestroyImmediate(p.gameObject);var environment=game.environment;
   var d=ScriptableObject.CreateInstance<BridgeDefinition>();d.levelNumber=43;d.completionId="Level44";d.displayTitle="TIME BOMB & TORCH";d.objective="Bring everyone and the bomb across within 21 minutes.";d.crossingTimes=new[]{1,2,5,10,0};d.batteryMinutes=21;d.timeBomb=true;d.travelerNames=new[]{"Scout","Engineer","Guard","Veteran","Bomb"};d.nextLevelScene="";game.definition=d;game.name="Level 43 Controller";game.people=new FerryPerson[5];
            string[] prefabs={"MissionSpyWoman","Scientist","EnemyAgent","Husband"};var colors=new[]{new Color(.2f,.55f,.65f),new Color(.61f,.34f,.63f),new Color(.62f,.43f,.19f),new Color(.29f,.49f,.29f),new Color(.65f,.28f,.25f)};
            var slots=Group("Bridge shore slots");int[] times={1,2,5,10};
            for(int i=0;i<4;i++)
            {
                var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab"));
                var person=root.GetComponent<FerryPerson>();if(person==null)person=root.AddComponent<FerryPerson>();person.id=d.travelerNames[i];root.name="Person "+person.id;root.transform.localScale=Vector3.one*.76f;
                var cloth=Material("TimeBombPerson"+i,colors[i]);
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"||renderer.name=="Badge backing"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                if(person.badge==null){var badge=new GameObject("Person badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,2.8f,0);person.badge=badge.GetComponent<TextMesh>();person.badge.anchor=TextAnchor.MiddleCenter;person.badge.fontSize=64;person.badge.color=Color.white;}
                person.badge.text=person.id+" · "+times[i]+" min";person.badge.characterSize=.05f;
                var backing=person.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(2.4f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                person.leftSlot=Group(person.id+" left",slots);person.rightSlot=Group(person.id+" right",slots);
                float x=i%2==0?7.6f:9.5f,z=i<2?3.6f:i<4?-.5f:-4.1f;person.leftSlot.position=new Vector3(-x,.65f,z);person.rightSlot.position=new Vector3(x,.65f,z);
                person.Place(RiverBank.Left);person.FaceBadge(environment.levelCamera);game.people[i]=person;
                PrefabUtility.RecordPrefabInstancePropertyModifications(person);PrefabUtility.RecordPrefabInstancePropertyModifications(person.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge.transform);
            }

   var bombRoot=Group("Time bomb");var bomb=bombRoot.gameObject.AddComponent<FerryPerson>();bomb.id="Bomb";bomb.isCargo=true;
   var shell=Material("TimeBombShell",new Color(.17f,.20f,.24f));var warning=Material("TimeBombWarning",new Color(.95f,.63f,.08f));
   Cube("Bomb casing",bombRoot,new Vector3(0,.55f,0),new Vector3(1.15f,.8f,.65f),shell);
   foreach(float x in new[]{-.40f,.40f})Cube("Warning strap",bombRoot,new Vector3(x,.55f,0),new Vector3(.12f,.85f,.69f),warning);
   Cube("Handle",bombRoot,new Vector3(0,1.08f,0),new Vector3(.5f,.08f,.10f),shell);
   var box=bombRoot.gameObject.AddComponent<BoxCollider>();box.center=new Vector3(0,.65f,0);box.size=new Vector3(1.5f,1.5f,1.2f);
   var label=new GameObject("Bomb fuse label",typeof(TextMesh));label.transform.SetParent(bombRoot,false);label.transform.localPosition=new Vector3(0,1.7f,0);bomb.badge=label.GetComponent<TextMesh>();bomb.badge.fontSize=64;bomb.badge.characterSize=.07f;bomb.badge.anchor=TextAnchor.MiddleCenter;bomb.badge.color=new Color(1,.75f,.15f);bomb.badge.text="BOMB · 21 MIN";
   bomb.leftSlot=Group("Bomb left",slots);bomb.rightSlot=Group("Bomb right",slots);bomb.leftSlot.position=new Vector3(-7.6f,.65f,-4.1f);bomb.rightSlot.position=new Vector3(7.6f,.65f,-4.1f);bomb.Place(RiverBank.Left);bomb.FaceBadge(environment.levelCamera);game.people[4]=bomb;
   AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/TimeBomb.asset");environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/IslandDistrust.asset");previous.nextLevelScene="Level43_TimeBomb";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=43,minimumScore=21,scoreInMinutes=true,title="Time Bomb & Torch",sceneName="Level43_TimeBomb"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(BridgeController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level43.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class TwoBoatsSetup
 {
  public const string ScenePath="Assets/Scenes/Level38_TwoBoats.unity";
  [MenuItem("River Crossing/Levels/Create Two Boats")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;
   if(File.Exists(ScenePath)){var existing=EditorSceneManager.OpenScene(ScenePath);var controller=Object.FindFirstObjectByType<TwoBoatsController>();for(int i=0;i<2;i++)controller.boats[i].transform.position=controller.environment.leftMooring.position+Vector3.forward*(i==0?3.4f:.4f);EditorSceneManager.SaveScene(existing);CaptureThumbnail(controller);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level37_HungryCrew.unity");
   var old=Object.FindFirstObjectByType<PopulationCrossingController>();
   foreach(var person in old.people)Object.DestroyImmediate(person.gameObject);
   var game=old.gameObject.AddComponent<TwoBoatsController>();game.environment=old.environment;game.hud=old.hud;game.boat=old.boat;
   Object.DestroyImmediate(old);game.name="Level 38 Controller";
   var definition=ScriptableObject.CreateInstance<TwoBoatsDefinition>();definition.name="TwoBoats";definition.levelNumber=38;definition.completionId="Level39";definition.displayTitle="TWO BOATS";definition.objective="Bring all four travellers AND both boats to the right bank.";definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/TwoBoats.asset");game.definition=definition;
   var small=Object.Instantiate(game.boat);small.name="Small boat - one seat";small.transform.localScale=game.boat.transform.localScale*.72f;
   game.boat.name="Large boat - two seats";game.boats=new[]{game.boat,small};
   for(int i=0;i<2;i++)
   {
    var vessel=game.boats[i];if(PrefabUtility.IsPartOfPrefabInstance(vessel.gameObject))PrefabUtility.UnpackPrefabInstance(vessel.gameObject,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);
    vessel.transform.position=game.environment.leftMooring.position+Vector3.forward*(i==0?3.4f:.4f);vessel.transform.rotation=Quaternion.identity;
    var collider=vessel.gameObject.GetComponent<BoxCollider>();if(collider==null)collider=vessel.gameObject.AddComponent<BoxCollider>();collider.center=new Vector3(0,.15f,0);collider.size=new Vector3(3.5f,.55f,1.5f);
   }
   game.people=new FerryPerson[4];var slots=Group("Two boats shore positions");
   string[] names={"A 90kg","B 70kg","C 50kg","D 30kg"};
   Color[] colors={new Color(.75f,.48f,.13f),new Color(.15f,.40f,.70f),new Color(.18f,.55f,.34f),new Color(.61f,.26f,.56f)};
   for(int i=0;i<4;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=((char)('A'+i)).ToString();actor.name=names[i];actor.badge.text=names[i];actor.badge.characterSize=.052f;actor.transform.localScale=Vector3.one*(.76f-i*.045f);actor.role=FerryRole.Family;actor.isCargo=false;actor.Character.idleOffset=i*.63f;
    var cloth=Material("TwoBoatsUniform"+actor.id,colors[i]);foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
    Cube("Sailor cap",actor.Character.body,new Vector3(0,2.37f,0),new Vector3(.59f,.14f,.51f),Material("SailorCap",new Color(.92f,.91f,.82f)));
    var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.55f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(actor.id+" left",slots);actor.rightSlot=Group(actor.id+" right",slots);float z=4.7f-i*2.6f;
    actor.leftSlot.position=new Vector3(-8.2f,.43f,z);actor.rightSlot.position=new Vector3(8.2f,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);
   }
   game.environment.ApplyLighting();EditorUtility.SetDirty(definition);EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
   var prior=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/HungryCrew.asset");prior.nextLevelScene="Level38_TwoBoats";EditorUtility.SetDirty(prior);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=38,minimumScore=8,title="Two Boats",sceneName="Level38_TwoBoats"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(TwoBoatsController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level38.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

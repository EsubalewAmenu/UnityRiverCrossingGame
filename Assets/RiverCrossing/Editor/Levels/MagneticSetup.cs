using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class MagneticSetup
 {
  public const string ScenePath="Assets/Scenes/Level39_MagneticPersonalities.unity";
  [MenuItem("River Crossing/Levels/Create Magnetic Personalities")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="MagneticPersonalities";definition.levelNumber=39;definition.completionId="Level40";definition.displayTitle="MAGNETIC PERSONALITIES";definition.objective="Bring everyone across within 7 trip credits.";definition.capacity=2;definition.people=new FerryPersonDefinition[4];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
   definition.magnetic=true;definition.noBankRestrictions=true;
   definition.capacityText="BOAT: 2 PEOPLE | BUDGET: 7 TRIP CREDITS";
   definition.ruleText=new[]{"One Positive + one Negative can travel either way for 1 credit.","One person may row BACK only, slowly, for 2 credits.","Matching polarities and empty boats cannot travel. Bring everyone across within 7 credits."};
   definition.helpText=definition.ruleText;definition.completionText="Both polarities are safely across within the credit budget.";definition.failureAdvice="Use opposite-polarity pairs going right and single-person returns. Undo restores the credits spent.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/MagneticPersonalities.asset");game.definition=definition;game.name="Level 39 Controller";game.people=new FerryPerson[4];
   var slots=Group("Sailor and cask shore positions");
   for(int i=0;i<4;i++)
   {
    string[] ids={"P1","P2","N1","N2"};string id=ids[i];bool cargo=false;var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=(i<2?"+ ":"- ")+id;actor.badge.characterSize=.058f;actor.transform.localScale=Vector3.one*(cargo?.75f:.72f);actor.role=cargo?FerryRole.Cargo:FerryRole.Family;actor.isCargo=cargo;
    if(!cargo){actor.Character.idleOffset=i*.63f;var cloth=Material(i<2?"MagneticPositive":"MagneticNegative",i<2?new Color(.85f,.24f,.14f):new Color(.1f,.5f,.8f));foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib") {renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}Cube("Sailor cap",actor.Character.body,new Vector3(0,2.37f,0),new Vector3(.59f,.14f,.51f),Material("SailorCap",new Color(.92f,.91f,.82f)));PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);}
    var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.25f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=4.5f-i*2.7f,x=8.2f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=false,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<TwoBoatsDefinition>("Assets/RiverCrossing/Levels/TwoBoats.asset");bridge.nextLevelScene="Level39_MagneticPersonalities";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=39,minimumScore=5,title="The Magnetic Personalities",sceneName="Level39_MagneticPersonalities"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level39.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

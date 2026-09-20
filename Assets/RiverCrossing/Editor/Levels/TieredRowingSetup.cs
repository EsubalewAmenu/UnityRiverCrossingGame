using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class TieredRowingSetup
 {
  public const string ScenePath="Assets/Scenes/Level36_TieredRowing.unity";
  [MenuItem("River Crossing/Levels/Create Tiered Rowing")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="TieredRowing";definition.levelNumber=36;definition.completionId="Level37";definition.displayTitle="TIERED ROWING";definition.objective="Bring the whole rowing team safely across.";definition.capacity=3;definition.people=new FerryPersonDefinition[5];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.noBankRestrictions=true;
   definition.tieredRowing=new TieredRowingRule{masterId="Master",adeptIds=new[]{"A1","A2"}};
   definition.ruleText=new[]{"Master can row any load, but only twice. Novices N1 and N2 cannot row.","Adepts A1 and A2 row only with exactly one companion. An Adept automatically rows a pair, saving Master stamina.","Adepts share ONE permit to row alone once. After using it, neither Adept can row solo."};
   definition.helpText=new[]{"Board up to three people. ROWER shows who will take the oars; boarding spends nothing.","Watch MASTER and SOLO PERMIT. Used-up rowers may still ride with a legal rower. Undo restores both resources."};definition.completionText="The Master, both Adepts and both Novices are safely across.";definition.failureAdvice="Save the Master's two rowing trips and the shared solo permit. Undo restores the last trip's resources.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/TieredRowing.asset");game.definition=definition;game.name="Level 36 Controller";game.people=new FerryPerson[5];
   var slots=Group("Rowing team shore positions");
   for(int i=0;i<5;i++)
   {
    int tier=i==0?0:i<3?1:2;string[] ids={"Master","A1","A2","N1","N2"};string id=ids[i];var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i%2==0?"Husband":"Wife")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=i==0?"MASTER":id+(tier==1?" ADEPT":" NOVICE");actor.badge.characterSize=.055f;actor.transform.localScale=Vector3.one*.72f;actor.Character.idleOffset=i*.63f;actor.role=FerryRole.Family;
    var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.6f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    Color[] colors={new Color(.77f,.52f,.12f),new Color(.16f,.43f,.72f),new Color(.28f,.58f,.37f)};var cloth=Material("RowingTier"+tier,colors[tier]);
    foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=i==0?4.8f:i<3?1.7f:-1.7f,x=i==0?7.7f:i%2==1?7.2f:9.8f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=i>=3,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/WeightBridge.asset");bridge.nextLevelScene="Level36_TieredRowing";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=36,minimumScore=5,title="Tiered Rowing",sceneName="Level36_TieredRowing"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level36.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

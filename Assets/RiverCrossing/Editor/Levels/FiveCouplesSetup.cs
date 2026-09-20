using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class FiveCouplesSetup
 {
  public const string ScenePath="Assets/Scenes/Level31_FiveCouples.unity";
  [MenuItem("River Crossing/Levels/Create Five Couples")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=Object.Instantiate(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/JealousHusbands.asset"));definition.name="FiveCouples";definition.levelNumber=31;definition.completionId="Level32";definition.displayTitle="THE FIVE COUPLES";definition.objective="Bring all five couples safely across.";definition.capacity=3;definition.nextLevelScene="";definition.people=new FerryPersonDefinition[10];
   definition.ruleText=new[]{"A wife needs her husband when another husband is on her bank.","A bank with only wives is safe.","Up to three people can cross. Everyone can row."};
   definition.helpText=new[]{"Matching colors and numbers identify couples H1/W1 to H5/W5.","Tap up to three people to board or unload, then press GO.","Check both banks before leaving. Undo takes back a crossing."};definition.completionText="All five couples are safely across.";definition.hintNudge="Use wives-only banks to regroup. Keep each wife with her own husband whenever another husband is present.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/FiveCouples.asset");game.definition=definition;game.name="Level 31 Controller";game.people=new FerryPerson[10];
   var slots=Group("Ten passenger shore positions");
   for(int i=0;i<10;i++)
   {
    bool missionary=i<5;int n=i%5;string id=(missionary?"H":"W")+(n+1);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(missionary?"Husband":"Wife")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.transform.localScale=Vector3.one*.64f;actor.Character.idleOffset=i*.63f;
    actor.role=missionary?FerryRole.Husband:FerryRole.Wife;
    Color[] colors={new Color(.16f,.42f,.70f),new Color(.74f,.31f,.18f),new Color(.49f,.28f,.65f),new Color(.20f,.56f,.35f),new Color(.80f,.57f,.10f)};var cloth=Material("FiveCouplesPair"+(n+1),colors[n]);
    foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=5.2f-n*2.35f,x=missionary?7.1f:9.1f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,spouseId=(missionary?"W":"H")+(n+1),role=actor.role,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/UltimateTorch.asset");bridge.nextLevelScene="Level31_FiveCouples";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=31,minimumScore=11,title="The Five Couples",sceneName="Level31_FiveCouples"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level31.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class AmnesiacsSetup
 {
  public const string ScenePath="Assets/Scenes/Level40_Amnesiacs.unity";
  [MenuItem("River Crossing/Levels/Create Amnesiacs")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="Amnesiacs";definition.levelNumber=40;definition.completionId="Level41";definition.displayTitle="THE AMNESIACS";definition.objective="Discover the boatman and bring everyone across.";definition.capacity=2;definition.people=new FerryPersonDefinition[4];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
   definition.amnesiacs=true;definition.noBankRestrictions=true;
   definition.capacityText="RIGHT: 2 PEOPLE | LEFT: 1 PERSON | 2 MISTAKES ALLOWED";
   definition.ruleText=new[]{"One hidden boatman must be aboard. Their identity stays fixed for this attempt.","Without the boatman, the boat drifts back. Nobody changes banks; you gain a clue and one mistake. The third mistake ends the attempt.","Undo restores positions but keeps clues and mistakes. Restart begins a new mystery."};
   definition.helpText=definition.ruleText;definition.completionText="The boatman is discovered and everyone is safely across.";definition.failureAdvice="Test a pair, then use the clue to narrow down the boatman. The third mistake ends the attempt.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/Amnesiacs.asset");game.definition=definition;game.name="Level 40 Controller";game.people=new FerryPerson[4];
   var slots=Group("Sailor and cask shore positions");
   for(int i=0;i<4;i++)
   {
    string[] ids={"A","B","C","D"};string id=ids[i];bool cargo=false;var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.badge.characterSize=.058f;actor.transform.localScale=Vector3.one*(cargo?.75f:.72f);actor.role=cargo?FerryRole.Cargo:FerryRole.Family;actor.isCargo=cargo;
    if(!cargo){actor.Character.idleOffset=i*.63f;var cloth=Material("AmnesiacUniform"+id,new Color[]{new Color(.85f,.4f,.15f),new Color(.25f,.65f,.4f),new Color(.25f,.45f,.8f),new Color(.65f,.3f,.65f)}[i]);foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib") {renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}Cube("Sailor cap",actor.Character.body,new Vector3(0,2.37f,0),new Vector3(.59f,.14f,.51f),Material("SailorCap",new Color(.92f,.91f,.82f)));PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);}
    var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.25f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=4.5f-i*2.7f,x=8.2f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=false,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MagneticPersonalities.asset");bridge.nextLevelScene="Level40_Amnesiacs";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=40,minimumScore=5,title="The Amnesiacs",sceneName="Level40_Amnesiacs"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level40.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

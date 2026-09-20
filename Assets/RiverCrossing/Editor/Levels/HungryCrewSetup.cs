using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class HungryCrewSetup
 {
  public const string ScenePath="Assets/Scenes/Level37_HungryCrew.unity";
  [MenuItem("River Crossing/Levels/Create Hungry Crew")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="HungryCrew";definition.levelNumber=37;definition.completionId="Level38";definition.displayTitle="THE HUNGRY CREW";definition.objective="Deliver all three sailors and all three rum casks.";definition.capacity=3;definition.people=new FerryPersonDefinition[6];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
   definition.hungryCrew=new HungryCrewRule{captainId="Captain",sailorIds=new[]{"Captain","S1","S2"},caskIds=new[]{"R1","R2","R3"}};
   definition.capacityText="BOAT: 3 PEOPLE / CASKS";
   definition.ruleText=new[]{"On either bank, rum must not outnumber sailors when sailors are present.","A lone ordinary sailor drinks any rum. The Captain can safely guard ONE cask alone.","Rum with no sailors is safe. All sailors can row; every cask uses one seat."};
   definition.helpText=new[]{"Captain wears gold; S1 and S2 are ordinary sailors. R1, R2 and R3 are rum casks.","Check both banks before GO. Cargo cannot row; board at least one sailor."};definition.completionText="All sailors and all rum arrived safely, with every cask intact.";definition.failureAdvice="Keep casks at or below the number of sailors. Only Captain can stay alone with one cask; an empty bank can hold any rum.";definition.hintNudge="Use Captain to guard one cask, and keep the other two sailors together around rum.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/HungryCrew.asset");game.definition=definition;game.name="Level 37 Controller";game.people=new FerryPerson[6];
   var slots=Group("Sailor and cask shore positions");
   for(int i=0;i<6;i++)
   {
    string[] ids={"Captain","S1","S2","R1","R2","R3"};string id=ids[i];bool cargo=i>=3;var prefab=cargo?CreateCask():AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.badge.characterSize=.058f;actor.transform.localScale=Vector3.one*(cargo?.75f:.72f);actor.role=cargo?FerryRole.Cargo:FerryRole.Family;actor.isCargo=cargo;
    if(!cargo){actor.Character.idleOffset=i*.63f;var cloth=Material(i==0?"RumCaptainUniform":"RumSailorUniform",i==0?new Color(.74f,.52f,.12f):new Color(.15f,.38f,.65f));foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib") {renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}Cube("Sailor cap",actor.Character.body,new Vector3(0,2.37f,0),new Vector3(.59f,.14f,.51f),Material("SailorCap",new Color(.92f,.91f,.82f)));PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);}
    var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==0?1.5f:.8f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=4.2f-(i%3)*3.1f,x=cargo?9.8f:7.1f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=i>=3,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TieredRowing.asset");bridge.nextLevelScene="Level37_HungryCrew";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=37,minimumScore=7,title="The Hungry Crew",sceneName="Level37_HungryCrew"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static GameObject CreateCask()
        {
            const string path="Assets/RiverCrossing/Prefabs/RumCask.prefab";var prior=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prior!=null)return prior;
            var root=new GameObject("Rum cask");var actor=root.AddComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;
            var wood=Material("RumCaskWood",new Color(.52f,.29f,.11f));var iron=Material("RumCaskHoops",new Color(.17f,.18f,.19f));
            for(int i=0;i<3;i++){var part=GameObject.CreatePrimitive(PrimitiveType.Cylinder);part.name=i==0?"Wooden barrel":"Iron hoop";part.transform.SetParent(root.transform,false);part.transform.localPosition=new Vector3(0,i==0?.65f:i==1?.23f:1.08f,0);part.transform.localScale=i==0?new Vector3(.85f,.65f,.85f):new Vector3(.90f,.07f,.90f);part.GetComponent<Renderer>().sharedMaterial=i==0?wood:iron;}
            var badge=new GameObject("Cask badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,1.8f,0);actor.badge=badge.GetComponent<TextMesh>();actor.badge.fontSize=64;actor.badge.characterSize=.065f;actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.color=new Color(1,.88f,.5f);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level37.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

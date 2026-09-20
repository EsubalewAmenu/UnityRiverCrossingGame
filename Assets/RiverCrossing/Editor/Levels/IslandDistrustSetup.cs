using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class IslandDistrustSetup
 {
  public const string ScenePath="Assets/Scenes/Level42_IslandDistrust.unity";
  [MenuItem("River Crossing/Levels/Create Island of Distrust")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=Object.Instantiate(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/JealousHusbands.asset"));definition.name="IslandDistrust";definition.levelNumber=42;definition.completionId="Level43";definition.displayTitle="THE ISLAND OF DISTRUST";definition.objective="Bring all three couples off the island safely.";definition.capacity=2;definition.sharkLantern=true;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.nextLevelScene="";definition.people=new FerryPersonDefinition[6];
   definition.capacityText="BOAT: 2 PEOPLE | LANTERN: 4 CHARGES";
   definition.ruleText=new[]{"A wife needs her husband whenever another husband is on her bank.","Pairs cross safely. Solo crossings need the lantern aboard and consume one charge.","Choose CARRY or LEAVE. The lantern uses no seat and stays where delivered. Everyone can row."};
   definition.helpText=definition.ruleText;definition.completionText="All three couples escaped the shark safely.";definition.failureAdvice="Keep each wife safe on both banks. Save the lantern's four charges for solo crossings.";definition.hintNudge="Plan the lantern's location as well as the couples.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/IslandDistrust.asset");game.definition=definition;game.name="Level 42 Controller";game.people=new FerryPerson[6];
   var slots=Group("Ten passenger shore positions");
   for(int i=0;i<6;i++)
   {
    bool missionary=i<3;int n=i%3;string id=(missionary?"H":"W")+(n+1);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(missionary?"Husband":"Wife")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.transform.localScale=Vector3.one*.64f;actor.Character.idleOffset=i*.63f;
    actor.role=missionary?FerryRole.Husband:FerryRole.Wife;
    Color[] colors={new Color(.16f,.42f,.70f),new Color(.74f,.31f,.18f),new Color(.49f,.28f,.65f),new Color(.20f,.56f,.35f),new Color(.80f,.57f,.10f)};var cloth=Material("IslandDistrustPair"+(n+1),colors[n]);
    foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=4.5f-n*3.1f,x=missionary?7.1f:9.1f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,spouseId=(missionary?"W":"H")+(n+1),role=actor.role,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   var display=game.gameObject.AddComponent<SharkLanternVisual>();display.game=game;
   display.lantern=Group("Shark repelling lantern");display.lantern.position=new Vector3(-6.4f,.55f,1.8f);
   var metal=Material("LanternMetal",new Color(.12f,.18f,.2f));var light=Material("LanternGlow",new Color(.2f,1,.8f));
   Cube("Lantern base",display.lantern,Vector3.zero,new Vector3(.4f,.12f,.4f),metal);
   var glass=Cube("Lantern light",display.lantern,new Vector3(0,.3f,0),new Vector3(.27f,.5f,.27f),light);display.glow=glass.GetComponent<Renderer>();
   Cube("Lantern roof",display.lantern,new Vector3(0,.6f,0),new Vector3(.42f,.12f,.42f),metal);
   display.shark=Group("Shark fin");display.shark.position=new Vector3(0,.23f,4.5f);
   var fin=new Mesh();fin.vertices=new[]{new Vector3(-.5f,0,0),new Vector3(.45f,0,0),new Vector3(.2f,.8f,0),new Vector3(0,0,.14f)};fin.triangles=new[]{0,2,1,0,3,2,1,2,3,0,1,3};fin.RecalculateNormals();AssetDatabase.CreateAsset(fin,"Assets/RiverCrossing/Art/SharkFin.asset");display.shark.gameObject.AddComponent<MeshFilter>().sharedMesh=fin;display.shark.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Material("SharkSkin",new Color(.15f,.23f,.28f));
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MadKingsCourt.asset");bridge.nextLevelScene="Level42_IslandDistrust";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=42,minimumScore=11,title="The Island of Distrust",sceneName="Level42_IslandDistrust"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level42.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class UnstableIsotopeSetup
 {
  public const string ScenePath="Assets/Scenes/Level33_UnstableIsotope.unity";
  [MenuItem("River Crossing/Levels/Create Unstable Isotope")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="UnstableIsotope";definition.levelNumber=33;definition.completionId="Level34";definition.displayTitle="THE UNSTABLE ISOTOPE";definition.objective="Deliver everyone and both isotope containers safely.";definition.capacity=2;definition.people=new FerryPersonDefinition[5];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
   definition.isotopeRule=new IsotopeRule{scientistId="Scientist",assistantId="Assistant",containerIds=new[]{"I1","I2"}};
   definition.capacityText="BOAT: 2 PEOPLE / CONTAINERS";
   definition.ruleText=new[]{"Assistant rows freely. Scientist can row only 2 trips; Assistant rows when both board. Layman cannot row.","Each container gains 1 exposure per completed trip away from Scientist. At 2, it irradiates people on its bank.","Scientist's arrival resets exposure before danger is checked. An empty bank has no victims. Planning costs nothing."};
   definition.helpText=new[]{"Board up to two people or containers. I1 and I2 each use one seat.","Watch both exposure counters and SCI ROWS. Scientist may still ride with Assistant after using both rowing trips."};definition.completionText="Everyone and both isotope containers arrived safely.";definition.failureAdvice="Return the Scientist before exposure reaches 2 on an occupied bank. Save the Scientist's two rowing trips.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/UnstableIsotope.asset");game.definition=definition;game.name="Level 33 Controller";game.people=new FerryPerson[5];
   var slots=Group("Isotope shore positions");
   for(int i=0;i<5;i++)
   {
    string[] ids={"Scientist","Assistant","Layman","I1","I2"};string id=ids[i];bool cargo=i>=3;
    var prefab=cargo?CreateContainer():AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i==0?"Scientist":i==1?"ScientistWoman":"Husband")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.transform.localScale=Vector3.one*(cargo?.8f:.72f);actor.role=cargo?FerryRole.Cargo:FerryRole.Family;actor.isCargo=cargo;
    if(!cargo){actor.Character.idleOffset=i*.63f;PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);}
    actor.badge.characterSize=.055f;
    var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(cargo?.85f:1.65f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=cargo?2.9f-(i-3)*3.3f:4.4f-i*3.0f,x=cargo?9.8f:7.2f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=i>=2,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ThreeWayFeud.asset");bridge.nextLevelScene="Level33_UnstableIsotope";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=33,minimumScore=7,title="The Unstable Isotope",sceneName="Level33_UnstableIsotope"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static GameObject CreateContainer()
        {
            const string path="Assets/RiverCrossing/Prefabs/IsotopeContainer.prefab";var prior=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prior!=null)return prior;
            var root=new GameObject("Isotope Container");var actor=root.AddComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;
            var casing=Material("IsotopeCasing",new Color(.24f,.3f,.32f));var warning=Material("IsotopeWarning",new Color(.96f,.76f,.12f));var glow=Material("IsotopeCore",new Color(.2f,.9f,.5f));
            var drum=GameObject.CreatePrimitive(PrimitiveType.Cylinder);drum.name="Sealed canister";drum.transform.SetParent(root.transform,false);drum.transform.localPosition=Vector3.up*.65f;drum.transform.localScale=new Vector3(.8f,.65f,.8f);drum.GetComponent<Renderer>().sharedMaterial=casing;
            Cube("Warning band",root.transform,new Vector3(0,.7f,-.4f),new Vector3(.65f,.25f,.05f),warning);
            Cube("Inspection window",root.transform,new Vector3(0,1.08f,-.41f),new Vector3(.35f,.2f,.05f),glow);
            Cube("Carry handle",root.transform,new Vector3(0,1.46f,0),new Vector3(.55f,.1f,.13f),warning);
            var badge=new GameObject("Container label",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,1.95f,0);actor.badge=badge.GetComponent<TextMesh>();actor.badge.text="ISOTOPE";actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.fontSize=64;actor.badge.characterSize=.055f;actor.badge.color=new Color(1,.9f,.25f);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level33.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

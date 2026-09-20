using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class MadKingsCourtSetup
 {
  public const string ScenePath="Assets/Scenes/Level41_MadKingsCourt.unity";
  [MenuItem("River Crossing/Levels/Create Mad Kings Court")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="MadKingsCourt";definition.levelNumber=41;definition.completionId="Level42";definition.displayTitle="THE MAD KING'S COURT";definition.objective="Bring the court and the Royal Crown safely across.";definition.capacity=2;definition.people=new FerryPersonDefinition[5];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
   definition.noBankRestrictions=true;definition.court=new CourtRule{king="King",queen="Queen",knight="Knight",jester="Jester"};
   definition.cargoEscortRules=new[]{new CargoEscortRule{cargoId="Crown",escortIds=new[]{"King"},explanation="The Crown travels only with the King."}};
   definition.guardedCargoRules=new[]{new GuardedCargoRule{cargoId="Crown",ownerId="King",thiefIds=new[]{"Jester"}}};
   definition.capacityText="BOAT: 2 PEOPLE / ITEMS | ROWERS: KING & KNIGHT";
   definition.ruleText=new[]{"King + Jester and Queen + Knight cannot share the boat or be alone together on a bank. Another person keeps the peace; the Crown does not.","The Crown uses one seat and travels only with the King.","The Jester steals the Crown on any bank without the King, even with other people present."};
   definition.helpText=definition.ruleText;definition.completionText="The court and the Royal Crown are safely across.";definition.failureAdvice="Check both banks. A third person keeps the peace, but only the King protects the Crown from the Jester.";definition.hintNudge="Send the Jester ahead before moving the Crown.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/MadKingsCourt.asset");game.definition=definition;game.name="Level 41 Controller";game.people=new FerryPerson[5];
   var slots=Group("Sailor and cask shore positions");
   for(int i=0;i<5;i++)
   {
    string[] ids={"King","Queen","Knight","Jester","Crown"};string id=ids[i];bool cargo=i==4;var prefab=cargo?CreateCrown():AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i==1?"Wife":i==2?"Knight":"Husband")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.badge.characterSize=.058f;actor.transform.localScale=Vector3.one*(cargo?.75f:.72f);actor.role=cargo?FerryRole.Cargo:FerryRole.Family;actor.isCargo=cargo;
    if(!cargo){actor.Character.idleOffset=i*.63f;var cloth=Material("CourtUniform"+id,new Color[]{new Color(.65f,.15f,.18f),new Color(.55f,.2f,.65f),new Color(.4f,.48f,.58f),new Color(.15f,.6f,.3f)}[i]);foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}if(i==0||i==1)Cube("Royal circlet",actor.Character.body,new Vector3(0,2.34f,0),new Vector3(.6f,.12f,.52f),Material("RoyalGold",new Color(1,.72f,.12f)));if(i==3){Cube("Jester hat left",actor.Character.body,new Vector3(-.2f,2.4f,0),new Vector3(.25f,.4f,.35f),cloth);Cube("Jester hat right",actor.Character.body,new Vector3(.2f,2.4f,0),new Vector3(.25f,.4f,.35f),Material("JesterPurple",new Color(.6f,.15f,.6f)));}PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);}
    var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.45f,.34f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=cargo?1f:4.5f-i*2.6f,x=cargo?10.5f:7.8f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,cannotRow=i!=0&&i!=2,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/Amnesiacs.asset");bridge.nextLevelScene="Level41_MadKingsCourt";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=41,minimumScore=7,title="The Mad Kings Court",sceneName="Level41_MadKingsCourt"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static GameObject CreateCrown()
        {
            const string path="Assets/RiverCrossing/Prefabs/RoyalCrown.prefab";var prior=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prior!=null)return prior;
            var root=new GameObject("Royal Crown");var actor=root.AddComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;
            var gold=Material("RoyalGold",new Color(1,.72f,.12f));var velvet=Material("CrownVelvet",new Color(.55f,.08f,.15f));
            Cube("Velvet cushion",root.transform,new Vector3(0,.2f,0),new Vector3(1.25f,.35f,1.05f),velvet);
            for(int i=0;i<8;i++){float a=i*Mathf.PI/4;var point=new Vector3(Mathf.Cos(a)*.43f,.65f,Mathf.Sin(a)*.43f);Cube("Crown gold point",root.transform,point,new Vector3(.22f,i%2==0?.65f:.4f,.22f),gold);}
            var band=GameObject.CreatePrimitive(PrimitiveType.Cylinder);band.name="Gold band";band.transform.SetParent(root.transform,false);band.transform.localPosition=new Vector3(0,.48f,0);band.transform.localScale=new Vector3(1,.1f,1);band.GetComponent<Renderer>().sharedMaterial=gold;
            var badge=new GameObject("Crown badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,1.6f,0);actor.badge=badge.GetComponent<TextMesh>();actor.badge.fontSize=64;actor.badge.characterSize=.06f;actor.badge.anchor=TextAnchor.MiddleCenter;actor.badge.color=new Color(1,.88f,.5f);
            var collider=root.AddComponent<BoxCollider>();collider.center=new Vector3(0,.55f,0);collider.size=new Vector3(1.25f,1.1f,1.05f);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level41.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

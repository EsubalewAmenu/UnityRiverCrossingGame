using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class TwoRaftsSetup
 {
  public const string ScenePath="Assets/Scenes/Level23_TwoRafts.unity";
  [MenuItem("River Crossing/Levels/Create Two Rafts")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.levelNumber=23;definition.completionId="Level24";definition.maxTrips=0;definition.displayTitle="THE TWO RAFTS";definition.objective="Bring all four people across on the linked rafts.";definition.capacity=2;definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.people=new FerryPersonDefinition[4];
   definition.noBankRestrictions=true;definition.capacityText="TWO RAFTS: 1 PERSON EACH";
   definition.ruleText=new[]{"The tied rafts always move together.","Send 1 or 2 people, with one person on each occupied raft.","Anyone can row. At least one person must travel.","One person can return with both rafts; the other raft stays empty."};
   definition.helpText=new[]{"Tap A, B, C or D to board, then GO.","Bring a rower back to collect the people still waiting."};
   definition.completionText="All four people and both rafts are safely across.";definition.hintNudge="Send two people across and return with one to collect the next passenger.";definition.failureAdvice="At least one person must travel with the linked rafts.";
   game.definition=definition;game.name="Level 23 Controller";game.people=new FerryPerson[4];var slots=Group("Raft passenger shore positions");
   string[] ids={"A","B","C","D"},prefabs={"RaftTravellerA","RaftTravellerB","RaftTravellerC","RaftTravellerD"};
   CreateTraveller(prefabs[0],"Husband",new Color(.15f,.40f,.68f));CreateTraveller(prefabs[1],"Wife",new Color(.75f,.30f,.16f));CreateTraveller(prefabs[2],"Husband",new Color(.26f,.52f,.26f));CreateTraveller(prefabs[3],"Wife",new Color(.52f,.25f,.60f));
   for(int i=0;i<4;i++)
   {
    var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab");var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();if(actor==null)actor=root.AddComponent<FerryPerson>();
    actor.id=ids[i];actor.role=FerryRole.Family;root.name=ids[i];root.transform.localScale=Vector3.one*.68f;actor.Character.idleOffset=i*.63f;
    actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=.058f;var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(i==3?1.45f:1.15f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
    actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);float x=7.8f,z=4.5f-i*2.5f;actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=false,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   ReplaceBoat(game);
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/TwoRafts.asset");game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MasterAndApprentices.asset");previous.nextLevelScene="Level23_TwoRafts";EditorUtility.SetDirty(previous);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=23,minimumScore=5,title="The Two Rafts",sceneName="Level23_TwoRafts"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static void CreateTraveller(string name,string source,Color color)
  {
   string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
   var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+source+".prefab"));PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name=name;
   var cloth=Material(name+"Cloth",color);foreach(var r in root.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Skirt"||r.name=="Overall bib"||r.name=="Badge backing")r.sharedMaterial=cloth;
   PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
  }
  static void ReplaceBoat(PopulationCrossingController game)
  {
   var old=game.boat;var position=old.transform.position;var rotation=old.transform.rotation;
   var root=Group("Two linked rafts");var boat=root.gameObject.AddComponent<CrossingBoat>();boat.visuals=Group("Raft visuals",root);
   var wood=Material("RaftTimber",new Color(.49f,.28f,.12f));var light=Material("RaftCutWood",new Color(.71f,.47f,.23f));var rope=Material("RaftRope",new Color(.84f,.72f,.43f));
   for(int n=0;n<2;n++)
   {
    var raft=Group("Raft "+(n+1),boat.visuals);raft.localPosition=new Vector3(n==0?1.05f:-1.05f,0,0);
    for(int i=0;i<5;i++){var log=GameObject.CreatePrimitive(PrimitiveType.Cylinder);log.name="Timber log";log.transform.SetParent(raft,false);log.transform.localPosition=new Vector3(0,.10f,(i-2)*.29f);log.transform.localRotation=Quaternion.Euler(0,0,90);log.transform.localScale=new Vector3(.29f,.80f,.29f);Object.DestroyImmediate(log.GetComponent<Collider>());log.GetComponent<Renderer>().sharedMaterial=i%2==0?wood:light;if(n==0&&i==0)boat.hull=log.GetComponent<Renderer>();}
    foreach(float x in new[]{-.52f,.52f})Cube("Log binding",raft,new Vector3(x,.255f,0),new Vector3(.065f,.045f,1.47f),rope);
    Cube("Seat bench",raft,new Vector3(-.15f,.46f,0),new Vector3(.30f,.12f,1.0f),light);
    var seat=Group("Single passenger seat",raft);seat.localPosition=new Vector3(-.15f,-.16f,0);if(n==0)boat.seat=seat;else boat.companionSeat=seat;
   }
   foreach(float z in new[]{-.48f,.48f})Cube("Connecting rope",boat.visuals,new Vector3(0,.24f,z),new Vector3(.70f,.06f,.06f),rope);
   boat.nearOar=Object.Instantiate(old.nearOar,boat.visuals);boat.farOar=Object.Instantiate(old.farOar,boat.visuals);
   boat.nearOar.localPosition=new Vector3(1.41f,.58f,-.51f);boat.farOar.localPosition=new Vector3(1.41f,.58f,.51f);boat.cargoSeat=boat.companionSeat;boat.extraPassengerSeats=new Transform[0];
   var hit=root.gameObject.AddComponent<BoxCollider>();hit.center=new Vector3(0,.25f,0);hit.size=new Vector3(3.8f,.7f,1.5f);
   var prefab=PrefabUtility.SaveAsPrefabAsset(root.gameObject,"Assets/RiverCrossing/Prefabs/LinkedRafts.prefab");Object.DestroyImmediate(root.gameObject);Object.DestroyImmediate(old.gameObject);
   game.boat=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<CrossingBoat>();game.boat.transform.SetPositionAndRotation(position,rotation);PrefabUtility.RecordPrefabInstancePropertyModifications(game.boat.transform);
  }
 }
}

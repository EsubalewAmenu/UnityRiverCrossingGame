using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class AnimalKingdomSetup
 {
  public const string ScenePath="Assets/Scenes/Level11_AnimalKingdom.unity";
  [MenuItem("River Crossing/Levels/Create Animal Kingdom")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
   var animals=new[]{CreateAnimal("Lion"),CreateAnimal("Horse"),CreateAnimal("Goat"),CreateHay()};var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");var g=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var p in g.people)Object.DestroyImmediate(p.gameObject);
   var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();d.levelNumber=11;d.completionId="Level12";d.displayTitle="THE ANIMAL KINGDOM";d.objective="Bring the animals and hay safely across.";d.capacity=3;d.fixedRowerId="Keeper";d.capacityText="ZOOKEEPER + UP TO 2 ANIMALS / ITEMS";d.counterLabel="TOTAL";d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
   d.ruleText=new[]{"Lion eats Horse and Goat.","Horse eats Goat and Hay. Goat eats Hay.","The zookeeper prevents eating on his bank."};d.helpText=new[]{"The zookeeper stays aboard. Load up to two animals/items.","Tap to load or unload, then press GO.","Check the bank left alone. Undo takes back a crossing."};d.failureAdvice="Leave only a safe group on the unattended bank.";d.completionText="The animals and hay are safely across.";d.hintNudge="Lion and Hay can wait together. Other mixed pairs need the zookeeper.";
   d.unattendedRules=new[]{Rule("Lion","Horse"),Rule("Lion","Goat"),Rule("Horse","Goat"),Rule("Horse","Hay"),Rule("Goat","Hay")};d.people=new FerryPersonDefinition[5];g.definition=d;g.name="Level 11 Controller";g.people=new FerryPerson[5];var slots=Group("Zoo shore positions");string[] ids={"Keeper","Lion","Horse","Goat","Hay"};
   for(int i=0;i<5;i++)
   {
    var prefab=i==0?AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab"):animals[i-1];var p=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();p.id=ids[i];p.name=ids[i];p.role=FerryRole.Family;p.transform.localScale=Vector3.one*(i==0?.74f:i==2?.63f:.72f);p.badge.text=i==0?"KEEPER":ids[i].ToUpperInvariant();p.badge.characterSize=i==0?.048f:.06f;
    if(i==0){var cloth=Material("ZookeeperKhaki",new Color(.50f,.55f,.28f));foreach(var r in p.GetComponentsInChildren<MeshRenderer>())if(r.name=="Green shirt"||r.name=="Sleeve"||r.name=="Badge backing"){r.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(r);}}
    p.leftSlot=Group(ids[i]+" left",slots);p.rightSlot=Group(ids[i]+" right",slots);float x=i%2==1?7.5f:9.5f,z=i<3?2.8f:-1.6f;p.leftSlot.position=new Vector3(-x,.43f,z);p.rightSlot.position=new Vector3(x,.43f,z);if(i==0)p.Sit(g.boat.seat);else p.Place(RiverBank.Left);p.FaceBadge(g.environment.levelCamera);g.people[i]=p;d.people[i]=new FerryPersonDefinition{id=ids[i],role=FerryRole.Family,cannotRow=i!=0,prefab=prefab};PrefabUtility.RecordPrefabInstancePropertyModifications(p);PrefabUtility.RecordPrefabInstancePropertyModifications(p.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(p.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(p.badge.transform);
   }
   AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/AnimalKingdom.asset");g.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/KnightsAndSquires.asset");previous.nextLevelScene="Level11_AnimalKingdom";EditorUtility.SetDirty(previous);var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=11,title="The Animal Kingdom",sceneName="Level11_AnimalKingdom"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
  }
  static UnattendedRule Rule(string predator,string prey)=>new UnattendedRule{predator=predator,prey=prey,explanation=predator+" eats "+prey+" without the zookeeper."};
  static void Badge(FerryPerson p,Color color,float height)
  {
   var b=new GameObject("Name badge",typeof(TextMesh));b.transform.SetParent(p.transform,false);b.transform.localPosition=Vector3.up*height;p.badge=b.GetComponent<TextMesh>();p.badge.anchor=TextAnchor.MiddleCenter;p.badge.fontSize=64;p.badge.color=Color.white;Cube("Badge backing",b.transform,new Vector3(0,0,.025f),new Vector3(1.25f,.34f,.02f),Material("ZooBadge"+p.name,color));
  }
  static GameObject CreateAnimal(string name)
  {
   string path="Assets/RiverCrossing/Prefabs/"+name+".prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null)return existing;var root=new GameObject(name,typeof(FerryPerson),typeof(FerryAnimal),typeof(BoxCollider));var p=root.GetComponent<FerryPerson>();p.isCargo=true;p.animalRig=root.GetComponent<FerryAnimal>();p.seatOffset=new Vector3(0,.33f,0);var rig=p.animalRig;var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");var coat=Material(name+"Coat",name=="Lion"?new Color(.78f,.52f,.18f):name=="Horse"?new Color(.46f,.24f,.12f):new Color(.82f,.80f,.64f));var dark=Material("ZooCharcoal",new Color(.13f,.10f,.08f));var white=Material("ZooEyeWhite",new Color(.98f,.96f,.85f));
   Shape("Body",root.transform,new Vector3(0,.72f,0),new Vector3(.60f,.32f,.29f),round,coat);rig.legs=new Transform[4];for(int i=0;i<4;i++){var leg=Group("Leg "+i,root.transform);leg.localPosition=new Vector3(i<2?-.37f:.37f,.50f,i%2==0?-.20f:.20f);rig.legs[i]=leg;Shape("Leg",leg,new Vector3(0,-.21f,0),new Vector3(.075f,.26f,.075f),round,coat);Cube("Paw or hoof",leg,new Vector3(.025f,-.43f,0),new Vector3(.18f,.12f,.17f),name=="Lion"?coat:dark);}
   rig.head=Group("Animated animal head",root.transform);rig.head.localPosition=new Vector3(.53f,name=="Horse"?1.22f:1.0f,0);if(name=="Horse")Shape("Neck",root.transform,new Vector3(.38f,.95f,0),new Vector3(.20f,.45f,.23f),round,coat);if(name=="Lion")Shape("Mane",rig.head,new Vector3(-.09f,.02f,0),new Vector3(.32f,.36f,.36f),round,Material("LionMane",new Color(.39f,.20f,.07f)));
   Shape("Face",rig.head,Vector3.zero,new Vector3(.25f,.25f,.23f),round,coat);Shape("Muzzle",rig.head,new Vector3(.23f,-.07f,0),new Vector3(name=="Horse"?.28f:.17f,.12f,.17f),round,coat);Shape("Nose",rig.head,new Vector3(name=="Horse"?.47f:.38f,-.04f,0),new Vector3(.04f,.065f,.10f),round,dark);
   for(int side=-1;side<=1;side+=2){Shape("Ear",rig.head,new Vector3(-.03f,.23f,side*.18f),new Vector3(.075f,.12f,.06f),round,coat);Shape("Eye",rig.head,new Vector3(.16f,.065f,side*.20f),new Vector3(.068f,.078f,.033f),round,white);Shape("Pupil",rig.head,new Vector3(.18f,.06f,side*.227f),new Vector3(.032f,.047f,.018f),round,dark);if(name=="Goat"){var horn=Shape("Horn",rig.head,new Vector3(-.05f,.22f,side*.12f),new Vector3(.055f,.3f,.055f),Cone(),dark);horn.transform.localRotation=Quaternion.Euler(0,0,25);}}
   if(name=="Horse")for(int i=0;i<5;i++)Shape("Mane tuft",root.transform,new Vector3(.18f,.90f+i*.09f,0),new Vector3(.12f,.12f,.25f),round,dark);if(name=="Goat")Shape("Beard",rig.head,new Vector3(.13f,-.26f,0),new Vector3(.07f,.17f,.07f),round,dark);
   rig.tail=Group("Tail",root.transform);rig.tail.localPosition=new Vector3(-.56f,.80f,0);Shape("Tail length",rig.tail,new Vector3(-.16f,-.10f,0),new Vector3(.22f,.055f,.055f),round,name=="Lion"?coat:dark);Shape("Tail tip",rig.tail,new Vector3(-.34f,-.12f,0),new Vector3(.10f,.10f,.08f),round,dark);var collider=root.GetComponent<BoxCollider>();collider.center=new Vector3(.1f,.75f,0);collider.size=new Vector3(1.65f,1.45f,.65f);Badge(p,new Color(.23f,.32f,.26f),name=="Horse"?1.9f:1.65f);var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
  }
  static GameObject CreateHay()
  {
   const string path="Assets/RiverCrossing/Prefabs/Hay.prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null)return existing;var root=new GameObject("Hay",typeof(FerryPerson),typeof(BoxCollider));var p=root.GetComponent<FerryPerson>();p.isCargo=true;p.seatOffset=new Vector3(0,.40f,0);var straw=Material("HayStraw",new Color(.83f,.65f,.22f));var rope=Material("HayBindings",new Color(.36f,.25f,.10f));Cube("Hay bale",root.transform,new Vector3(0,.36f,0),new Vector3(1,.70f,.65f),straw);for(int i=-1;i<=1;i+=2)Cube("Binding",root.transform,new Vector3(i*.28f,.36f,0),new Vector3(.045f,.72f,.67f),rope);var c=root.GetComponent<BoxCollider>();c.center=new Vector3(0,.36f,0);c.size=new Vector3(1,.72f,.67f);Badge(p,new Color(.43f,.32f,.10f),1.2f);var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
  }
 }
}

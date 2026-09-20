using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class OneWayRaftSetup
 {
  public const string ScenePath="Assets/Scenes/Level34_OneWayRaft.unity";
  [MenuItem("River Crossing/Levels/Create One-Way Raft")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="OneWayRaft";definition.levelNumber=34;definition.completionId="Level35";definition.displayTitle="THE ONE-WAY RAFT";definition.objective="Bring all four travelers across the enchanted river.";definition.capacity=2;definition.people=new FerryPersonDefinition[4];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;definition.noBankRestrictions=true;definition.shiftingRaft=true;
   definition.capacityText="SHIFTING ENCHANTMENT - MAXIMUM 2 PEOPLE";
   definition.ruleText=new[]{"Forward trips alternate: exactly 2 people, then exactly 1, repeating.","Every return trip carries exactly 1 person. The same person cannot make consecutive return trips.","Everyone can row. Return trips do not change the next forward capacity."};
   definition.helpText=new[]{"Check NEXT ACROSS and LAST RETURN before boarding. Tap a traveler again to unload.","GO lights up only for a legal crew. Undo restores the enchantment and the last returner."};definition.completionText="All four travelers mastered the shifting enchantment.";definition.failureAdvice="Match the forward capacity and choose a different returner each time.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/OneWayRaft.asset");game.definition=definition;game.name="Level 34 Controller";game.people=new FerryPerson[4];
   var slots=Group("Enchanted raft shore positions");
   for(int i=0;i<4;i++)
   {
    string id=((char)('A'+i)).ToString();var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/RaftTraveller"+id+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=id;actor.badge.text=id;actor.transform.localScale=Vector3.one*.72f;actor.Character.idleOffset=i*.63f;actor.role=FerryRole.Family;
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=4.5f-i*2.5f,x=7.8f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   ReplaceBoat(game);
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/UnstableIsotope.asset");bridge.nextLevelScene="Level34_OneWayRaft";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=34,minimumScore=9,title="The One-Way Raft",sceneName="Level34_OneWayRaft"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void ReplaceBoat(PopulationCrossingController game)
        {
            var old=game.boat;var position=old.transform.position;var rotation=old.transform.rotation;
            var root=Group("Enchanted single raft");var raft=root.gameObject.AddComponent<CrossingBoat>();raft.visuals=Group("Raft visuals",root);
            var wood=Material("EnchantedRaftWood",new Color(.52f,.31f,.14f));var rope=Material("EnchantedRaftRope",new Color(.82f,.69f,.40f));var rune=Material("EnchantedRaftRune",new Color(.24f,.85f,.86f));
            for(int i=0;i<6;i++){var log=GameObject.CreatePrimitive(PrimitiveType.Cylinder);log.name="Raft timber";log.transform.SetParent(raft.visuals,false);log.transform.localPosition=new Vector3(0,.1f,(i-2.5f)*.28f);log.transform.localRotation=Quaternion.Euler(0,0,90);log.transform.localScale=new Vector3(.29f,1.7f,.29f);Object.DestroyImmediate(log.GetComponent<Collider>());log.GetComponent<Renderer>().sharedMaterial=wood;if(i==0)raft.hull=log.GetComponent<Renderer>();}
            foreach(float x in new[]{-1.25f,1.25f})Cube("Timber binding",raft.visuals,new Vector3(x,.255f,0),new Vector3(.065f,.045f,1.7f),rope);
            raft.seat=Object.Instantiate(old.seat,raft.visuals);raft.companionSeat=Object.Instantiate(old.companionSeat,raft.visuals);raft.cargoSeat=raft.companionSeat;raft.extraPassengerSeats=new Transform[0];
            raft.nearOar=Object.Instantiate(old.nearOar,raft.visuals);raft.farOar=Object.Instantiate(old.farOar,raft.visuals);
            foreach(float x in new[]{-.9f,.9f}){Cube("Magic rune",raft.visuals,new Vector3(x,.27f,0),new Vector3(.11f,.045f,.55f),rune);Cube("Magic rune bar",raft.visuals,new Vector3(x,.27f,.2f),new Vector3(.4f,.045f,.08f),rune);}
            var collider=root.gameObject.AddComponent<BoxCollider>();collider.center=new Vector3(0,.25f,0);collider.size=new Vector3(3.5f,.6f,1.7f);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root.gameObject,"Assets/RiverCrossing/Prefabs/EnchantedRaft.prefab");Object.DestroyImmediate(root.gameObject);Object.DestroyImmediate(old.gameObject);
            game.boat=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<CrossingBoat>();game.boat.transform.SetPositionAndRotation(position,rotation);PrefabUtility.RecordPrefabInstancePropertyModifications(game.boat.transform);
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level34.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

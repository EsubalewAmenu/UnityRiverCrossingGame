using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
 public static class ThreeWayFeudSetup
 {
  public const string ScenePath="Assets/Scenes/Level32_ThreeWayFeud.unity";
  [MenuItem("River Crossing/Levels/Create Three-Way Feud")]
  public static void Create()
  {
   if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);CaptureThumbnail(Object.FindFirstObjectByType<PopulationCrossingController>());return;}
   var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level06_ADifferentBoat.unity");
   var game=Object.FindFirstObjectByType<PopulationCrossingController>();foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
   var definition=ScriptableObject.CreateInstance<PopulationLevelDefinition>();definition.name="ThreeWayFeud";definition.levelNumber=32;definition.completionId="Level33";definition.displayTitle="THE THREE-WAY FEUD";definition.objective="Bring all three clans and the Mediator safely across.";definition.capacity=2;definition.people=new FerryPersonDefinition[7];definition.boardingDuration=.85f;definition.crossingDuration=3.3f;definition.disembarkingDuration=.85f;
   definition.clanFeud=new ClanFeudRule{mediatorId="M",clanA=new[]{"A1","A2"},clanB=new[]{"B1","B2"},clanC=new[]{"C1","C2"}};
   definition.ruleText=new[]{"Without the Mediator: A fights B, B fights C, and C fights A when the attackers outnumber their rivals.","Equal numbers are safe. An absent clan cannot be attacked.","M protects only the bank they are on, never a bank while aboard.","One or two people can cross. Everyone can row, including M."};
   definition.helpText=new[]{"Colors and labels identify Clans A, B and C. M is the neutral Mediator.","Tap up to two people, then press GO. Plan which bank needs M before leaving."};definition.completionText="All six clan members and the Mediator are safely across.";definition.hintNudge="M can calm an unequal bank. Keep the other bank balanced, or leave only clans that cannot fight.";definition.failureAdvice="Keep the Mediator on the unsafe bank, or change the group sizes. The Mediator cannot protect a bank while aboard.";
   AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/ThreeWayFeud.asset");game.definition=definition;game.name="Level 32 Controller";game.people=new FerryPerson[7];
   var slots=Group("Clan shore positions");
   for(int i=0;i<7;i++)
   {
    int clan=i/2;bool mediator=i==6;string id=mediator?"M":((char)('A'+clan)).ToString()+(i%2+1);var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i%2==0?"Husband":"Wife")+".prefab");
    var actor=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();actor.id=id;actor.name=mediator?"M - Mediator":id;actor.badge.text=id;actor.transform.localScale=Vector3.one*.72f;actor.Character.idleOffset=i*.63f;actor.role=FerryRole.Family;
    Color[] colors={new Color(.75f,.25f,.14f),new Color(.15f,.42f,.76f),new Color(.5f,.26f,.68f),new Color(.88f,.87f,.68f)};var cloth=Material("FeudClan"+clan,colors[clan]);if(mediator)actor.badge.color=new Color(.1f,.16f,.18f);
    foreach(var renderer in actor.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Badge backing"||renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
    actor.leftSlot=Group(id+" left",slots);actor.rightSlot=Group(id+" right",slots);
    float z=4.8f-clan*2.5f,x=i%2==0?7.1f:9.1f;
    actor.leftSlot.position=new Vector3(-x,.43f,z);actor.rightSlot.position=new Vector3(x,.43f,z);actor.Place(RiverBank.Left);actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
    definition.people[i]=new FerryPersonDefinition{id=id,role=actor.role,prefab=prefab};
    PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.Character);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
   }
   EditorUtility.SetDirty(definition);game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
   var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Add(new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
   var bridge=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/FiveCouples.asset");bridge.nextLevelScene="Level32_ThreeWayFeud";EditorUtility.SetDirty(bridge);
   var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=32,minimumScore=11,title="The Three-Way Feud",sceneName="Level32_ThreeWayFeud"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
  }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level32.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
 }
}

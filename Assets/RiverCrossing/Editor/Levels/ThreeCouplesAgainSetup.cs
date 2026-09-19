using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class ThreeCouplesAgainSetup
    {
        public const string ScenePath="Assets/Scenes/Level26_ThreeCouplesAgain.unity";
        [MenuItem("River Crossing/Levels/Create Three Couples Again")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level03_JealousHusbands.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            var d=Object.Instantiate(game.Puzzle);d.name="ThreeCouplesAgain";
            d.levelNumber=26;d.completionId="Level27";d.displayTitle="THREE COUPLES & THE TRUNK";d.nextLevelScene="";
            d.objective="Bring all six people and the locked trunk safely across.";
            d.capacity=2;d.capacityText="BOAT: 2 SEATS - TRUNK USES 1";d.counterLabel="PEOPLE / CARGO";
            d.ruleText=new[]{"A wife cannot stay with another husband unless her own is present.","All husbands and W1 (the sailor) can row. W2 and W3 cannot.","Only H1, the key holder, can travel with the trunk.","The trunk uses one seat and may wait safely on either bank."};
            d.helpText=new[]{"Matching colors and numbers identify each couple.","W1 SAILOR can return the boat; H1 KEY is the trunk's only escort."};
            d.cargoEscortRules=new[]{new CargoEscortRule{cargoId="Trunk",escortIds=new[]{"H1"},explanation="Only H1, the key holder, can accompany the trunk."}};
            d.completionText="All three couples and the locked trunk are safely across.";
            d.hintNudge="Plan around W1's return trips and H1's responsibility for the trunk.";
            d.failureAdvice="Keep wives with their own husbands around other husbands. Use W1 to row, and H1 to carry the trunk.";
            foreach(var person in d.people)person.cannotRow=person.id=="W2"||person.id=="W3";
            game.definition=d;game.name="Level 26 Controller";
            foreach(var actor in game.people)
            {
                actor.role=actor.id.StartsWith("H")?FerryRole.Husband:FerryRole.Wife;
                if(actor.id=="W1"||actor.id=="H1")
                {
                    actor.badge.text=actor.id=="W1"?"W1 SAILOR":"H1 KEY";actor.badge.characterSize=.053f;
                    var backing=actor.badge.transform.Find("Badge backing");backing.localScale=new Vector3(actor.id=="W1"?1.5f:1.2f,.3f,.02f);
                    PrefabUtility.RecordPrefabInstancePropertyModifications(backing);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);
                }
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);
            }
            var prefab=CreateTrunk();var trunk=((GameObject)PrefabUtility.InstantiatePrefab(prefab)).GetComponent<FerryPerson>();
            trunk.id="Trunk";trunk.role=FerryRole.Cargo;trunk.isCargo=true;trunk.name="Locked trunk";
            trunk.transform.localScale=Vector3.one*.75f;trunk.badge.text="TRUNK";trunk.badge.characterSize=.058f;
            var badge=trunk.badge.transform.Find("Badge backing");badge.localScale=new Vector3(1.1f,.3f,.02f);
            var slots=Group("Trunk shore positions");trunk.leftSlot=Group("Trunk left",slots);trunk.rightSlot=Group("Trunk right",slots);
            trunk.leftSlot.position=new Vector3(-7.2f,.43f,-6.6f);trunk.rightSlot.position=new Vector3(7.2f,.43f,-6.6f);trunk.Place(RiverBank.Left);trunk.FaceBadge(game.environment.levelCamera);
            PrefabUtility.RecordPrefabInstancePropertyModifications(trunk);PrefabUtility.RecordPrefabInstancePropertyModifications(trunk.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(trunk.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(trunk.badge.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(badge);
            var actors=new List<FerryPerson>(game.people){trunk};game.people=actors.ToArray();
            var people=new List<FerryPersonDefinition>(d.people){new FerryPersonDefinition{id="Trunk",role=FerryRole.Cargo,cannotRow=true,prefab=prefab}};d.people=people.ToArray();
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/ThreeCouplesAgain.asset");
            game.environment.ApplyLighting();EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/LeakyBucket.asset");previous.nextLevelScene="Level26_ThreeCouplesAgain";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=26,minimumScore=17,title="Three Couples & the Trunk",sceneName="Level26_ThreeCouplesAgain"}};
            catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
            CaptureThumbnail(game);
        }
        static GameObject CreateTrunk()
        {
            const string path="Assets/RiverCrossing/Prefabs/LockedTrunk.prefab";
            var prior=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(prior!=null)return prior;
            var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/SealedRelic.prefab"));
            PrefabUtility.UnpackPrefabInstance(root,PrefabUnpackMode.Completely,InteractionMode.AutomatedAction);root.name="Locked trunk";
            var brass=Material("TrunkBrass",new Color(.85f,.63f,.20f));var dark=Material("TrunkLock",new Color(.13f,.17f,.19f));
            Cube("Padlock",root.transform,new Vector3(0,.52f,.40f),new Vector3(.25f,.26f,.12f),brass);
            Cube("Keyhole",root.transform,new Vector3(0,.53f,.468f),new Vector3(.045f,.10f,.012f),dark);
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);return prefab;
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level26.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
    }
}

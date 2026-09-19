using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class LeakyBucketSetup
    {
        public const string ScenePath="Assets/Scenes/Level25_LeakyBucket.unity";
        [MenuItem("River Crossing/Levels/Create Leaky Bucket")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            d.levelNumber=25;d.completionId="Level26";d.displayTitle="THE LEAKY BUCKET";
            d.objective="Deliver all three potions with at least 2 full containers of power.";
            d.capacity=3;d.fixedRowerId="You";d.noBankRestrictions=true;
            d.potionRule=new PotionRule{containerIds=new[]{"A","B","C"},requiredPower=2};
            d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
            d.capacityText="BOAT: YOU + 2 POTIONS";d.counterLabel="TRAVELLER / POTIONS";
            d.ruleText=new[]{"Every trip halves one aboard potion's remaining power.","Choose a potion to DRAIN before pressing GO, including returns.","Deliver all three. Keep at least 2 full containers of power."};
            d.helpText=new[]{"Tap potions to board or unload. You stay at the oars.","Choose the aboard potion that loses power with the DRAIN buttons.","A returning potion can be drained again. Planning costs no power."};
            d.failureAdvice="Preserve two full potions. Reuse the weakened one for return trips.";
            game.definition=d;game.name="Level 25 Controller";game.people=new FerryPerson[4];d.people=new FerryPersonDefinition[4];
            var slots=Group("Potion shore positions");
            string[] ids={"You","A","B","C"};
            CreatePotion();
            for(int i=0;i<4;i++)
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i==0?"Husband":"GlowingPotion")+".prefab");
                var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();
                actor.id=ids[i];actor.role=i==0?FerryRole.Family:FerryRole.Cargo;root.name=ids[i];root.transform.localScale=Vector3.one*(i==0?.72f:.68f);
                actor.badge.text=i==0?"YOU":ids[i]+" 100%";actor.badge.characterSize=.065f;
                var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.35f,.3f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);
                actor.leftSlot.position=new Vector3(-7.6f,.43f,4.2f-i*2.5f);actor.rightSlot.position=new Vector3(7.6f,.43f,4.2f-i*2.5f);
                if(i==0)actor.Sit(game.boat.seat);else actor.Place(RiverBank.Left);
                actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                d.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=i>0,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            // The shared family boat provides the same environment and seating system.
            if(game.boat.extraPassengerSeats==null||game.boat.extraPassengerSeats.Length==0)
            {
                var seat=Group("Second potion seat",game.boat.visuals);seat.localPosition=new Vector3(.55f,.6f,-.35f);game.boat.extraPassengerSeats=new[]{seat};PrefabUtility.RecordPrefabInstancePropertyModifications(game.boat);
            }
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/LeakyBucket.asset");
            EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/VampireHunters.asset");previous.nextLevelScene="Level25_LeakyBucket";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=25,minimumScore=3,title="The Leaky Bucket",sceneName="Level25_LeakyBucket"}};
            catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
        }
        static void CreatePotion()
        {
            const string path="Assets/RiverCrossing/Prefabs/GlowingPotion.prefab";
            if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)return;
            var root=new GameObject("Glowing potion",typeof(FerryPerson),typeof(BoxCollider));
            var actor=root.GetComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;actor.seatOffset=new Vector3(0,.15f,0);
            var potion=Material("PotionGlow",new Color(.18f,.9f,.65f));potion.EnableKeyword("_EMISSION");potion.SetColor("_EmissionColor",new Color(.1f,.75f,.42f)*1.8f);EditorUtility.SetDirty(potion);
            var frame=Material("PotionBottleFrame",new Color(.15f,.36f,.38f));var cork=Material("PotionCork",new Color(.52f,.30f,.14f));
            var sphere=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/FacetedSphere.asset");if(sphere==null)sphere=FacetedSphere();
            Shape("Potion liquid",root.transform,new Vector3(0,.65f,0),new Vector3(.58f,.8f,.58f),sphere,potion);
            Cube("Bottle base",root.transform,new Vector3(0,.12f,0),new Vector3(.75f,.16f,.75f),frame);
            foreach(float x in new[]{-.43f,.43f})Cube("Bottle rim",root.transform,new Vector3(x,.65f,0),new Vector3(.07f,1,.08f),frame);
            Shape("Bottle neck",root.transform,new Vector3(0,1.37f,0),new Vector3(.25f,.28f,.25f),sphere,frame);
            Cube("Cork",root.transform,new Vector3(0,1.61f,0),new Vector3(.32f,.19f,.32f),cork);
            var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab").GetComponent<FerryPerson>();
            actor.badge=Object.Instantiate(source.badge,root.transform);actor.badge.transform.localPosition=new Vector3(0,2.05f,0);actor.badge.text="POTION";
            var hit=root.GetComponent<BoxCollider>();hit.center=new Vector3(0,.8f,0);hit.size=new Vector3(1,1.7f,1);
            PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
        }
    }
}

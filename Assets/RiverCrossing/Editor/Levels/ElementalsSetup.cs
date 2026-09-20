using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class ElementalsSetup
    {
        public const string ScenePath="Assets/Scenes/Level29_Elementals.unity";
        [MenuItem("River Crossing/Levels/Create Elementals")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;
            if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");
            var game=Object.FindFirstObjectByType<PopulationCrossingController>();
            foreach(var person in game.people)Object.DestroyImmediate(person.gameObject);
            var d=ScriptableObject.CreateInstance<PopulationLevelDefinition>();
            d.levelNumber=29;d.completionId="Level30";d.displayTitle="FIRE, WATER & AIR";
            d.objective="Bring all three elementals and the Warding Totem across.";
            d.capacity=3;d.fixedRowerId="Summoner";d.noBankRestrictions=true;
            d.elementalWard=new ElementalWardRule{summonerId="Summoner",totemId="Totem",elementalIds=new[]{"Fire","Water","Air"}};
            d.boardingDuration=.85f;d.crossingDuration=3.3f;d.disembarkingDuration=.85f;
            d.capacityText="BOAT: SUMMONER + 1 ELEMENTAL + TOTEM";d.counterLabel="TRAVELLERS / TOTEM";
            d.ruleText=new[]{"Any two elementals cause a disaster without protection.","You or the totem protect the bank you are on.","The totem has its own slot: carry it with one elemental.","Deliver Fire, Water, Air and the totem. You may return alone."};
            d.helpText=new[]{"Fire + Water extinguish; Fire + Air cause a firestorm; Water + Air cause a hurricane.","A totem aboard cannot protect either shore during a crossing."};
            d.completionText="All three elementals and the Warding Totem are safely across.";
            d.failureAdvice="Leave the totem with any pair you leave behind. Its own cargo slot keeps the elemental seat free.";
            d.hintNudge="Move the ward when each shore has only one elemental left behind.";
            game.definition=d;game.name="Level 29 Controller";game.people=new FerryPerson[5];d.people=new FerryPersonDefinition[5];
            var slots=Group("Elemental shore positions");
            string[] ids={"Summoner","Fire","Water","Air","Totem"};
            CreateArt();
            for(int i=0;i<5;i++)
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+(i==0?"Husband":ids[i]=="Totem"?"WardingTotem":ids[i]+"Elemental")+".prefab");
                var root=(GameObject)PrefabUtility.InstantiatePrefab(prefab);var actor=root.GetComponent<FerryPerson>();
                actor.id=ids[i];actor.role=i==0?FerryRole.Family:FerryRole.Cargo;root.name=ids[i];root.transform.localScale=Vector3.one*(i==0?.72f:.68f);
                actor.badge.text=ids[i].ToUpperInvariant();actor.badge.characterSize=.065f;
                var backing=actor.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.35f,.3f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                actor.leftSlot=Group(ids[i]+" left",slots);actor.rightSlot=Group(ids[i]+" right",slots);
                actor.leftSlot.position=new Vector3(-7.6f,.43f,6.0f-i*2.5f);actor.rightSlot.position=new Vector3(7.6f,.43f,6.0f-i*2.5f);
                if(i==0)actor.Sit(game.boat.seat);else actor.Place(RiverBank.Left);
                actor.FaceBadge(game.environment.levelCamera);game.people[i]=actor;
                d.people[i]=new FerryPersonDefinition{id=ids[i],role=actor.role,cannotRow=i>0,prefab=prefab};
                PrefabUtility.RecordPrefabInstancePropertyModifications(actor);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(actor.badge.transform);
            }
            // The shared family boat provides the same environment and seating system.
            if(game.boat.extraPassengerSeats==null||game.boat.extraPassengerSeats.Length==0)
            {
                var seat=Group("Totem seat",game.boat.visuals);seat.localPosition=new Vector3(.55f,.6f,-.35f);game.boat.extraPassengerSeats=new[]{seat};PrefabUtility.RecordPrefabInstancePropertyModifications(game.boat);
            }
            AssetDatabase.CreateAsset(d,"Assets/RiverCrossing/Levels/Elementals.asset");
            EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes){new EditorBuildSettingsScene(ScenePath,true)};EditorBuildSettings.scenes=builds.ToArray();
            var previous=AssetDatabase.LoadAssetAtPath<IslandDefinition>("Assets/RiverCrossing/Levels/IslandStop.asset");previous.nextLevelScene="Level29_Elementals";EditorUtility.SetDirty(previous);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=29,minimumScore=5,title="Fire, Water & Air",sceneName="Level29_Elementals"}};
            catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();CaptureThumbnail(game);
        }
        static void CreateArt()
        {
            string[] names={"Fire","Water","Air","Totem"};Color[] colors={new Color(1,.25f,.035f),new Color(.05f,.55f,1),new Color(.75f,.94f,1),new Color(.62f,.27f,1)};
            var sphere=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/FacetedSphere.asset");var cone=Cone();
            var dark=Material("ElementalEyes",new Color(.06f,.10f,.17f));var stone=Material("WardStone",new Color(.25f,.20f,.34f));
            for(int i=0;i<4;i++)
            {
                string path="Assets/RiverCrossing/Prefabs/"+(i==3?"WardingTotem":names[i]+"Elemental")+".prefab";if(AssetDatabase.LoadAssetAtPath<GameObject>(path)!=null)continue;
                var root=new GameObject(names[i],typeof(FerryPerson),typeof(BoxCollider));var actor=root.GetComponent<FerryPerson>();actor.isCargo=true;actor.role=FerryRole.Cargo;actor.seatOffset=new Vector3(0,.1f,0);
                var glow=Material(names[i]+"ElementGlow",colors[i]);glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",colors[i]*.65f);EditorUtility.SetDirty(glow);
                var body=Group("Element body",root.transform);
                if(i==3)
                {
                    Cube("Stone base",body,new Vector3(0,.18f,0),new Vector3(.8f,.36f,.8f),stone);Cube("Ward pillar",body,new Vector3(0,.8f,0),new Vector3(.42f,1,.42f),stone);
                    Shape("Ward crystal",body,new Vector3(0,1.65f,0),new Vector3(.4f,.58f,.4f),sphere,glow);
                    var ring=new GameObject("Ward halo",typeof(LineRenderer));ring.transform.SetParent(root.transform,false);var line=ring.GetComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=40;line.widthMultiplier=.06f;line.sharedMaterial=glow;
                    for(int n=0;n<40;n++){float a=n*Mathf.PI*2/40;line.SetPosition(n,new Vector3(Mathf.Cos(a)*1.25f,.12f,Mathf.Sin(a)*1.25f));}
                }
                else
                {
                    var slime=root.AddComponent<FerrySlime>();slime.body=body;slime.offset=i*.8f;slime.eyes=new Transform[0];actor.slimeRig=slime;
                    Shape("Element core",body,new Vector3(0,.85f,0),new Vector3(.56f,.75f,.48f),sphere,glow);
                    if(i==0)for(int n=0;n<3;n++)Shape("Flame",body,new Vector3((n-1)*.27f,1.15f,0),new Vector3(.25f,.8f-(n%2)*.2f,.25f),cone,glow);
                    if(i==1)Shape("Water crest",body,new Vector3(0,1.35f,0),new Vector3(.4f,.8f,.35f),cone,glow);
                    if(i==2)for(int n=0;n<5;n++)Shape("Air cloud",body,new Vector3(Mathf.Sin(n*1.7f)*.45f,.45f+n*.23f,0),new Vector3(.5f,.22f,.4f),sphere,glow);
                    foreach(float x in new[]{-.19f,.19f})Shape("Eye",body,new Vector3(x,1.15f,.42f),new Vector3(.07f,.11f,.05f),sphere,dark);
                }
                var source=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/Husband.prefab").GetComponent<FerryPerson>();actor.badge=Object.Instantiate(source.badge,root.transform);actor.badge.transform.localPosition=new Vector3(0,2.4f,0);actor.badge.text=names[i].ToUpperInvariant();actor.badge.transform.Find("Badge backing").GetComponent<Renderer>().sharedMaterial=glow;
                var hit=root.GetComponent<BoxCollider>();hit.center=new Vector3(0,1,0);hit.size=new Vector3(1.25f,2,1.1f);PrefabUtility.SaveAsPrefabAsset(root,path);Object.DestroyImmediate(root);
            }
        }
        static void CaptureThumbnail(PopulationCrossingController game)
        {
            var camera=game.environment.levelCamera;var target=new RenderTexture(640,360,24);target.Create();
            var prior=RenderTexture.active;var old=camera.targetTexture;var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
            try{camera.targetTexture=target;camera.aspect=16f/9;camera.Render();RenderTexture.active=target;pixels.ReadPixels(new Rect(0,0,640,360),0,0);pixels.Apply();File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level29.png",pixels.EncodeToPNG());}
            finally{RenderTexture.active=prior;camera.targetTexture=old;camera.ResetAspect();target.Release();Object.DestroyImmediate(target);Object.DestroyImmediate(pixels);}
            AssetDatabase.Refresh();
        }
    }
}

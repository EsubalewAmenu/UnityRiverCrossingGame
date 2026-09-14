using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class FirstCrossingSetup
    {
        public const string ScenePath = "Assets/Scenes/Level00_Introduction.unity";

        [MenuItem("River Crossing/Levels/Polish First Crossing Camera")]
        public static void Polish()
        {
            if(EditorApplication.isPlaying) return;
            var game=Object.FindFirstObjectByType<TutorialCrossing>(); if(game==null) return;
            var camera=game.levelCamera;
            camera.orthographic=false; camera.fieldOfView=45; camera.farClipPlane=180;
            camera.transform.position=new Vector3(0,9,-16); camera.transform.LookAt(new Vector3(0,.25f,2));
            camera.backgroundColor=new Color(.57f,.82f,.84f);
            RenderSettings.fogStartDistance=36; RenderSettings.fogEndDistance=95;
            Bank(-1); Bank(1); Shore(-1); Shore(1);
            var vertices=new List<Vector3> { new Vector3(-30,0,-30),new Vector3(-30,0,140),new Vector3(30,0,140),new Vector3(30,0,-30) };
            SaveMesh("RiverSurface",vertices,new List<int>{0,1,2,0,2,3});
            if(GameObject.Find("Distant valley")==null)
            {
                var vista=Group("Distant valley");
                var mountain=Material("ValleyMountains",new Color(.43f,.57f,.44f));
                var distantTree=Material("DistantPines",new Color(.33f,.52f,.31f));
                var clouds=Material("CloudCream",new Color(.94f,.97f,.90f));
                var cone=Cone(); var sphere=FacetedSphere();
                for(int i=0;i<7;i++)
                {
                    float x=(i-3)*12;
                    Shape("Valley peak",vista,new Vector3(x,0,65+Mathf.Abs(i-3)*2),new Vector3(14,10+(i%3)*3,11),cone,mountain);
                }
                for(int i=0;i<16;i++)
                {
                    float z=30+i*2.5f;
                    foreach(int side in new[]{-1,1}) Shape("Distant pine",vista,new Vector3(side*(7+i%4),.3f,z),new Vector3(1.1f,3.2f,1.1f),cone,distantTree);
                }
                for(int i=0;i<5;i++) Shape("Soft cloud",vista,new Vector3(-19+i*10,15+i%2*2,62),new Vector3(5,1.2f,1.5f),sphere,clouds);
            }
            // Keep the playable shoreline and exit unobstructed.
            var trees=GameObject.Find("Trees, rocks and reeds");
            if(trees!=null) foreach(Transform child in trees.transform)
                if(child.name=="Low-poly tree"&&Mathf.Abs(child.position.z)<5&&Mathf.Abs(child.position.x)<11)
                    child.position+=new Vector3(Mathf.Sign(child.position.x)*4,0,0);
            EditorSceneManager.MarkSceneDirty(game.gameObject.scene); EditorSceneManager.SaveScene(game.gameObject.scene);
            AssetDatabase.SaveAssets();
        }
        [MenuItem("River Crossing/Levels/Create First Crossing")]
        public static void Create()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("Stop Play mode before authoring the level."); return; }
            if (File.Exists(ScenePath)) { Debug.Log("First crossing already exists; open it from the Scenes folder."); return; }
            var previous = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(.72f,.84f,.88f);
            RenderSettings.ambientEquatorColor = new Color(.62f,.72f,.55f);
            RenderSettings.ambientGroundColor = new Color(.35f,.42f,.33f);
            RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(.57f,.82f,.84f); RenderSettings.fogStartDistance = 34; RenderSettings.fogEndDistance = 80;
            var sunlight = new GameObject("Afternoon sunlight",typeof(Light));
            sunlight.transform.rotation = Quaternion.Euler(48,-32,0);
            var light = sunlight.GetComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.25f; light.color = new Color(1,.95f,.81f); light.shadows = LightShadows.Soft;
            var cameraObject = new GameObject("Crossing Camera",typeof(Camera),typeof(AudioListener),typeof(UniversalAdditionalCameraData));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true; camera.orthographicSize = 7.8f; camera.nearClipPlane=.1f; camera.farClipPlane=100;
            camera.transform.position=new Vector3(0,14,-18); camera.transform.LookAt(new Vector3(0,0,3));
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.51f,.81f,.91f);
            cameraObject.GetComponent<UniversalAdditionalCameraData>().antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;

            var grass=Material("RiverGrass",new Color(.48f,.67f,.22f));
            var sand=Material("ShoreSand",new Color(.74f,.66f,.40f));
            var bark=Material("TreeBark",new Color(.34f,.23f,.12f));
            var leaf=Material("LeafLime",new Color(.51f,.69f,.17f));
            var darkLeaf=Material("LeafForest",new Color(.22f,.43f,.16f));
            var rock=Material("RiverStone",new Color(.51f,.55f,.43f));
            var wood=Material("BoatWood",new Color(.44f,.25f,.11f));
            var trim=Material("HoneyWood",new Color(.68f,.43f,.21f));
            var sphere=FacetedSphere(); var cone=Cone();
            var world=Group("River environment");
            for(int side=-1;side<=1;side+=2)
            {
                Shape(side<0?"Left bank":"Right bank",world,Vector3.zero,Vector3.one,Bank(side),grass);
                Shape("Sandy waterline",world,Vector3.zero,Vector3.one,Shore(side),sand);
            }
            var water=new GameObject("Flowing river",typeof(MeshFilter),typeof(MeshRenderer));
            water.transform.SetParent(world); water.transform.localPosition=new Vector3(0,.035f,0);
            var waterVertices=new List<Vector3> { new Vector3(-30,0,-30),new Vector3(-30,0,40),new Vector3(30,0,40),new Vector3(30,0,-30) };
            water.GetComponent<MeshFilter>().sharedMesh=SaveMesh("RiverSurface",waterVertices,new List<int>{0,1,2,0,2,3});
            var waterMaterial=new Material(Shader.Find("RiverCrossing/StylizedRiver")){name="FlowingWater"};
            AssetDatabase.CreateAsset(waterMaterial,"Assets/RiverCrossing/Art/FlowingWater.mat");
            water.GetComponent<Renderer>().sharedMaterial=waterMaterial;

            var decor=Group("Trees, rocks and reeds",world);
            var random=new System.Random(1409);
            float Random(float min,float max)=>(float)(min+random.NextDouble()*(max-min));
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<33;i++)
                {
                    float z=Random(-9,28),x=side*Random(7.4f,19);
                    if(z>-3 && z<3 && Mathf.Abs(x)<11) continue;
                    float scale=Random(.65f,1.22f);
                    var tree=Group("Low-poly tree",decor); tree.localPosition=new Vector3(x,.35f,z); tree.localScale=Vector3.one*scale;
                    Cube("Trunk",tree,new Vector3(0,1.25f,0),new Vector3(.25f,2.5f,.25f),bark);
                    if(i%3==0)
                    {
                        Shape("Pine lower",tree,new Vector3(0,1,0),new Vector3(1.25f,2.1f,1.25f),cone,darkLeaf);
                        Shape("Pine crown",tree,new Vector3(0,2,0),new Vector3(.88f,2,.88f),cone,darkLeaf);
                    }
                    else Shape("Faceted canopy",tree,new Vector3(0,2.8f,0),new Vector3(1.4f,1.7f,1.25f),sphere,leaf);
                }
                for(int i=0;i<27;i++)
                {
                    float z=Random(-12,25),x=side*(Edge(z)+Random(.1f,3));
                    if(Mathf.Abs(z)<2.2f) continue;
                    Shape("River rock",decor,new Vector3(x,.42f,z),new Vector3(Random(.2f,.6f),Random(.25f,.5f),Random(.25f,.65f)),sphere,rock);
                }
                for(int i=0;i<15;i++)
                {
                    float z=Random(-10,24),x=side*(Edge(z)-.05f);
                    if(Mathf.Abs(z)<2) continue;
                    var reeds=Group("Reeds",decor); reeds.localPosition=new Vector3(x,.08f,z);
                    for(int j=0;j<3;j++)
                    {
                        var stem=Cube("Reed",reeds,new Vector3(j*.15f,.5f,0),new Vector3(.035f,1,.035f),darkLeaf);
                        stem.transform.localRotation=Quaternion.Euler(j*6,0,j*9-9);
                        Shape("Cattail",reeds,new Vector3(j*.15f,.96f,0),new Vector3(.075f,.2f,.075f),sphere,bark);
                    }
                }
            }
            var blossom=Material("LilyBlossom",new Color(.96f,.49f,.65f));
            for(int i=0;i<14;i++)
            {
                float x=Random(-4.7f,4.7f),z=Random(-12,24);
                if(Mathf.Abs(z)<2.3f) continue;
                Shape("Lily pad",decor,new Vector3(x,.065f,z),new Vector3(.32f,.025f,.28f),sphere,darkLeaf);
                for(int petal=0;petal<5;petal++)
                {
                    float angle=petal*Mathf.PI*2/5;
                    Shape("Water lily petal",decor,new Vector3(x+Mathf.Cos(angle)*.1f,.15f,z+Mathf.Sin(angle)*.1f),new Vector3(.12f,.09f,.12f),sphere,blossom);
                }
            }
            // A welcoming dock and path mark the goal bank.
            var dock=Group("Right bank dock",world);
            for(int i=0;i<10;i++) Cube("Dock plank",dock,new Vector3(4.8f+i*.29f,.39f,0),new Vector3(.27f,.18f,1.65f),trim);
            foreach(float x in new[]{4.85f,7.2f}) foreach(float z in new[]{-.72f,.72f})
            {
                Cube("Dock post",dock,new Vector3(x,.15f,z),new Vector3(.17f,1.2f,.17f),wood);
                Shape("Post cap",dock,new Vector3(x,.8f,z),new Vector3(.13f,.09f,.13f),sphere,trim);
            }
            Cube("Left footpath",world,new Vector3(-9,.32f,0),new Vector3(5,.025f,1.35f),sand);
            Cube("Right footpath",world,new Vector3(10,.40f,0),new Vector3(5.5f,.03f,1.35f),sand);
            var fence=Group("Arrival fence",world);
            for(int i=0;i<4;i++) Cube("Fence post",fence,new Vector3(8+i*1.15f,.95f,1.25f),new Vector3(.16f,1.4f,.16f),bark);
            foreach(float y in new[]{.7f,1.25f}) Cube("Fence rail",fence,new Vector3(9.7f,y,1.25f),new Vector3(3.7f,.15f,.13f),trim);
            var flag=Group("Finish flag",world); flag.localPosition=new Vector3(7.6f,.4f,1.1f);
            Cube("Flagpole",flag,new Vector3(0,1.35f,0),new Vector3(.075f,2.7f,.075f),trim);
            var cream=Material("FlagCream",new Color(.97f,.94f,.77f)); var ink=Material("FlagInk",new Color(.15f,.26f,.26f));
            for(int x=0;x<4;x++) for(int y=0;y<3;y++) Cube("Chequer",flag,new Vector3(.13f+x*.22f,2.48f-y*.22f,0),new Vector3(.22f,.22f,.045f),(x+y)%2==0?cream:ink);

            var traveller=CreateTraveller(sphere);
            var boat=CreateBoat(wood,trim);
            var anchors=Group("Crossing anchors");
            Transform Anchor(string name,Vector3 position) { var a=Group(name,anchors); a.position=position; return a; }
            var controllerObject=new GameObject("Level 01 Controller",typeof(TutorialCrossing));
            var controller=controllerObject.GetComponent<TutorialCrossing>();
            var definition=ScriptableObject.CreateInstance<CrossingLevelDefinition>();
            definition.levelNumber=0; definition.completionId="Level1";
            AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/Level01.asset");
            controller.definition=definition; controller.traveller=traveller; controller.boat=boat; controller.levelCamera=camera;
            controller.leftLanding=Anchor("Left traveller start",new Vector3(-6.85f,.34f,0));
            controller.rightLanding=Anchor("Right traveller goal",new Vector3(7.3f,.49f,0));
            controller.leftMooring=Anchor("Left boat mooring",new Vector3(-3.9f,.08f,0));
            controller.rightMooring=Anchor("Right boat mooring",new Vector3(3.15f,.08f,0));
            traveller.transform.position=controller.leftLanding.position; traveller.transform.rotation=Quaternion.Euler(0,90,0);
            boat.transform.position=controller.leftMooring.position;
            controller.river=water.GetComponent<Renderer>();
            var audio=Group("River audio");
            AudioSource Audio(string name,string clip) { var obj=Group(name,audio); var source=obj.gameObject.AddComponent<AudioSource>(); source.clip=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/RiverCrossing/Audio/"+clip+".wav"); source.loop=true; source.playOnAwake=true; return source; }
            controller.music=Audio("Quiet music","RiverTheme"); controller.ambience=Audio("River ambience","RiverAmbience");
            var ui=new GameObject("Tutorial UI",typeof(UIDocument),typeof(TutorialHud));
            var panel=Object.Instantiate(AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/RiverCrossing/Resources/LandingPanelSettings.asset"));
            panel.name="CrossingPanelSettings"; panel.targetTexture=null;
            AssetDatabase.CreateAsset(panel,"Assets/RiverCrossing/Levels/CrossingPanelSettings.asset");
            ui.GetComponent<UIDocument>().panelSettings=panel;
            controller.hud=ui.GetComponent<TutorialHud>();
            EditorSceneManager.SaveScene(scene,ScenePath);
            if(previous.IsValid()&&!previous.isDirty) EditorSceneManager.CloseScene(previous,true);
            ConnectMenu();
            var scenes=new List<EditorBuildSettingsScene>();
            foreach(var entry in EditorBuildSettings.scenes) if(entry.path!=ScenePath) scenes.Add(entry);
            scenes.Insert(Mathf.Min(1,scenes.Count),new EditorBuildSettingsScene(ScenePath,true));
            EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets(); Selection.activeGameObject=controllerObject;
            Polish();
            Debug.Log("First crossing created, reusable prefabs saved, and Level 1 connected to the landing page.");
        }

        private static CrossingCharacter CreateTraveller(Mesh sphere)
        {
            var root=Group("Traveller"); var actor=root.gameObject.AddComponent<CrossingCharacter>();
            var skin=Material("TravellerSkin",new Color(.83f,.58f,.34f));
            var shirt=Material("TravellerShirt",new Color(.28f,.47f,.19f));
            var pants=Material("TravellerTrousers",new Color(.36f,.28f,.17f));
            var hair=Material("TravellerHair",new Color(.24f,.15f,.09f));
            var boots=Material("TravellerBoots",new Color(.18f,.15f,.11f));
            var eyes=Material("TravellerEyes",new Color(.09f,.13f,.12f));
            actor.body=Group("Body",root);
            Shape("Green shirt",actor.body,new Vector3(0,1.18f,0),new Vector3(.38f,.47f,.24f),sphere,shirt);
            Cube("Belt",actor.body,new Vector3(0,.84f,0),new Vector3(.56f,.12f,.35f),hair);
            Shape("Head",actor.body,new Vector3(0,1.92f,0),new Vector3(.30f,.35f,.29f),sphere,skin);
            Shape("Hair",actor.body,new Vector3(0,2.13f,-.035f),new Vector3(.31f,.21f,.28f),sphere,hair);
            Shape("Beard",actor.body,new Vector3(0,1.78f,.12f),new Vector3(.25f,.17f,.18f),sphere,hair);
            Shape("Nose",actor.body,new Vector3(0,1.94f,.28f),new Vector3(.085f,.09f,.095f),sphere,skin);
            for(int side=-1;side<=1;side+=2)
            {
                Shape("Eye",actor.body,new Vector3(side*.12f,2.01f,.265f),new Vector3(.035f,.04f,.025f),sphere,eyes);
                var arm=Group(side<0?"Left arm":"Right arm",actor.body); arm.localPosition=new Vector3(side*.39f,1.44f,0);
                Cube("Sleeve",arm,new Vector3(0,-.14f,0),new Vector3(.23f,.31f,.25f),shirt);
                Shape("Forearm",arm,new Vector3(0,-.4f,0),new Vector3(.105f,.22f,.11f),sphere,skin);
                Shape("Hand",arm,new Vector3(0,-.6f,.02f),new Vector3(.12f,.12f,.115f),sphere,skin);
                var leg=Group(side<0?"Left leg":"Right leg",actor.body); leg.localPosition=new Vector3(side*.16f,.79f,0);
                Cube("Trouser leg",leg,new Vector3(0,-.30f,0),new Vector3(.24f,.6f,.25f),pants);
                Cube("Boot",leg,new Vector3(0,-.68f,.07f),new Vector3(.26f,.21f,.39f),boots);
                if(side<0) { actor.leftArm=arm; actor.leftLeg=leg; } else { actor.rightArm=arm; actor.rightLeg=leg; }
            }
            var collider=root.gameObject.AddComponent<CapsuleCollider>(); collider.center=new Vector3(0,1.15f,0); collider.height=2.4f; collider.radius=.5f;
            string path="Assets/RiverCrossing/Prefabs/Traveller.prefab";
            PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,path,InteractionMode.AutomatedAction);
            return actor;
        }

        private static CrossingBoat CreateBoat(Material wood,Material trim)
        {
            var root=Group("Rowboat"); var actor=root.gameObject.AddComponent<CrossingBoat>();
            actor.visuals=Group("Boat visuals",root);
            actor.hull=Shape("Open wooden hull",actor.visuals,Vector3.zero,Vector3.one,Hull(),wood).GetComponent<Renderer>();
            for(int i=0;i<5;i++) Cube("Floorboard",actor.visuals,new Vector3(0,.11f,(i-2)*.19f),new Vector3(2.05f,.07f,.17f),trim);
            foreach(float x in new[]{-.78f,.13f,.86f}) Cube("Bench",actor.visuals,new Vector3(x,.46f,0),new Vector3(.25f,.12f,1.1f),trim);
            actor.seat=Group("Traveller seat",actor.visuals); actor.seat.localPosition=new Vector3(-.13f,-.16f,0);
            for(int side=-1;side<=1;side+=2)
            {
                var oar=Group(side<0?"Near oar":"Far oar",actor.visuals); oar.localPosition=new Vector3(.38f,.58f,side*.51f);
                Cube("Oar shaft",oar,new Vector3(0,0,side*.67f),new Vector3(.07f,.07f,1.65f),trim);
                Cube("Oar blade",oar,new Vector3(0,0,side*1.4f),new Vector3(.28f,.08f,.50f),trim);
                if(side<0) actor.nearOar=oar; else actor.farOar=oar;
            }
            var collider=root.gameObject.AddComponent<BoxCollider>(); collider.center=new Vector3(0,.35f,0); collider.size=new Vector3(3.1f,.7f,1.5f);
            PrefabUtility.SaveAsPrefabAssetAndConnect(root.gameObject,"Assets/RiverCrossing/Prefabs/Rowboat.prefab",InteractionMode.AutomatedAction);
            return actor;
        }

        private static void ConnectMenu()
        {
            const string path="Assets/Scenes/LandingPage.unity";
            var landingScene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            foreach(var root in landingScene.GetRootGameObjects())
            {
                var landing=root.GetComponent<LandingPage>(); if(landing==null) continue;
                var serialized=new SerializedObject(landing);
                serialized.FindProperty("firstLevelScene").stringValue="Level00_Introduction";
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
            EditorSceneManager.SaveScene(landingScene);
            EditorSceneManager.CloseScene(landingScene,true);
        }
    }
}

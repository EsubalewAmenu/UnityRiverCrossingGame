using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class BridgeSetup
    {
        public const string ScenePath="Assets/Scenes/Level05_BridgeAndTorch.unity";
        [MenuItem("River Crossing/Levels/Create Bridge and Torch")]
        public static void Create()
        {
            if(EditorApplication.isPlaying)return;if(File.Exists(ScenePath)){EditorSceneManager.OpenScene(ScenePath);return;}
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/Level04_FamilyTrip.unity");
            var previous=Object.FindFirstObjectByType<PopulationCrossingController>();var environment=previous.environment;var hud=previous.hud;
            foreach(var person in previous.people)Object.DestroyImmediate(person.gameObject);
            Object.DestroyImmediate(previous.boat.gameObject);Object.DestroyImmediate(previous.gameObject);
            var definition=ScriptableObject.CreateInstance<BridgeDefinition>();definition.levelNumber=5;definition.completionId="Level6";definition.displayTitle="THE BRIDGE AND TORCH";definition.objective="Get all four people across before the 17-minute battery runs out.";
            AssetDatabase.CreateAsset(definition,"Assets/RiverCrossing/Levels/BridgeAndTorch.asset");
            var game=new GameObject("Bridge puzzle",typeof(BridgeController)).GetComponent<BridgeController>();game.definition=definition;game.environment=environment;game.hud=hud;game.people=new FerryPerson[4];
            game.levelCamera=environment.levelCamera;game.river=environment.river;game.music=environment.music;game.ambience=environment.ambience;
            var wood=Material("NightBridgeWood",new Color(.32f,.22f,.14f));var rope=Material("NightBridgeRope",new Color(.42f,.36f,.25f));
            var deck=Group("Rickety bridge");game.bridgeDeck=deck;
            for(int i=0;i<36;i++){float x=-7+i*.4f;var plank=Cube("Weathered plank",deck,new Vector3(x,.70f+Mathf.Sin(i*1.7f)*.018f,0),new Vector3(.36f,.16f,2.35f),wood);plank.transform.localRotation=Quaternion.Euler(0,0,Mathf.Sin(i)*1.5f);}
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<9;i++){float x=-7+i*1.75f;Cube("Bridge post",deck,new Vector3(x,1.32f,side*1.22f),new Vector3(.12f,1.5f,.12f),wood);}
                var line=new GameObject("Rope rail",typeof(LineRenderer)).GetComponent<LineRenderer>();line.transform.SetParent(deck);line.sharedMaterial=rope;line.widthMultiplier=.055f;line.positionCount=65;
                for(int i=0;i<65;i++)line.SetPosition(i,new Vector3(-7+14*i/64f,1.94f-Mathf.Abs(Mathf.Sin(i*Mathf.PI/8))*.16f,side*1.22f));
            }
            string[] prefabs={"Husband","Wife","Husband","Traveller"};var colors=new[]{new Color(.2f,.55f,.65f),new Color(.61f,.34f,.63f),new Color(.62f,.43f,.19f),new Color(.29f,.49f,.29f)};
            var slots=Group("Bridge shore slots");int[] times={1,2,5,8};
            for(int i=0;i<4;i++)
            {
                var root=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/RiverCrossing/Prefabs/"+prefabs[i]+".prefab"));
                var person=root.GetComponent<FerryPerson>();if(person==null)person=root.AddComponent<FerryPerson>();person.id=((char)('A'+i)).ToString();root.name="Person "+person.id;root.transform.localScale=Vector3.one*.76f;
                var cloth=Material("BridgePerson"+i,colors[i]);
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())if(renderer.name=="Green shirt"||renderer.name=="Sleeve"||renderer.name=="Overall bib"||renderer.name=="Skirt"||renderer.name=="Badge backing"){renderer.sharedMaterial=cloth;PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);}
                if(person.badge==null){var badge=new GameObject("Person badge",typeof(TextMesh));badge.transform.SetParent(root.transform,false);badge.transform.localPosition=new Vector3(0,2.8f,0);person.badge=badge.GetComponent<TextMesh>();person.badge.anchor=TextAnchor.MiddleCenter;person.badge.fontSize=64;person.badge.color=Color.white;}
                person.badge.text=person.id+" · "+times[i]+" min";person.badge.characterSize=.06f;
                var backing=person.badge.transform.Find("Badge backing");if(backing!=null){backing.localScale=new Vector3(1.25f,.35f,.02f);PrefabUtility.RecordPrefabInstancePropertyModifications(backing);}
                person.leftSlot=Group(person.id+" left",slots);person.rightSlot=Group(person.id+" right",slots);
                float x=i%2==0?8.1f:10.9f,z=i<2?3.3f:-3.3f;person.leftSlot.position=new Vector3(-x,.65f,z);person.rightSlot.position=new Vector3(x,.65f,z);
                person.Place(RiverBank.Left);person.FaceBadge(environment.levelCamera);game.people[i]=person;
                PrefabUtility.RecordPrefabInstancePropertyModifications(person);PrefabUtility.RecordPrefabInstancePropertyModifications(person.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge);PrefabUtility.RecordPrefabInstancePropertyModifications(person.badge.transform);
            }
            game.torch=Group("The single torch");var metal=Material("TorchCasing",new Color(.12f,.14f,.17f));var glow=Material("TorchLamp",new Color(1,.82f,.36f));glow.EnableKeyword("_EMISSION");glow.SetColor("_EmissionColor",new Color(1,.65f,.17f)*3);EditorUtility.SetDirty(glow);
            Cube("Torch handle",game.torch,new Vector3(0,.12f,0),new Vector3(.12f,.3f,.12f),metal);Cube("Torch lamp",game.torch,new Vector3(0,.32f,0),new Vector3(.22f,.17f,.22f),glow);
            game.torchLight=new GameObject("Torch light",typeof(Light)).GetComponent<Light>();game.torchLight.transform.SetParent(game.torch,false);game.torchLight.transform.localPosition=Vector3.up*.6f;game.torchLight.type=LightType.Point;game.torchLight.color=new Color(1,.76f,.36f);game.torchLight.intensity=4;game.torchLight.range=8;game.torch.position=new Vector3(-6.8f,1.25f,-1.45f);
            environment.night=true; PrefabUtility.RecordPrefabInstancePropertyModifications(environment); Night(environment); environment.ApplyLighting();
            EditorSceneManager.SaveScene(scene,ScenePath);
            var builds=new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);builds.Insert(Mathf.Min(6,builds.Count),new EditorBuildSettingsScene(ScenePath,true));EditorBuildSettings.scenes=builds.ToArray();
            var family=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/FamilyTrip.asset");family.nextLevelScene="Level05_BridgeAndTorch";EditorUtility.SetDirty(family);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");var entries=new List<LevelCatalogEntry>(catalog.levels){new LevelCatalogEntry{number=5,scoreInMinutes=true,title="The Bridge and Torch",sceneName="Level05_BridgeAndTorch"}};catalog.levels=entries.ToArray();EditorUtility.SetDirty(catalog);AssetDatabase.SaveAssets();
        }
        [MenuItem("River Crossing/Levels/Polish Bridge Presentation")]
        public static void Polish()
        {
            if(EditorApplication.isPlaying)return;EditorSceneManager.OpenScene(ScenePath);var game=Object.FindFirstObjectByType<BridgeController>();
            for(int i=0;i<4;i++){float x=i%2==0?7.8f:9.4f,z=i<2?3.2f:-1.6f;game.people[i].leftSlot.position=new Vector3(-x,.65f,z);game.people[i].rightSlot.position=new Vector3(x,.65f,z);game.people[i].Place(RiverBank.Left);PrefabUtility.RecordPrefabInstancePropertyModifications(game.people[i].transform);}
            foreach(var t in game.environment.GetComponentsInChildren<Transform>())if(t.name.StartsWith("Fence")||t.name.StartsWith("Dock")||t.name.ToLowerInvariant().Contains("flag")){t.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(t.gameObject);}
            var water=AssetDatabase.LoadAssetAtPath<Material>("Assets/RiverCrossing/Art/NightRiver.mat");if(water==null){water=new Material(game.environment.river.sharedMaterial);AssetDatabase.CreateAsset(water,"Assets/RiverCrossing/Art/NightRiver.mat");}
            water.SetColor("_BaseColor",new Color(.025f,.17f,.27f));water.SetColor("_LightColor",new Color(.19f,.43f,.51f));EditorUtility.SetDirty(water);game.environment.river.sharedMaterial=water;PrefabUtility.RecordPrefabInstancePropertyModifications(game.environment.river);
            game.environment.ApplyLighting();EditorSceneManager.SaveScene(game.gameObject.scene);AssetDatabase.SaveAssets();
        }
        private static void Night(RiverEnvironment environment)
        {
            foreach(var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))if(light.type==LightType.Directional){light.color=new Color(.45f,.58f,.95f);light.intensity=.48f;PrefabUtility.RecordPrefabInstancePropertyModifications(light);}
            RenderSettings.ambientLight=new Color(.12f,.18f,.31f);RenderSettings.ambientIntensity=.45f;RenderSettings.fog=true;RenderSettings.fogColor=new Color(.035f,.075f,.15f);RenderSettings.fogDensity=.012f;
            environment.levelCamera.clearFlags=CameraClearFlags.SolidColor;environment.levelCamera.backgroundColor=new Color(.025f,.045f,.10f);PrefabUtility.RecordPrefabInstancePropertyModifications(environment.levelCamera);
        }
    }
}


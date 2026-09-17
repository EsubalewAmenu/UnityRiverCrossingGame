using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class ProgressionPolishSetup
    {
        [MenuItem("River Crossing/Polish/Apply Progression and Character Polish")]
        public static void Apply()
        {
            if(EditorApplication.isPlaying)return;
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            foreach(string guid in AssetDatabase.FindAssets("t:CrossingLevelDefinition",new[]{"Assets/RiverCrossing/Levels"}))
            {
                var definition=AssetDatabase.LoadAssetAtPath<CrossingLevelDefinition>(AssetDatabase.GUIDToAssetPath(guid));
                var entry=catalog.Find(definition.levelNumber);if(entry!=null)entry.minimumScore=CrossingHints.Minimum(definition);
            }
            EditorUtility.SetDirty(catalog);PolishPerson(true);PolishPerson(false);AssetDatabase.SaveAssets();
        }
        private static void PolishPerson(bool missionary)
        {
            string path="Assets/RiverCrossing/Prefabs/"+(missionary?"Missionary":"Cannibal")+".prefab";
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var rig=root.GetComponent<CrossingCharacter>();var previous=rig.body.Find("Role silhouette");if(previous!=null)Object.DestroyImmediate(previous.gameObject);
                foreach(var part in root.GetComponentsInChildren<MeshRenderer>(true))if(part.name=="Wide creature mouth"||part.name=="Creature tooth"||part.name=="Small claw")Object.DestroyImmediate(part.gameObject);
                var details=Group("Role silhouette",rig.body);var round=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
                var cream=Material("MissionaryLinen",new Color(.88f,.86f,.70f));var gold=Material("MissionaryPendant",new Color(.90f,.68f,.22f));
                var ink=Material("MissionaryBook",new Color(.15f,.27f,.37f));var purple=Material("FantasyCannibalSkin",new Color(.45f,.25f,.58f));
                var dark=Material("FantasyCannibalCloth",new Color(.20f,.13f,.27f));var ivory=Material("FantasyCannibalTeeth",new Color(.95f,.88f,.62f));
                Transform head=null;
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    string n=renderer.name;
                    if(n=="Overall strap"||n=="Neckerchief"||n=="Scarf knot")renderer.gameObject.SetActive(false);
                    if(n=="Head")head=renderer.transform;
                    if(missionary)
                    {
                        if(n=="Green shirt"||n=="Sleeve"||n=="Overall bib")renderer.sharedMaterial=cream;
                    }
                    else
                    {
                        if(n=="Hat band"||n=="Hair"||n=="Beard"||n=="Friendly smile")renderer.gameObject.SetActive(false);
                        if(n=="Head"||n=="Ear"||n=="Nose"||n=="Hand"||n=="Forearm")renderer.sharedMaterial=purple;
                        if(n=="Green shirt"||n=="Sleeve"||n=="Overall bib"||n=="Trouser leg")renderer.sharedMaterial=dark;
                        if(n=="Bright eye"||n=="Eye")renderer.sharedMaterial=ivory;
                    }
                }
                if(missionary)
                {
                    Shape("Skirt",details,new Vector3(0,.78f,0),new Vector3(.41f,.47f,.29f),round,cream);
                    Cube("Robe sash",details,new Vector3(0,1.02f,.28f),new Vector3(.70f,.08f,.05f),gold);
                    Cube("Travel scripture",details,new Vector3(.29f,1.02f,.32f),new Vector3(.28f,.36f,.09f),ink);
                    Cube("Book pages",details,new Vector3(.29f,1.02f,.375f),new Vector3(.23f,.29f,.025f),cream);
                }
                else
                {
                    var mouth=Shape("Wide creature mouth",details,new Vector3(0,1.76f,.275f),new Vector3(.255f,.14f,.085f),round,dark);mouth.transform.SetParent(head,true);
                    for(int i=-2;i<=2;i++)
                    {
                        var tooth=Shape("Creature tooth",details,new Vector3(i*.085f,1.78f,.35f),new Vector3(.034f,.075f,.035f),round,ivory);tooth.transform.SetParent(head,true);
                    }
                    for(int side=-1;side<=1;side+=2)
                    {
                        var ear=Shape("Pointed ear",details,new Vector3(side*.34f,2.03f,0),new Vector3(.22f,.09f,.07f),round,purple);ear.transform.localRotation=Quaternion.Euler(0,0,side*30);
                        for(int i=0;i<3;i++)Shape("Small claw",side<0?rig.leftArm:rig.rightArm,new Vector3((i-1)*.07f,-.73f,.10f),new Vector3(.025f,.10f,.025f),round,ivory);
                    }
                    for(int i=-1;i<=1;i++){var crest=Shape("Hair crest",details,new Vector3(i*.14f,2.26f,-.03f),new Vector3(.075f,.17f,.13f),round,purple);}
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
    }
}

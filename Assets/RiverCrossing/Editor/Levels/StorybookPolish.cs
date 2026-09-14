using System.Collections.Generic;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    public static class StorybookPolish
    {
        private const string Prefabs="Assets/RiverCrossing/Prefabs/";
        private static Mesh round;
        private static Mesh Round()
        {
            if(round!=null) return round;
            string path="Assets/RiverCrossing/Art/SoftSculpt.asset";
            round=AssetDatabase.LoadAssetAtPath<Mesh>(path); if(round!=null) return round;
            var temporary=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            round=Object.Instantiate(temporary.GetComponent<MeshFilter>().sharedMesh); round.name="Soft sculpt";
            var vertices=round.vertices; for(int i=0;i<vertices.Length;i++) vertices[i]*=2;
            round.vertices=vertices; round.RecalculateBounds(); AssetDatabase.CreateAsset(round,path); Object.DestroyImmediate(temporary); return round;
        }
        private static Material Paint(string name,Color color) => Material("Storybook"+name,color);
        private static void Limb(Transform parent,Vector3 from,Vector3 to,float radius,Material bark)
        {
            var branch=Shape("Growing branch",parent,(from+to)*.5f,new Vector3(radius,Vector3.Distance(from,to)*.56f,radius),Round(),bark).transform;
            branch.rotation=Quaternion.FromToRotation(Vector3.up,(to-from).normalized);
        }
        private static Mesh Leaves(int seed,bool needle)
        {
            var rng=new System.Random(seed); var vertices=new List<Vector3>(); var indices=new List<int>();
            float Rand()=> (float)rng.NextDouble();
            for(int i=0;i<(needle?300:420);i++)
            {
                float y=Rand()*2-1, a=Rand()*Mathf.PI*2, r=Mathf.Pow(Rand(),.333f);
                Vector3 p=new Vector3(Mathf.Cos(a)*Mathf.Sqrt(1-y*y),y,Mathf.Sin(a)*Mathf.Sqrt(1-y*y))*r;
                Quaternion q=Quaternion.Euler(Rand()*140, Rand()*360,Rand()*100);
                float size=needle?.16f:.12f+Rand()*.055f;
                Vector3 tip=q*new Vector3(0,size,0), side=q*new Vector3(size*(needle?.18f:.55f),0,0), ridge=q*new Vector3(0,0,size*.2f);
                Vector3[] points={p-tip,p-side,p+tip,p+side};
                for(int k=0;k<4;k++)
                {
                    Triangle(vertices,indices,p+ridge,points[k],points[(k+1)%4]);
                    Triangle(vertices,indices,p+ridge,points[(k+1)%4],points[k]);
                }
            }
            return SaveMesh("StorybookLeaves"+seed,vertices,indices);
        }
        private static void Tree(string path,bool pine)
        {
            var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                for(int i=root.transform.childCount-1;i>=0;i--) Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
                var bark=Paint("Bark",new Color(.28f,.18f,.105f));
                var greens=new[]{Paint("LeafShade",new Color(.17f,.32f,.105f)),Paint("LeafMid",new Color(.27f,.43f,.13f)),Paint("LeafLight",new Color(.39f,.53f,.19f))};
                Limb(root.transform,Vector3.zero,new Vector3(.12f,2.9f,0),.14f,bark);
                for(int i=0;i<5;i++)
                {
                    float angle=i*2.39996f;
                    Limb(root.transform,new Vector3(Mathf.Cos(angle)*.43f,.015f,Mathf.Sin(angle)*.43f),new Vector3(0,.65f,0),.075f,bark);
                }
                for(int i=0;i<(pine?14:10);i++)
                {
                    float a=i*2.39996f;
                    float height=pine?.9f+i*.19f:1.65f+(i%4)*.37f;
                    float radius=pine?1.2f-i*.068f:(i<7?.90f:.45f);
                    var end=new Vector3(Mathf.Cos(a)*radius,height+.45f,Mathf.Sin(a)*radius);
                    Limb(root.transform,new Vector3(.05f,height-.6f,0),end,.045f,bark);
                    var tuft=Shape("Individual leaves",root.transform,end,new Vector3(pine?.65f:.80f,pine?.32f:.62f,pine?.65f:.80f),Leaves((pine?100:10)+i%4,pine),greens[i%3]).transform;
                    tuft.localRotation=Quaternion.Euler(0,i*37,0);
                    if(!pine) Limb(root.transform,end-Vector3.up*.3f,end+new Vector3(.23f,.2f,.16f),.022f,bark);
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static void Soften(GameObject root)
        {
            foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                if(filter.name=="Selected passenger") continue;
                string mesh=filter.sharedMesh.name;
                if(mesh=="FacetedSphere"||mesh=="Cube")
                {
                    if(mesh=="Cube") filter.transform.localScale*=.58f;
                    filter.sharedMesh=Round();
                }
            }
        }
        private static void Farmer()
        {
            string path=Prefabs+"Traveller.prefab"; var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                Soften(root); var actor=root.GetComponent<CrossingCharacter>();
                var skin=Paint("Skin",new Color(.88f,.64f,.44f)); var shirt=Paint("Linen",new Color(.90f,.75f,.44f));
                var denim=Paint("Overalls",new Color(.13f,.32f,.38f)); var red=Paint("Scarf",new Color(.64f,.22f,.13f));
                var brown=Paint("Hair",new Color(.24f,.12f,.065f)); var white=Paint("EyeWhite",new Color(.98f,.95f,.83f)); var dark=Paint("Pupil",new Color(.055f,.085f,.08f));
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                {
                    if(renderer.name=="Head"||renderer.name=="Nose"||renderer.name=="Forearm"||renderer.name=="Hand") renderer.sharedMaterial=skin;
                    if(renderer.name=="Green shirt"||renderer.name=="Sleeve") renderer.sharedMaterial=shirt;
                    if(renderer.name=="Trouser leg") renderer.sharedMaterial=denim;
                    if(renderer.name=="Hair"||renderer.name=="Beard") renderer.sharedMaterial=brown;
                    if(renderer.name=="Eye") renderer.gameObject.SetActive(false);
                }
                var prior=actor.body.Find("Character details"); if(prior!=null) Object.DestroyImmediate(prior.gameObject);
                var detail=Group("Character details",actor.body);
                Shape("Overall bib",detail,new Vector3(0,1.04f,.21f),new Vector3(.27f,.26f,.045f),Round(),denim);
                Shape("Neckerchief",detail,new Vector3(0,1.57f,.17f),new Vector3(.21f,.065f,.13f),Round(),red);
                Shape("Scarf knot",detail,new Vector3(.06f,1.47f,.24f),new Vector3(.075f,.14f,.045f),Round(),red);
                var straw=Paint("Straw",new Color(.72f,.52f,.26f));
                Shape("Woven hat brim",detail,new Vector3(0,2.21f,0),new Vector3(.48f,.045f,.43f),Round(),straw);
                Shape("Woven hat crown",detail,new Vector3(0,2.31f,-.02f),new Vector3(.30f,.16f,.28f),Round(),straw);
                Shape("Hat band",detail,new Vector3(0,2.25f,0),new Vector3(.31f,.035f,.29f),Round(),brown);
                for(int side=-1;side<=1;side+=2)
                {
                    Shape("Ear",detail,new Vector3(side*.3f,1.94f,0),new Vector3(.075f,.11f,.09f),Round(),skin);
                    Shape("Bright eye",detail,new Vector3(side*.115f,2.015f,.26f),new Vector3(.071f,.088f,.034f),Round(),white);
                    Shape("Warm pupil",detail,new Vector3(side*.112f,2.008f,.292f),new Vector3(.035f,.050f,.018f),Round(),dark);
                    Shape("Eye sparkle",detail,new Vector3(side*.112f-.01f,2.03f,.308f),new Vector3(.013f,.018f,.008f),Round(),white);
                    var brow=Shape("Expressive brow",detail,new Vector3(side*.12f,2.105f,.275f),new Vector3(.078f,.023f,.024f),Round(),brown).transform;
                    brow.localRotation=Quaternion.Euler(0,0,side*-9);
                    Shape("Overall strap",detail,new Vector3(side*.22f,1.30f,.19f),new Vector3(.045f,.24f,.043f),Round(),denim);
                    Shape("Brass button",detail,new Vector3(side*.21f,1.16f,.244f),new Vector3(.025f,.025f,.012f),Round(),straw);
                }
                Shape("Friendly smile",detail,new Vector3(0,1.805f,.293f),new Vector3(.10f,.025f,.015f),Round(),white);
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static void Animal(string name)
        {
            string path=Prefabs+name+".prefab"; var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                Soften(root);
                var prior=root.transform.Find("Character details"); if(prior!=null) Object.DestroyImmediate(prior.gameObject);
                var detail=Group("Character details",root.transform);
                var cream=Paint("Wool",new Color(.96f,.92f,.78f)); var fur=Paint("Wolf",new Color(.31f,.39f,.43f));
                var white=Paint("EyeWhite",new Color(.98f,.95f,.83f)); var pupil=Paint("Pupil",new Color(.055f,.085f,.08f));
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                {
                    if(renderer.name=="Eye") renderer.gameObject.SetActive(false);
                    if(name=="Sheep"&&(renderer.name=="Body"||renderer.name=="Wool curl")) renderer.sharedMaterial=cream;
                    if(name=="Wolf"&&(renderer.name=="Body"||renderer.name=="Head"||renderer.name=="Lower leg")) renderer.sharedMaterial=fur;
                }
                if(name!="Cabbage")
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        Shape("Eye white",detail,new Vector3(.68f,1.07f,side*.232f),new Vector3(.074f,.088f,.039f),Round(),white);
                        Shape("Curious pupil",detail,new Vector3(.705f,1.071f,side*.265f),new Vector3(.032f,.052f,.018f),Round(),pupil);
                        Shape("Eye sparkle",detail,new Vector3(.716f,1.095f,side*.28f),new Vector3(.012f,.017f,.008f),Round(),white);
                        if(name=="Wolf") Shape("Warm ear lining",detail,new Vector3(.50f,1.30f,side*.185f),new Vector3(.067f,.13f,.072f),Round(),Paint("Ear",new Color(.65f,.43f,.38f)));
                    }
                    if(name=="Sheep")
                        for(int i=0;i<5;i++) Shape("Forehead wool",detail,new Vector3(.48f+(i%2)*.12f,1.20f+(i%3)*.02f,(i-2)*.09f),new Vector3(.13f,.12f,.11f),Round(),cream);
                    if(name=="Wolf") Shape("Chest ruff",detail,new Vector3(.38f,.72f,0),new Vector3(.23f,.36f,.31f),Round(),Paint("WolfCream",new Color(.70f,.73f,.67f)));
                }
                else
                {
                    var vein=Paint("LeafVein",new Color(.56f,.70f,.31f));
                    for(int i=0;i<8;i++)
                    {
                        float angle=i*Mathf.PI/4; var from=new Vector3(Mathf.Cos(angle)*.10f,.65f,Mathf.Sin(angle)*.10f);
                        var to=new Vector3(Mathf.Cos(angle)*.40f,.32f,Mathf.Sin(angle)*.40f);
                        Limb(detail,from,to,.013f,vein);
                    }
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        [MenuItem("River Crossing/Polish/Apply Storybook Art")]
        public static void Apply()
        {
            if(EditorApplication.isPlaying) return;
            Tree(Prefabs+"BroadleafTree.prefab",false); Tree(Prefabs+"PineTree.prefab",true);
            Farmer(); Animal("Wolf"); Animal("Sheep"); Animal("Cabbage");
            AssetDatabase.SaveAssets(); Debug.Log("STORYBOOK ART SAVED: shared trees and all characters.");
        }

        [MenuItem("River Crossing/Polish/Finish Shared Forest")]
        public static void FinishForest()
        {
            if(EditorApplication.isPlaying) return;
            foreach(string name in new[]{"BroadleafTree","PineTree"})
            {
                string path=Prefabs+name+".prefab"; var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    var groups=new Dictionary<Material,List<CombineInstance>>();
                    foreach(var filter in root.GetComponentsInChildren<MeshFilter>())
                    {
                        var material=filter.GetComponent<MeshRenderer>().sharedMaterial;
                        if(!groups.ContainsKey(material)) groups.Add(material,new List<CombineInstance>());
                        groups[material].Add(new CombineInstance{mesh=filter.sharedMesh,transform=root.transform.worldToLocalMatrix*filter.transform.localToWorldMatrix});
                    }
                    var results=new Dictionary<Material,Mesh>();
                    foreach(var pair in groups)
                    {
                        var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32,name=name+pair.Key.name};
                        mesh.CombineMeshes(pair.Value.ToArray(),true,true); mesh.RecalculateBounds();
                        string asset="Assets/RiverCrossing/Art/"+mesh.name+".asset"; var old=AssetDatabase.LoadAssetAtPath<Mesh>(asset);
                        if(old!=null) { EditorUtility.CopySerialized(mesh,old); Object.DestroyImmediate(mesh); mesh=old; } else AssetDatabase.CreateAsset(mesh,asset);
                        results.Add(pair.Key,mesh);
                    }
                    for(int i=root.transform.childCount-1;i>=0;i--) Object.DestroyImmediate(root.transform.GetChild(i).gameObject);
                    foreach(var pair in results) Shape(pair.Key.name,root.transform,Vector3.zero,Vector3.one,pair.Value,pair.Key);
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
            var valley=PrefabUtility.LoadPrefabContents(Prefabs+"RiverValley.prefab");
            try
            {
                foreach(var child in valley.GetComponentsInChildren<MeshFilter>())
                {
                    if(child.name!="Distant pine") continue;
                    var tree=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs+"PineTree.prefab"),child.transform.parent);
                    tree.name="Distant evergreen"; tree.transform.localPosition=child.transform.localPosition;
                    tree.transform.localScale=new Vector3(.58f,.9f,.58f); tree.transform.localRotation=child.transform.localRotation;
                    Object.DestroyImmediate(child.gameObject);
                }
                PrefabUtility.SaveAsPrefabAsset(valley,Prefabs+"RiverValley.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(valley); }
            AssetDatabase.SaveAssets(); Debug.Log("FOREST FINISHED: four material batches per tree, shared distant evergreens.");
        }
    }
}

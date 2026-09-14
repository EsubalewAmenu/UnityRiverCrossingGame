using System.Collections.Generic;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;
namespace RiverCrossing.Editor.Levels
{
    public static class CharacterRefinement
    {
        private const string Folder="Assets/RiverCrossing/Prefabs/";
        private static Mesh Round=>AssetDatabase.LoadAssetAtPath<Mesh>("Assets/RiverCrossing/Art/SoftSculpt.asset");
        private static Mesh Garment(string name,float[] height,float[] width,float[] depth,bool pleats)
        {
            var vertices=new List<Vector3>(); var triangles=new List<int>(); const int sides=48;
            for(int r=0;r<height.Length;r++) for(int i=0;i<=sides;i++)
            {
                float a=2*Mathf.PI*i/sides,fold=pleats?1+.025f*Mathf.Cos(a*12):1;
                vertices.Add(new Vector3(Mathf.Cos(a)*width[r]*fold,height[r],Mathf.Sin(a)*depth[r]*fold));
            }
            for(int r=0;r<height.Length-1;r++) for(int i=0;i<sides;i++)
            {
                int a=r*(sides+1)+i,b=a+sides+1;
                triangles.Add(a);triangles.Add(b);triangles.Add(a+1); triangles.Add(a+1);triangles.Add(b);triangles.Add(b+1);
            }
            return SaveMesh(name,vertices,triangles);
        }
        [MenuItem("River Crossing/Polish/Refine All Character Models")]
        public static void Run()
        {
            if(EditorApplication.isPlaying) return;
            foreach(string name in new[]{"Traveller","Missionary","Cannibal","Husband","Wife"}) Human(name);
            foreach(string name in new[]{"Wolf","Sheep","Cabbage"}) Animal(name);
            AssetDatabase.SaveAssets();
        }
        private static void Human(string name)
        {
            string path=Folder+name+".prefab"; var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                if(root.transform.Find("Refined model")!=null) return;
                Group("Refined model",root.transform);
                bool wife=name=="Wife"; var actor=root.GetComponent<CrossingCharacter>(); Material skin=null,cloth=null;
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                {
                    var t=renderer.transform; string n=t.name;
                    if(n=="Head") skin=renderer.sharedMaterial;
                    if(n=="Bright eye"||n=="Warm pupil"||n=="Eye sparkle") t.localScale*=.83f;
                    if(n=="Nose") t.localScale=Vector3.Scale(t.localScale,new Vector3(.8f,.9f,.75f));
                    if(n=="Ear") t.localScale*=.86f;
                    if(n=="Beard") t.localScale=Vector3.Scale(t.localScale,new Vector3(.94f,.76f,.70f));
                    if(n=="Boot") t.localScale=Vector3.Scale(t.localScale,new Vector3(.9f,.84f,.91f));
                    if(n=="Green shirt") cloth=renderer.sharedMaterial;
                }
                if(wife)
                {
                    var blouse=Garment("TailoredBlouse",new[]{.86f,1.02f,1.26f,1.40f,1.56f},new[]{.27f,.23f,.31f,.29f,.22f},new[]{.20f,.18f,.27f,.235f,.16f},false);
                    foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                    {
                        string n=renderer.name;
                        if(n=="Overall bib"||n=="Overall strap"||n=="Brass button"||n=="Belt"||n=="Neckerchief"||n=="Scarf knot"||n=="Hair bun"||n=="Hair back") { renderer.gameObject.SetActive(false); continue; }
                        if(n=="Green shirt") { renderer.GetComponent<MeshFilter>().sharedMesh=blouse; renderer.transform.localPosition=Vector3.zero; renderer.transform.localScale=Vector3.one; }
                        if(n=="Trouser leg") { renderer.sharedMaterial=skin; renderer.transform.localScale=new Vector3(.16f,.60f,.18f); }
                    }
                    var skirt=Garment("PleatedSkirt",new[]{-.53f,-.48f,-.18f,0},new[]{.43f,.425f,.32f,.255f},new[]{.32f,.315f,.24f,.19f},true);
                    Shape("Skirt",actor.body,new Vector3(0,.96f,0),Vector3.one,skirt,cloth);
                    var hair=Material("NaturalChestnut",new Color(.17f,.075f,.035f));
                    Shape("Long hair back",actor.body,new Vector3(0,1.76f,-.20f),new Vector3(.30f,.48f,.15f),Round,hair);
                    for(int side=-1;side<=1;side+=2)
                        Shape("Long hair lock",actor.body,new Vector3(side*.265f,1.75f,-.045f),new Vector3(.085f,.38f,.12f),Round,hair);
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
        private static void Animal(string name)
        {
            string path=Folder+name+".prefab"; var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                if(root.transform.Find("Refined model")!=null) return;
                Group("Refined model",root.transform);
                foreach(var renderer in root.GetComponentsInChildren<MeshRenderer>())
                {
                    var t=renderer.transform; string n=t.name;
                    if(n=="Eye white"||n=="Curious pupil"||n=="Eye sparkle") t.localScale*=.76f;
                    if(name=="Wolf"&&n=="Muzzle") t.localScale=Vector3.Scale(t.localScale,new Vector3(1.18f,.87f,.88f));
                    if(name=="Wolf"&&n=="Pointed ear") t.localScale=Vector3.Scale(t.localScale,new Vector3(.85f,1.12f,.9f));
                    if(name=="Sheep"&&n=="Wool curl") t.localScale*=1.06f;
                    if(name=="Sheep"&&n=="Muzzle") t.localScale=Vector3.Scale(t.localScale,new Vector3(1.08f,.9f,.9f));
                    if(name=="Cabbage"&&n.ToLowerInvariant().Contains("leaf"))
                    {
                        t.localScale=Vector3.Scale(t.localScale,new Vector3(1.07f,.82f,1.04f));
                        var vein=Shape("Leaf midrib",t,new Vector3(0,.83f,0),new Vector3(.035f,.03f,.62f),Round,Material("CabbageVein",new Color(.58f,.72f,.29f)));
                    }
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }
}

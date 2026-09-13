using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace RiverCrossing.Editor.Levels
{
    /// <summary>Editor-only mesh authoring. Saved meshes, materials and prefabs have no runtime generation cost.</summary>
    internal static class LowPolyArt
    {
        private const string Folder = "Assets/RiverCrossing/Art/";
        public static Material Material(string name, Color color)
        {
            string path = Folder + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null) return existing;
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = name, color = color };
            material.SetFloat("_Smoothness", .05f);
            AssetDatabase.CreateAsset(material, path); return material;
        }
        public static Transform Group(string name, Transform parent = null)
        {
            var transform = new GameObject(name).transform;
            transform.SetParent(parent, false); return transform;
        }
        public static GameObject Cube(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name; obj.transform.SetParent(parent, false);
            obj.transform.localPosition = position; obj.transform.localScale = scale;
            Object.DestroyImmediate(obj.GetComponent<Collider>());
            obj.GetComponent<Renderer>().sharedMaterial = material; return obj;
        }
        public static GameObject Shape(string name, Transform parent, Vector3 position, Vector3 scale, Mesh mesh, params Material[] materials)
        {
            var obj = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            obj.transform.SetParent(parent, false); obj.transform.localPosition = position; obj.transform.localScale = scale;
            obj.GetComponent<MeshFilter>().sharedMesh = mesh; obj.GetComponent<MeshRenderer>().sharedMaterials = materials; return obj;
        }
        public static Mesh SaveMesh(string name, List<Vector3> vertices, List<int> triangles)
        {
            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            string path = Folder + name + ".asset";
            var prior = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (prior != null) { EditorUtility.CopySerialized(mesh, prior); Object.DestroyImmediate(mesh); return prior; }
            AssetDatabase.CreateAsset(mesh, path); return mesh;
        }
        public static void Triangle(List<Vector3> vertices, List<int> triangles, Vector3 a, Vector3 b, Vector3 c)
        {
            int index = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(c);
            triangles.Add(index); triangles.Add(index + 1); triangles.Add(index + 2);
        }
        public static Mesh FacetedSphere()
        {
            var v = new List<Vector3>(); var t = new List<int>();
            const int rings = 4, sides = 8;
            Vector3 Point(int ring, int side)
            {
                float latitude = Mathf.PI * ring / rings, angle = Mathf.PI * 2 * side / sides + (ring % 2) * .14f;
                return new Vector3(Mathf.Sin(latitude) * Mathf.Cos(angle), Mathf.Cos(latitude), Mathf.Sin(latitude) * Mathf.Sin(angle));
            }
            for (int r = 0; r < rings; r++) for (int s = 0; s < sides; s++)
            {
                Triangle(v,t,Point(r,s),Point(r,s+1),Point(r+1,s));
                Triangle(v,t,Point(r,s+1),Point(r+1,s+1),Point(r+1,s));
            }
            return SaveMesh("FacetedSphere",v,t);
        }
        public static Mesh Cone()
        {
            var v = new List<Vector3>(); var t = new List<int>();
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4, b = (i + 1) * Mathf.PI / 4;
                Vector3 p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), q = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b));
                Triangle(v,t,q,p,Vector3.up); Triangle(v,t,p,q,Vector3.zero);
            }
            return SaveMesh("LowPolyCone",v,t);
        }
        public static Mesh Hull()
        {
            var v = new List<Vector3>(); var t = new List<int>();
            Vector2[] ring = { new Vector2(-1.5f,-.38f), new Vector2(-.95f,-.72f), new Vector2(.9f,-.72f), new Vector2(1.55f,-.25f), new Vector2(1.55f,.25f), new Vector2(.9f,.72f), new Vector2(-.95f,.72f), new Vector2(-1.5f,.38f) };
            for (int i = 0; i < ring.Length; i++)
            {
                var a=ring[i]; var b=ring[(i+1)%ring.Length];
                Vector3 al=new Vector3(a.x*.72f,.02f,a.y*.65f), bl=new Vector3(b.x*.72f,.02f,b.y*.65f);
                Vector3 ah=new Vector3(a.x,.55f,a.y), bh=new Vector3(b.x,.55f,b.y);
                Triangle(v,t,al,ah,bh); Triangle(v,t,al,bh,bl);
                // Interior sides, visible looking into the open boat.
                Vector3 ai=new Vector3(a.x*.89f,.51f,a.y*.82f), bi=new Vector3(b.x*.89f,.51f,b.y*.82f);
                Triangle(v,t,al,bl,bi); Triangle(v,t,al,bi,ai);
                Triangle(v,t,ah,ai,bi); Triangle(v,t,ah,bi,bh);
                Triangle(v,t,Vector3.zero,bl,al);
            }
            return SaveMesh("RowboatHull",v,t);
        }
        public static float Edge(float z) => 5.9f + Mathf.Sin(z * .22f) * .48f;
        public static Mesh Bank(int side)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            float[] spread = { 0, .12f, .4f, 1 };
            Vector3 Point(float z,float u) => new Vector3(side * Mathf.Lerp(Edge(z),26,u), .30f + u * .8f + Mathf.Sin(z*.5f)*u*.2f, z);
            for(int z=-28;z<118;z+=2) for(int j=0;j<3;j++)
            {
                Vector3 a=Point(z,spread[j]),b=Point(z+2,spread[j]),c=Point(z,spread[j+1]),d=Point(z+2,spread[j+1]);
                if (side>0) { Triangle(v,t,a,b,c); Triangle(v,t,c,b,d); }
                else { Triangle(v,t,a,c,b); Triangle(v,t,c,d,b); }
            }
            return SaveMesh(side < 0 ? "LeftRiverbank" : "RightRiverbank",v,t);
        }
        public static Mesh Shore(int side)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            for(int z=-28;z<118;z++)
            {
                Vector3 a=new Vector3(side*Edge(z),.28f,z),b=new Vector3(side*Edge(z+1),.28f,z+1);
                Vector3 c=new Vector3(side*(Edge(z)-.32f),.02f,z),d=new Vector3(side*(Edge(z+1)-.32f),.02f,z+1);
                if(side<0) { Triangle(v,t,a,b,c); Triangle(v,t,b,d,c); }
                else { Triangle(v,t,a,c,b); Triangle(v,t,b,c,d); }
            }
            return SaveMesh(side<0?"LeftSandyShore":"RightSandyShore",v,t);
        }
    }
}

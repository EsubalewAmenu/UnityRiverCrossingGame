using System.Collections.Generic;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using static RiverCrossing.Editor.Levels.LowPolyArt;

namespace RiverCrossing.Editor.Levels
{
    internal static class ReusableValleyArt
    {
        public const string BroadleafPath="Assets/RiverCrossing/Prefabs/BroadleafTree.prefab";
        public const string PinePath="Assets/RiverCrossing/Prefabs/PineTree.prefab";
        public static void CreateTrees()
        {
            var sphere=FacetedSphere(); var cone=Cone();
            var bark=Material("WarmTreeBark",new Color(.34f,.22f,.12f));
            var lower=Material("CanopyShade",new Color(.28f,.46f,.13f));
            var middle=Material("CanopyGreen",new Color(.40f,.59f,.19f));
            var upper=Material("CanopySunlight",new Color(.52f,.69f,.25f));
            var pineShade=Material("PineShade",new Color(.17f,.35f,.20f));
            var pineLight=Material("PineSunlight",new Color(.28f,.48f,.24f));
            var oak=Group("Broadleaf tree");
            Shape("Tapered trunk",oak,new Vector3(0,0,0),new Vector3(.24f,2.1f,.24f),TrunkMesh(),bark);
            for(int i=0;i<3;i++)
            {
                var branch=Shape("Branch",oak,new Vector3(0,1.25f,0),new Vector3(.095f,1.2f,.095f),TrunkMesh(),bark);
                branch.transform.localRotation=Quaternion.Euler(0,i*120,38);
            }
            Shape("Lower crown",oak,new Vector3(0,2.15f,0),new Vector3(1.22f,.92f,1.03f),sphere,lower);
            Shape("Left foliage",oak,new Vector3(-.70f,2.55f,.12f),new Vector3(.86f,.96f,.86f),sphere,middle);
            Shape("Right foliage",oak,new Vector3(.68f,2.68f,-.12f),new Vector3(.86f,1.02f,.83f),sphere,middle);
            Shape("Sunlit crown",oak,new Vector3(.06f,3.1f,0),new Vector3(.98f,.90f,.91f),sphere,upper);
            SavePrefab(oak.gameObject,BroadleafPath);
            var pine=Group("Layered pine");
            Shape("Tapered trunk",pine,Vector3.zero,new Vector3(.18f,2.3f,.18f),TrunkMesh(),bark);
            for(int i=0;i<4;i++)
            {
                float radius=1.15f-i*.23f;
                var tier=Shape("Branch tier "+i,pine,new Vector3(0,.65f+i*.65f,0),new Vector3(radius,1.65f-i*.12f,radius),cone,i%2==0?pineShade:pineLight);
                tier.transform.localRotation=Quaternion.Euler(0,i*19,0);
            }
            SavePrefab(pine.gameObject,PinePath);
        }
        private static Mesh TrunkMesh()
        {
            var v=new List<Vector3>(); var t=new List<int>();
            for(int i=0;i<7;i++)
            {
                float a=i*Mathf.PI*2/7,b=(i+1)*Mathf.PI*2/7;
                Vector3 al=new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)),bl=new Vector3(Mathf.Cos(b),0,Mathf.Sin(b));
                Vector3 ah=new Vector3(Mathf.Cos(a)*.5f,1,Mathf.Sin(a)*.5f),bh=new Vector3(Mathf.Cos(b)*.5f,1,Mathf.Sin(b)*.5f);
                Triangle(v,t,al,ah,bh); Triangle(v,t,al,bh,bl);
            }
            return SaveMesh("TaperedTreeTrunk",v,t);
        }
        public static GameObject CreatePassenger(string id)
        {
            string path="Assets/RiverCrossing/Prefabs/"+char.ToUpperInvariant(id[0])+id.Substring(1)+".prefab";
            var root=Group(char.ToUpperInvariant(id[0])+id.Substring(1));
            var passenger=root.gameObject.AddComponent<CrossingPassenger>(); passenger.id=id;
            var sphere=FacetedSphere(); var cone=Cone();
            var dark=Material("AnimalNose",new Color(.11f,.14f,.13f));
            var cream=Material("SheepWool",new Color(.91f,.90f,.73f));
            var face=Material("SheepFace",new Color(.37f,.32f,.23f));
            var fur=Material("WolfFur",new Color(.35f,.39f,.38f));
            var muzzle=Material("WolfMuzzle",new Color(.58f,.60f,.51f));
            var leaf=Material("CabbageLeaf",new Color(.24f,.48f,.13f));
            var heart=Material("CabbageHeart",new Color(.62f,.77f,.29f));
            var legs=new List<Transform>();
            if(id=="cabbage")
            {
                Shape("Cabbage heart",root,new Vector3(0,.40f,0),new Vector3(.43f,.43f,.43f),sphere,heart);
                for(int i=0;i<6;i++)
                {
                    float angle=i*Mathf.PI/3;
                    var l=Shape("Curled outer leaf",root,new Vector3(Mathf.Cos(angle)*.26f,.30f,Mathf.Sin(angle)*.26f),new Vector3(.27f,.38f,.31f),sphere,leaf);
                    l.transform.localRotation=Quaternion.Euler(15,i*60,25);
                }
            }
            else
            {
                bool wolf=id=="wolf";
                Shape("Body",root,new Vector3(0,.71f,0),new Vector3(.62f,.36f,.30f),sphere,wolf?fur:cream);
                for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
                {
                    var leg=Group("Leg",root); leg.localPosition=new Vector3(x*.40f,.58f,z*.22f);
                    Cube("Lower leg",leg,new Vector3(0,-.23f,0),new Vector3(.13f,.46f,.13f),wolf?fur:face);
                    Cube("Paw",leg,new Vector3(.02f,-.49f,0),new Vector3(.21f,.10f,.17f),dark); legs.Add(leg);
                }
                if(!wolf)
                    for(int i=0;i<8;i++) Shape("Wool curl",root,new Vector3((i%4-1.5f)*.25f,.85f,(i/4-.5f)*.4f),new Vector3(.28f,.29f,.26f),sphere,cream);
                Shape("Head",root,new Vector3(.53f,.98f,0),new Vector3(.28f,.29f,.26f),sphere,wolf?fur:face);
                Shape("Muzzle",root,new Vector3(.79f,.87f,0),new Vector3(.24f,.13f,.18f),sphere,wolf?muzzle:face);
                Shape("Nose",root,new Vector3(.97f,.91f,0),new Vector3(.075f,.075f,.11f),sphere,dark);
                for(int side=-1;side<=1;side+=2)
                {
                    Shape("Eye",root,new Vector3(.70f,1.04f,side*.20f),new Vector3(.04f,.043f,.032f),sphere,dark);
                    if(wolf) Shape("Pointed ear",root,new Vector3(.48f,1.15f,side*.18f),new Vector3(.13f,.33f,.13f),cone,fur);
                    else Shape("Soft ear",root,new Vector3(.50f,1.07f,side*.32f),new Vector3(.17f,.08f,.18f),sphere,face);
                }
                var tail=Shape("Tail",root,new Vector3(-.71f,.77f,0),new Vector3(wolf?.42f:.19f,.12f,.14f),sphere,wolf?fur:cream);
                tail.transform.localRotation=Quaternion.Euler(0,0,wolf?25:0);
            }
            passenger.legs=legs.ToArray();
            var collider=root.gameObject.AddComponent<BoxCollider>(); collider.center=new Vector3(.1f,.65f,0); collider.size=new Vector3(1.75f,1.4f,.9f);
            var ringMaterial=Material("SelectionGold",new Color(1,.83f,.30f));
            passenger.selectionRing=Shape("Selected passenger",root,new Vector3(0,.035f,0),Vector3.one,SelectionRing(),ringMaterial);
            passenger.selectionRing.SetActive(false);
            SavePrefab(root.gameObject,path); return AssetDatabase.LoadAssetAtPath<GameObject>(path);
        }
        private static Mesh SelectionRing()
        {
            var v=new List<Vector3>(); var t=new List<int>();
            for(int i=0;i<32;i++)
            {
                float a=i*Mathf.PI/16,b=(i+1)*Mathf.PI/16;
                Vector3 p=new Vector3(Mathf.Cos(a)*.95f,0,Mathf.Sin(a)*.62f),q=new Vector3(Mathf.Cos(b)*.95f,0,Mathf.Sin(b)*.62f);
                Triangle(v,t,p,p*.9f,q); Triangle(v,t,p*.9f,q*.9f,q);
            }
            return SaveMesh("PassengerSelectionRing",v,t);
        }
        private static void SavePrefab(GameObject root,string path)
        {
            PrefabUtility.SaveAsPrefabAsset(root,path); Object.DestroyImmediate(root);
        }
    }
}

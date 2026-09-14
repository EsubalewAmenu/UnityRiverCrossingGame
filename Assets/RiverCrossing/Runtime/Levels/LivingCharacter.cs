using System.Collections.Generic;
using UnityEngine;

namespace RiverCrossing.Levels
{
    /// <summary>Visual-only idle motion driven by the level clock, so pause and reduced motion stay consistent.</summary>
    public sealed class LivingCharacter
    {
        private readonly Transform head;
        private readonly List<Part> eyes=new List<Part>(),ears=new List<Part>(),breathing=new List<Part>();
        private readonly Part tail;
        private readonly float offset;
        private sealed class Part
        {
            public Transform transform;
            public Vector3 scale;
            public Quaternion rotation;
            public Part(Transform t) { transform=t; scale=t.localScale; rotation=t.localRotation; }
        }
        public LivingCharacter(Transform model,string kind)
        {
            bool farmer=kind=="farmer";
            offset=farmer?0:kind=="wolf"?1.4f:2.8f;
            head=new GameObject("Animated head").transform; head.SetParent(model,false);
            head.localPosition=farmer?new Vector3(0,1.90f,0):new Vector3(.53f,.98f,0);
            var candidates=model.GetComponentsInChildren<MeshRenderer>(true);
            foreach(var renderer in candidates)
            {
                var t=renderer.transform; string n=t.name.ToLowerInvariant();
                bool eye=n.Contains("eye")||n.Contains("pupil");
                bool ear=n=="ear"||n=="soft ear"||n=="pointed ear"||n=="warm ear lining";
                bool face=eye||n.Contains("brow")||ear||n=="head"||n=="nose"||n=="muzzle"||n.Contains("hair")||n=="beard"||n.Contains("hat")||n=="friendly smile"||n=="forehead wool";
                if(face) t.SetParent(head,true);
                if(eye&&t.gameObject.activeSelf) eyes.Add(new Part(t));
                if(ear) ears.Add(new Part(t));
                if(n=="tail") tail=new Part(t);
                if(n=="body"||n=="wool curl"||n=="chest ruff"||n=="green shirt"||n=="overall bib") breathing.Add(new Part(t));
            }
        }
        public void Animate(float clock,bool moving,bool reducedMotion)
        {
            float t=clock+offset, amount=reducedMotion?0:moving?.25f:1;
            head.localRotation=Quaternion.Euler(Mathf.Sin(t*1.05f)*3*amount,Mathf.Sin(t*.66f)*7*amount,Mathf.Sin(t*.83f)*2*amount);
            float blinkPhase=Mathf.Repeat(t,4.7f);
            float blink=reducedMotion?1:1-.92f*Mathf.Max(0,1-Mathf.Abs(blinkPhase-4.25f)/.13f);
            foreach(var eye in eyes) eye.transform.localScale=Vector3.Scale(eye.scale,new Vector3(1,blink,1));
            foreach(var part in breathing) part.transform.localScale=Vector3.Scale(part.scale,new Vector3(1,1+Mathf.Sin(t*2.1f)*.025f*amount,1));
            for(int i=0;i<ears.Count;i++)
            {
                float twitch=Mathf.Pow(Mathf.Max(0,Mathf.Sin(t*1.3f+i)),12)*9*amount;
                ears[i].transform.localRotation=ears[i].rotation*Quaternion.Euler(twitch,0,(i%2==0?1:-1)*twitch);
            }
            if(tail!=null) tail.transform.localRotation=tail.rotation*Quaternion.Euler(0,Mathf.Sin(t*3.2f)*18*amount,Mathf.Sin(t*1.7f)*5*amount);
        }
    }
}

using UnityEngine;

namespace RiverCrossing.Levels
{
    /// <summary>Soft-body poses use the shared level clock, including pause and reduced motion.</summary>
    public sealed class FerrySlime : MonoBehaviour
    {
        public Transform body;
        public Transform[] eyes;
        public float offset;
        public void Pose(bool seated, bool moving, bool celebrate, float clock, bool reduced)
        {
            float t=clock+offset;
            float wave=reduced?0:Mathf.Sin(t*(moving?9:celebrate?6:2.4f))*(moving?.10f:celebrate?.12f:.035f);
            body.localScale=new Vector3(1-wave*.5f,1+wave,1-wave*.5f);
            body.localPosition=Vector3.up*(moving&&!seated&&!reduced?Mathf.Abs(Mathf.Sin(t*9))*.09f:0);
            float blink=reduced?1:1-.9f*Mathf.Max(0,1-Mathf.Abs(Mathf.Repeat(t,4.8f)-4.4f)/.12f);
            foreach(var eye in eyes)eye.localScale=new Vector3(1,blink,1);
        }
    }
}

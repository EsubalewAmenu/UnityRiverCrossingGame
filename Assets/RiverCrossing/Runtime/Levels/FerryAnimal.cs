using UnityEngine;
namespace RiverCrossing.Levels
{
    public sealed class FerryAnimal : MonoBehaviour
    {
        public Transform[] legs;
        public Transform head, tail;
        public float offset;
        public void Pose(bool walking,float clock,bool reduced)
        {
            float t=clock+offset;
            for(int i=0;i<legs.Length;i++)legs[i].localRotation=Quaternion.Euler(0,0,walking&&!reduced?Mathf.Sin(t*10+(i%2)*Mathf.PI)*20:0);
            if(head!=null)head.localRotation=Quaternion.Euler(0,reduced?0:Mathf.Sin(t*1.1f)*3,0);
            if(tail!=null)tail.localRotation=Quaternion.Euler(reduced?0:Mathf.Sin(t*2)*8,0,0);
        }
    }
}

using UnityEngine;

namespace RiverCrossing.Levels
{
    public sealed class CrossingPassenger : MonoBehaviour
    {
        public string id;
        public Transform leftSlot, rightSlot;
        public Transform[] legs;
        public GameObject selectionRing;
        private Vector3 restScale;
        private bool initialized;
        private LivingCharacter life;
        private void Awake() { if(id=="wolf"||id=="sheep") life=new LivingCharacter(transform,id); }
        private void EnsureScale() { if(!initialized) { restScale=transform.localScale; initialized=true; } }
        public Transform Slot(RiverBank bank) => bank==RiverBank.Left?leftSlot:rightSlot;
        public void SetSelected(bool selected) { if(selectionRing!=null) selectionRing.SetActive(selected); }
        public void AttachTo(Transform seat)
        {
            EnsureScale(); transform.SetParent(seat,false); transform.localPosition=Vector3.zero;
            transform.localRotation=Quaternion.identity; transform.localScale=restScale*.65f; SetSelected(false);
        }
        public void RestoreScale() { EnsureScale(); transform.localScale=restScale; }
        public void PlaceOn(RiverBank bank)
        {
            EnsureScale(); transform.SetParent(null,true); transform.localScale=restScale;
            transform.position=Slot(bank).position; transform.rotation=Quaternion.Euler(0,bank==RiverBank.Left?0:180,0);
            SetSelected(false); Animate(false,0,true);
        }
        public void Animate(bool walking,float clock,bool reducedMotion)
        {
            life?.Animate(clock,walking,reducedMotion);
            if(legs==null) return;
            for(int i=0;i<legs.Length;i++)
                legs[i].localRotation=Quaternion.Euler(0,0,walking&&!reducedMotion?Mathf.Sin(clock*12+i%2*Mathf.PI)*18:0);
        }
    }
}

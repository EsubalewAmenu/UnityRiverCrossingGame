using UnityEngine;
namespace RiverCrossing.Levels
{
    [RequireComponent(typeof(CrossingCharacter))]
    public sealed class FerryPerson : MonoBehaviour
    {
        public string id;
        public FerryRole role;
        public Transform leftSlot,rightSlot;
        public TextMesh badge;
        private CrossingCharacter character;
        public CrossingCharacter Character => character!=null?character:(character=GetComponent<CrossingCharacter>());
        public Vector3 Slot(RiverBank bank)=>(bank==RiverBank.Left?leftSlot:rightSlot).position;
        public void Place(RiverBank bank)
        {
            transform.SetParent(null,true); transform.position=Slot(bank); transform.rotation=Quaternion.Euler(0,bank==RiverBank.Left?100: -100,0);
        }
        public void Sit(Transform seat)
        {
            transform.SetParent(seat,true); transform.localPosition=Vector3.zero; transform.localRotation=Quaternion.Euler(0,90,0);
        }
        public void FaceBadge(Camera camera)
        { if(badge!=null) badge.transform.rotation=camera.transform.rotation; }
    }
}

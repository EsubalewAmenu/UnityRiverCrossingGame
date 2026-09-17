using UnityEngine;
namespace RiverCrossing.Levels
{
    public sealed class FerryPerson : MonoBehaviour
    {
        public string id;
        public bool isCargo;
        public FerryAnimal animalRig;
        public FerrySlime slimeRig;
        public Vector3 seatOffset;
        public Vector3 SeatPosition(Transform seat)=>seat.TransformPoint(seatOffset);
        public void Pose(bool seated,bool moving,bool celebrate,float clock,bool reduced){if(slimeRig!=null)slimeRig.Pose(seated,moving,celebrate,clock,reduced);else if(animalRig!=null)animalRig.Pose(moving&&!seated,clock,reduced);else if(!isCargo)Character.Pose(seated,moving,celebrate,clock,reduced); }
        public FerryRole role;
        public Transform leftSlot,rightSlot;
        public TextMesh badge;
        private CrossingCharacter character;
        public CrossingCharacter Character => character!=null?character:(character=GetComponent<CrossingCharacter>());
        public Vector3 Slot(RiverBank bank)=>(bank==RiverBank.Left?leftSlot:rightSlot).position;
        public void Place(RiverBank bank)
        {
            transform.SetParent(null,true); transform.position=Slot(bank); transform.rotation=Quaternion.Euler(0,animalRig!=null?(bank==RiverBank.Left?0:180):(bank==RiverBank.Left?100:-100),0);
        }
        public void Sit(Transform seat)
        {
            transform.SetParent(seat,true); transform.localPosition=seatOffset; transform.localRotation=Quaternion.Euler(0,animalRig!=null?0:90,0);
        }
        public void FaceBadge(Camera camera)
        { if(badge!=null) badge.transform.rotation=camera.transform.rotation; }
    }
}

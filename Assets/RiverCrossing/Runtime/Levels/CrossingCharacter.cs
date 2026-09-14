using UnityEngine;

namespace RiverCrossing.Levels
{
    /// <summary>Simple reusable procedural poses. Replace the model with an Animator later without changing the session.</summary>
    public sealed class CrossingCharacter : MonoBehaviour
    {
        public Transform leftArm, rightArm, leftLeg, rightLeg, body;
        public float idleOffset;
        private Vector3 bodyRest;
        private LivingCharacter life;
        private Transform skirt;
        private void Awake() { bodyRest = body.localPosition; life=new LivingCharacter(body,"farmer");
            Renderer shirt=null, skirtRenderer=null;
            foreach(var renderer in body.GetComponentsInChildren<Renderer>()) { if(renderer.name=="Green shirt") shirt=renderer; if(renderer.name=="Skirt") skirtRenderer=renderer; }
            if(skirtRenderer!=null) { skirt=skirtRenderer.transform; if(shirt!=null) skirtRenderer.sharedMaterial=shirt.sharedMaterial; } }

        public void Pose(bool seated, bool moving, bool celebrate, float clock, bool reducedMotion)
        {
            leftArm.localScale=rightArm.localScale=Vector3.one;
            float swing = moving && !reducedMotion ? Mathf.Sin(clock * 10) * 28 : 0;
            body.localPosition = bodyRest + Vector3.up * (moving && !reducedMotion ? Mathf.Abs(Mathf.Sin(clock * 10)) * .035f : 0);
            leftLeg.localRotation = Quaternion.Euler(seated ? -78 : swing, 0, 0);
            rightLeg.localRotation = Quaternion.Euler(seated ? -78 : -swing, 0, 0);
            float row = seated && moving && !reducedMotion ? Mathf.Sin(clock * 4) * 18 : 0;
            leftArm.localRotation = Quaternion.Euler(seated ? -58 + row : -swing, 0, celebrate ? -145 : -7);
            rightArm.localRotation = Quaternion.Euler(seated ? -58 + row : swing, 0, celebrate ? 145 : 7);
            if(skirt!=null) skirt.localRotation=Quaternion.Euler(seated?-70:0,0,0);
            life?.Animate(clock+idleOffset,moving||celebrate,reducedMotion);
        }

        public void HoldOars(CrossingBoat boat)
        {
            Reach(leftArm,boat.farOar.TransformPoint(0,0,-.15f));
            Reach(rightArm,boat.nearOar.TransformPoint(0,0,.15f));
        }
        private static void Reach(Transform arm,Vector3 target)
        {
            var hand=arm.Find("Hand"); if(hand==null) return;
            Vector3 rest=hand.localPosition, delta=target-arm.position;
            float worldScale=Mathf.Max(.01f,arm.parent.lossyScale.x);
            float length=Mathf.Sqrt(Mathf.Max(.01f,delta.sqrMagnitude/(worldScale*worldScale)-rest.x*rest.x-rest.z*rest.z));
            arm.localScale=new Vector3(1,length/Mathf.Max(.01f,Mathf.Abs(rest.y)),1);
            arm.rotation=Quaternion.FromToRotation(hand.position-arm.position,delta)*arm.rotation;
        }
    }
}

using UnityEngine;

namespace RiverCrossing.Levels
{
    /// <summary>Simple reusable procedural poses. Replace the model with an Animator later without changing the session.</summary>
    public sealed class CrossingCharacter : MonoBehaviour
    {
        public Transform leftArm, rightArm, leftLeg, rightLeg, body;
        private Vector3 bodyRest;
        private void Awake() { bodyRest = body.localPosition; }

        public void Pose(bool seated, bool moving, bool celebrate, float clock, bool reducedMotion)
        {
            float swing = moving && !reducedMotion ? Mathf.Sin(clock * 10) * 28 : 0;
            body.localPosition = bodyRest + Vector3.up * (moving && !reducedMotion ? Mathf.Abs(Mathf.Sin(clock * 10)) * .035f : 0);
            leftLeg.localRotation = Quaternion.Euler(seated ? -78 : swing, 0, 0);
            rightLeg.localRotation = Quaternion.Euler(seated ? -78 : -swing, 0, 0);
            float row = seated && moving && !reducedMotion ? Mathf.Sin(clock * 4) * 18 : 0;
            leftArm.localRotation = Quaternion.Euler(seated ? -58 + row : -swing, 0, celebrate ? -145 : -7);
            rightArm.localRotation = Quaternion.Euler(seated ? -58 + row : swing, 0, celebrate ? 145 : 7);
        }
    }
}

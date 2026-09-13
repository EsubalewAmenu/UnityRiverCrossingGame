using UnityEngine;

namespace RiverCrossing.Levels
{
    public sealed class TutorialCrossing : CrossingLevelController
    {
        public TutorialHud hud;
        public CrossingSession Session { get; } = new CrossingSession();
        protected override ICrossingHud Hud => hud;
        protected override bool IsFinished => Session.Phase == CrossingPhase.Completed;
        protected override bool IsRowing => Session.Phase == CrossingPhase.Crossing;
        protected override bool IsWalking => Session.Phase == CrossingPhase.Boarding || Session.Phase == CrossingPhase.Disembarking;
        protected override bool IsSeated => Session.IsAboard && !IsWalking;
        protected override bool IsCelebrating => IsFinished;
        protected override void BindHud() => hud.Bind(this);
        protected override void HandleHit(Collider hit)
        {
            if (hit.GetComponentInParent<CrossingCharacter>() != null) TapTraveller();
            else if (hit.GetComponentInParent<CrossingBoat>() != null) TapBoat();
        }
        public override void PrimaryAction()
        {
            if (Session.Phase == CrossingPhase.AwaitingBoarding || Session.Phase == CrossingPhase.Arrived) TapTraveller();
            else if (Session.Phase == CrossingPhase.Aboard) TapBoat();
        }
        public void TapTraveller()
        {
            if (Paused || leaving) return;
            if (Session.TryBoard()) { movementStart = traveller.transform.position; elapsed = 0; }
            else if (Session.TryDisembark())
            {
                traveller.transform.SetParent(null, true); movementStart = traveller.transform.position; elapsed = 0;
            }
        }
        public void TapBoat()
        {
            if (Paused || leaving) return;
            if (Session.TryCross()) elapsed = 0;
            else if (Session.Phase == CrossingPhase.AwaitingBoarding) hud.ShowHint("The boat needs its rower. Tap the traveller first.");
        }
        protected override void Advance(float deltaTime)
        {
            var phase = Session.Phase;
            if (phase == CrossingPhase.Boarding)
            {
                float t = Mathf.Clamp01(elapsed / definition.boardingDuration);
                MoveArc(traveller.transform, movementStart, boat.seat.position, t, .35f);
                if (t >= 1)
                {
                    traveller.transform.SetParent(boat.seat, false); traveller.transform.localPosition = Vector3.zero;
                    traveller.transform.localRotation = Quaternion.Euler(0, 90, 0); Session.FinishBoarding();
                }
                Progress = t * .18f;
            }
            else if (phase == CrossingPhase.Crossing)
            {
                float t = Mathf.Clamp01(elapsed / definition.crossingDuration);
                boat.MoveBetween(leftMooring.position, rightMooring.position, t); Progress = .18f + t * .64f;
                if (t >= 1) Session.FinishCrossing();
            }
            else if (phase == CrossingPhase.Disembarking)
            {
                float t = Mathf.Clamp01(elapsed / definition.disembarkingDuration);
                MoveArc(traveller.transform, movementStart, rightLanding.position, t, .4f); Progress = .82f + t * .18f;
                if (t >= 1 && Session.FinishDisembarking()) CompleteLevel();
            }
        }
        public override void Restart() { Session.Reset(); base.Restart(); }
    }
}

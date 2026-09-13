using UnityEngine;

namespace RiverCrossing.Levels
{
    public enum TripAnimation { Idle, Boarding, Rowing, Landing }
    public sealed class RiverPuzzleController : CrossingLevelController
    {
        public PuzzleHud hud;
        public CrossingPassenger[] passengers;
        public RiverPuzzleSession Session { get; private set; }
        public RiverPuzzleDefinition Puzzle => (RiverPuzzleDefinition)definition;
        public TripAnimation Animation { get; private set; }
        private CrossingPassenger cargo;
        private Vector3 cargoStart, farmerStart;
        private RiverBank departure, destination;
        protected override ICrossingHud Hud => hud;
        protected override bool IsFinished => Session.Phase==PuzzlePhase.Completed||Session.Phase==PuzzlePhase.Failed;
        protected override bool IsRowing => Animation==TripAnimation.Rowing;
        protected override bool IsWalking => Animation==TripAnimation.Boarding||Animation==TripAnimation.Landing;
        protected override bool IsSeated => IsRowing;
        protected override bool IsCelebrating => Session.Phase==PuzzlePhase.Completed;
        protected override void Awake() { Session=Puzzle.CreateSession(); base.Awake(); }
        protected override void BindHud() => hud.Bind(this);
        protected override void HandleHit(Collider hit)
        {
            var passenger=hit.GetComponentInParent<CrossingPassenger>();
            if(passenger!=null) SelectPassenger(passenger.id);
            else if(hit.GetComponentInParent<CrossingBoat>()!=null||hit.GetComponentInParent<CrossingCharacter>()!=null) PrimaryAction();
        }
        public void SelectPassenger(string id)
        {
            if(Paused||leaving) return;
            if(id==Session.SelectedItem) id=null;
            if(!Session.Select(id)) return;
            foreach(var passenger in passengers) passenger.SetSelected(passenger.id==Session.SelectedItem);
        }
        public override void PrimaryAction()
        {
            if(Paused||leaving||!Session.BeginTrip()) return;
            departure=Session.FarmerBank; destination=departure==RiverBank.Left?RiverBank.Right:RiverBank.Left;
            cargo=null;
            foreach(var passenger in passengers)
            {
                passenger.SetSelected(false);
                if(passenger.id==Session.TravellingItem) cargo=passenger;
            }
            farmerStart=traveller.transform.position;
            if(cargo!=null) cargoStart=cargo.transform.position;
            traveller.transform.rotation=Quaternion.Euler(0,departure==RiverBank.Left?90:-90,0);
            elapsed=0; Animation=TripAnimation.Boarding;
        }
        private Vector3 Mooring(RiverBank bank) => (bank==RiverBank.Left?leftMooring:rightMooring).position;
        private Vector3 Landing(RiverBank bank) => (bank==RiverBank.Left?leftLanding:rightLanding).position;
        protected override void Advance(float deltaTime)
        {
            if(Animation==TripAnimation.Boarding)
            {
                float t=Mathf.Clamp01(elapsed/definition.boardingDuration);
                MoveArc(traveller.transform,farmerStart,boat.seat.position,t,.35f);
                if(cargo!=null) MoveArc(cargo.transform,cargoStart,boat.cargoSeat.position,t,.25f);
                if(t>=1)
                {
                    traveller.transform.SetParent(boat.seat,true); traveller.transform.localPosition=Vector3.zero;
                    if(cargo!=null) cargo.AttachTo(boat.cargoSeat);
                    elapsed=0; Animation=TripAnimation.Rowing;
                }
            }
            else if(Animation==TripAnimation.Rowing)
            {
                float t=Mathf.Clamp01(elapsed/definition.crossingDuration);
                boat.MoveBetween(Mooring(departure),Mooring(destination),t);
                if(t>=1)
                {
                    traveller.transform.SetParent(null,true); farmerStart=traveller.transform.position;
                    if(cargo!=null) { cargo.transform.SetParent(null,true); cargoStart=cargo.transform.position; cargo.RestoreScale(); }
                    elapsed=0; Animation=TripAnimation.Landing;
                }
            }
            else if(Animation==TripAnimation.Landing)
            {
                float t=Mathf.Clamp01(elapsed/definition.disembarkingDuration);
                MoveArc(traveller.transform,farmerStart,Landing(destination),t,.4f);
                if(cargo!=null) MoveArc(cargo.transform,cargoStart,cargo.Slot(destination).position,t,.25f);
                if(t>=1)
                {
                    Animation=TripAnimation.Idle; Session.FinishTrip();
                    if(cargo!=null) cargo.PlaceOn(destination);
                    if(Session.Phase==PuzzlePhase.Completed) CompleteLevel();
                }
            }
            if(cargo!=null) cargo.Animate(IsWalking,animationClock,ReducedMotion);
            Progress=Session.DeliveredCount/(float)Session.PassengerCount;
        }
        public override void Restart()
        {
            Session.Reset(); Animation=TripAnimation.Idle; cargo=null; base.Restart();
            foreach(var passenger in passengers) passenger.PlaceOn(RiverBank.Left);
        }
        public void Undo()
        {
            if(Paused||leaving||!Session.Undo()) return;
            Animation=TripAnimation.Idle; cargo=null; elapsed=0;
            traveller.transform.SetParent(null,true); traveller.transform.position=Landing(Session.FarmerBank);
            traveller.transform.rotation=Quaternion.Euler(0,Session.FarmerBank==RiverBank.Left?90:-90,0);
            traveller.Pose(false,false,false,0,true);
            boat.MoveBetween(Mooring(Session.FarmerBank),Mooring(Session.FarmerBank),0);
            foreach(var passenger in passengers) passenger.PlaceOn(Session.BankOf(passenger.id));
            Progress=Session.DeliveredCount/(float)Session.PassengerCount; hud.ResetPanels();
        }
    }
}

using UnityEngine;

namespace RiverCrossing.Levels
{
    public enum TripAnimation { Idle, Boarding, Unboarding, LoadingCargo, UnloadingCargo, Turning, Rowing, Landing }
    public sealed class RiverPuzzleController : CrossingLevelController, IPuzzleLevel
    {
        public PuzzleHud hud;
        public CrossingPassenger[] passengers;
        public RiverPuzzleSession Session { get; private set; }
        public RiverPuzzleDefinition Puzzle => (RiverPuzzleDefinition)definition;
        public TripAnimation Animation { get; private set; }
        public bool FarmerAboard { get; private set; }
        public bool CanGo => FarmerAboard && Animation==TripAnimation.Idle && Session.Phase==PuzzlePhase.Ready && !Paused;
        public bool CanLoad => Animation==TripAnimation.Idle && Session.Phase==PuzzlePhase.Ready && !Paused && !leaving;
        public CrossingLevelDefinition Definition => definition;
        public PuzzlePhase Phase => Session.Phase;
        public int DeliveredCount => Session.DeliveredCount;
        public int PassengerCount => Session.PassengerCount;
        public int Crossings => Session.Crossings;
        public bool CanUndo => Session.CanUndo&&Animation==TripAnimation.Idle&&!Paused;
        public string CounterNoun => "ITEMS";
        public string FailureReason => Session.FailureReason;
        public string FailureAdvice => "The farmer protects the items only on his own bank.";
        public string CapacityCopy => "BOAT CAPACITY: FARMER + 1 ITEM";
        public string[] RuleCopy => System.Array.ConvertAll(Puzzle.unattendedRules,r=>r.explanation);
        public string[] HelpCopy => new[]{"Tap the farmer and one item to board, in either order.","Tap an aboard passenger to step off. Choose another item to swap the load.","Press GO when the farmer is seated. You can return alone. UNDO takes back the last crossing."};
        public string CompletionCopy
        {
            get
            {
                string company="Farmer";
                for(int i=0;i<Puzzle.passengers.Length;i++) company+=(i==Puzzle.passengers.Length-1?" and ":", ")+Puzzle.passengers[i].displayName.ToLowerInvariant();
                return company+".\nAll together on the right bank.";
            }
        }
        private CrossingPassenger cargo;
        private string pendingCargo;
        private Vector3 cargoStart,farmerStart;
        private Quaternion turnStart;
        private RiverBank departure,destination;
        protected override ICrossingHud Hud => hud;
        protected override bool IsFinished => Session.Phase==PuzzlePhase.Completed||Session.Phase==PuzzlePhase.Failed;
        protected override bool IsRowing => Animation==TripAnimation.Rowing;
        protected override bool IsWalking => Animation==TripAnimation.Boarding||Animation==TripAnimation.Unboarding||Animation==TripAnimation.Landing||Animation==TripAnimation.LoadingCargo||Animation==TripAnimation.UnloadingCargo;
        protected override bool IsSeated => FarmerAboard;
        protected override bool IsCelebrating => Session.Phase==PuzzlePhase.Completed;
        protected override void Awake() { Session=Puzzle.CreateSession(); base.Awake(); }
        protected override void BindHud() => hud.Bind(this);
        protected override void HandleHit(Collider hit)
        {
            var passenger=hit.GetComponentInParent<CrossingPassenger>();
            if(passenger!=null) SelectPassenger(passenger.id);
            else if(hit.GetComponentInParent<CrossingCharacter>()!=null||hit.GetComponentInParent<CrossingBoat>()!=null) TapFarmer();
        }
        public void TapFarmer()
        {
            if(!CanLoad) return;
            farmerStart=traveller.transform.position; elapsed=0;
            if(FarmerAboard)
            {
                FarmerAboard=false; traveller.transform.SetParent(null,true); Animation=TripAnimation.Unboarding;
            }
            else
            {
                traveller.transform.rotation=Quaternion.Euler(0,Session.FarmerBank==RiverBank.Left?90:-90,0);
                Animation=TripAnimation.Boarding;
            }
        }
        public void SelectPassenger(string id)
        {
            if(!CanLoad) return;
            if(id!=null&&!Session.CanSelect(id)) { hud.ShowFeedback("That passenger is on the other bank."); return; }
            pendingCargo=id;
            if(cargo!=null)
            {
                if(id==cargo.id) pendingCargo=null;
                cargoStart=cargo.transform.position; cargo.transform.SetParent(null,true); cargo.RestoreScale();
                Animation=TripAnimation.UnloadingCargo; elapsed=0;
            }
            else if(id!=null) LoadCargo(id);
        }
        private void LoadCargo(string id)
        {
            cargo=System.Array.Find(passengers,p=>p.id==id); pendingCargo=null;
            Session.Select(id); cargoStart=cargo.transform.position;
            cargo.SetSelected(true); elapsed=0; Animation=TripAnimation.LoadingCargo;
        }
        public override void PrimaryAction()
        {
            if(!CanGo||leaving||!Session.BeginTrip()) return;
            departure=Session.FarmerBank; destination=departure==RiverBank.Left?RiverBank.Right:RiverBank.Left;
            turnStart=boat.transform.rotation; elapsed=0; Animation=TripAnimation.Turning;
        }
        private Vector3 Mooring(RiverBank bank) => (bank==RiverBank.Left?leftMooring:rightMooring).position;
        private Vector3 Landing(RiverBank bank) => (bank==RiverBank.Left?leftLanding:rightLanding).position;
        protected override void Advance(float deltaTime)
        {
            float t=Mathf.Clamp01(elapsed/definition.boardingDuration);
            if(Animation==TripAnimation.Boarding)
            {
                MoveArc(traveller.transform,farmerStart,boat.seat.position,t,.20f);
                if(t>=1)
                {
                    traveller.transform.SetParent(boat.seat,false); traveller.transform.localPosition=Vector3.zero;
                    traveller.transform.localRotation=Quaternion.Euler(0,90,0);
                    FarmerAboard=true; Animation=TripAnimation.Idle;
                }
            }
            else if(Animation==TripAnimation.Unboarding)
            {
                MoveArc(traveller.transform,farmerStart,Landing(Session.FarmerBank),t,.20f);
                if(t>=1) Animation=TripAnimation.Idle;
            }
            else if(Animation==TripAnimation.LoadingCargo)
            {
                MoveArc(cargo.transform,cargoStart,boat.cargoSeat.position,t,.24f);
                if(t>=1) { cargo.AttachTo(boat.cargoSeat); Animation=TripAnimation.Idle; }
            }
            else if(Animation==TripAnimation.UnloadingCargo)
            {
                MoveArc(cargo.transform,cargoStart,cargo.Slot(Session.FarmerBank).position,t,.24f);
                if(t>=1)
                {
                    cargo.PlaceOn(Session.FarmerBank); cargo=null; Session.Select(null); Animation=TripAnimation.Idle;
                    if(pendingCargo!=null) LoadCargo(pendingCargo);
                }
            }
            else if(Animation==TripAnimation.Turning)
            {
                float turn=Mathf.Clamp01(elapsed/.85f);
                boat.transform.rotation=Quaternion.Slerp(turnStart,Quaternion.Euler(0,departure==RiverBank.Left?0:180,0),Mathf.SmoothStep(0,1,turn));
                if(turn>=1) { Animation=TripAnimation.Rowing; elapsed=0; }
            }
            else if(Animation==TripAnimation.Rowing)
            {
                t=Mathf.Clamp01(elapsed/definition.crossingDuration); boat.MoveBetween(Mooring(departure),Mooring(destination),t);
                if(t>=1)
                {
                    FarmerAboard=false; traveller.transform.SetParent(null,true); farmerStart=traveller.transform.position;
                    if(cargo!=null) { cargo.transform.SetParent(null,true); cargoStart=cargo.transform.position; cargo.RestoreScale(); }
                    elapsed=0; Animation=TripAnimation.Landing;
                }
            }
            else if(Animation==TripAnimation.Landing)
            {
                t=Mathf.Clamp01(elapsed/definition.disembarkingDuration);
                MoveArc(traveller.transform,farmerStart,Landing(destination),t,.20f);
                if(cargo!=null) MoveArc(cargo.transform,cargoStart,cargo.Slot(destination).position,t,.24f);
                if(t>=1)
                {
                    Animation=TripAnimation.Idle; Session.FinishTrip();
                    if(cargo!=null) cargo.PlaceOn(destination); cargo=null;
                    if(Session.Phase==PuzzlePhase.Completed) CompleteLevel();
                }
            }
            foreach(var passenger in passengers)
                passenger.Animate(passenger==cargo&&(Animation==TripAnimation.LoadingCargo||Animation==TripAnimation.UnloadingCargo||Animation==TripAnimation.Landing),animationClock,ReducedMotion);
            Progress=Session.DeliveredCount/(float)Session.PassengerCount;
        }
        public override void Restart()
        {
            Session.Reset(); Animation=TripAnimation.Idle; FarmerAboard=false; cargo=null; pendingCargo=null; base.Restart();
            boat.transform.rotation=Quaternion.identity;
            foreach(var passenger in passengers) passenger.PlaceOn(RiverBank.Left);
        }
        public void Undo()
        {
            if(Paused||leaving||Animation!=TripAnimation.Idle||!Session.Undo()) return;
            FarmerAboard=false; cargo=null; pendingCargo=null; elapsed=0;
            traveller.transform.SetParent(null,true); traveller.transform.position=Landing(Session.FarmerBank);
            traveller.transform.rotation=Quaternion.Euler(0,Session.FarmerBank==RiverBank.Left?90:-90,0);
            traveller.Pose(false,false,false,0,true);
            boat.transform.rotation=Quaternion.Euler(0,Session.FarmerBank==RiverBank.Left?0:180,0);
            boat.MoveBetween(Mooring(Session.FarmerBank),Mooring(Session.FarmerBank),0);
            foreach(var passenger in passengers) passenger.PlaceOn(Session.BankOf(passenger.id));
            Progress=Session.DeliveredCount/(float)Session.PassengerCount; hud.ResetPanels();
        }
    }
}

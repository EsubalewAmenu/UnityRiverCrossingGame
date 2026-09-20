using UnityEngine;
namespace RiverCrossing.Levels
{
    public sealed class TwoBoatsController : CrossingLevelController,IPuzzleLevel
    {
        public PuzzleHud hud;
        public FerryPerson[] people;
        public CrossingBoat[] boats;
        public TwoBoatsDefinition Puzzle=>(TwoBoatsDefinition)definition;
        public TwoBoatsSession Session {get;private set;}
        public FerryAnimation Animation {get;private set;}
        private Vector3[] starts;
        private int changed=-1,departure,destination;
        private Quaternion turnStart;
        public CrossingLevelDefinition Definition=>definition;
        public PuzzlePhase Phase=>Session.Phase;
        public int DeliveredCount=>Session.Delivered;
        public int PassengerCount=>4;
        public int Crossings=>Session.Crossings;
        public bool CanGo=>Session.CanGo&&Animation==FerryAnimation.Idle&&!Paused&&!LandscapeOnly.Blocked;
        public bool CanUndo=>Session.CanUndo&&Animation==FerryAnimation.Idle&&!Paused;
        public string CounterNoun=>"PEOPLE";
        public string FailureReason=>"";
        public string FailureAdvice=>"Check weight, rowing skills and both boats.";
        public string CompletionCopy=>"All four travellers and both boats reached the right bank.";
        public string CapacityCopy=>"LARGE: 2 PEOPLE / 100 KG | SMALL: 1 PERSON / 70 KG";
        public string[] RuleCopy=>new[]{"Rowers: A (90 kg) large; B (70 kg) either; C (50 kg) and D (30 kg) small. Others may ride as passengers.","One boat per trip, with a rower. No empty crossings or tying boats together.","Select a boat, then board. Unload before switching boats."};
        public string[] HelpCopy=>RuleCopy;
        protected override ICrossingHud Hud=>hud;
        protected override bool IsFinished=>Phase==PuzzlePhase.Completed;
        protected override bool IsRowing=>Animation==FerryAnimation.Rowing;
        protected override bool IsWalking=>Animation==FerryAnimation.Loading||Animation==FerryAnimation.Landing;
        protected override bool IsSeated=>false;
        protected override bool IsCelebrating=>IsFinished;
        protected override void Awake(){Session=new TwoBoatsSession(Puzzle);starts=new Vector3[4];base.Awake();}
        protected override void BindHud()=>hud.Bind(this);
        protected override void HandleHit(Collider hit){var p=hit.GetComponentInParent<FerryPerson>();if(p!=null){TapPerson(System.Array.IndexOf(people,p));return;}var vessel=hit.GetComponentInParent<CrossingBoat>();if(vessel!=null)SelectBoat(System.Array.IndexOf(boats,vessel));}
        public int SeatIndex(int person){for(int i=0;i<Session.Aboard.Count;i++)if(Session.Aboard[i]==person)return i;return -1;}
        private Vector3 Stop(int stop)=>Mooring(Session.Selected,stop);
        public Vector3 Mooring(int vessel,int side)=>(side==0?leftMooring.position:rightMooring.position)+Vector3.forward*(vessel==0?3.4f:.4f);
        private Vector3 Slot(int person,int stop)=>people[person].Slot(stop==0?RiverBank.Left:RiverBank.Right);
        private void Place(int i){people[i].transform.SetParent(null,true);people[i].transform.position=Slot(i,Session.Location(i));people[i].transform.rotation=Quaternion.Euler(0,Session.Location(i)==1?-100:100,0);}
        public void SelectBoat(int vessel)
        {
            if(Animation!=FerryAnimation.Idle||Paused||leaving)return;
            if(!Session.SelectBoat(vessel)){hud.ShowFeedback("Unload the current boat before selecting another.");return;}
            boat=boats[vessel];hud.ClearFeedback();hud.Refresh();
        }
        public void TapPerson(int i)
        {
            if(Paused||leaving||LandscapeOnly.Blocked||Animation!=FerryAnimation.Idle)return;
            if(!Session.Toggle(i)){hud.ShowFeedback("Check the selected boat's bank, seats and weight limit.");return;}
            if(Session.CanGo||Session.Aboard.Count==0)hud.ClearFeedback();else hud.ShowFeedback("This boat needs a qualified rower before GO.");
            changed=i;for(int j=0;j<4;j++){starts[j]=people[j].transform.position;if(SeatIndex(j)>=0||j==i)people[j].transform.SetParent(null,true);}
            elapsed=0;Animation=FerryAnimation.Loading;
        }
        public override void PrimaryAction(){if(!CanGo||leaving||!Session.BeginTrip())return;departure=Session.BoatLocation(Session.Selected);destination=1-departure;turnStart=boat.transform.rotation;elapsed=0;Animation=FerryAnimation.Turning;}
        protected override void Advance(float deltaTime)
        {
            if(Animation==FerryAnimation.Loading)
            {
                float t=Mathf.Clamp01(elapsed/definition.boardingDuration);
                for(int i=0;i<4;i++){int seat=SeatIndex(i);if(seat>=0||i==changed){MoveArc(people[i].transform,starts[i],seat>=0?people[i].SeatPosition(boat.PersonSeat(seat)):Slot(i,Session.BoatLocation(Session.Selected)),t,.16f);if(t>=1){if(seat>=0)people[i].Sit(boat.PersonSeat(seat));else Place(i);}}}
                if(t>=1){Animation=FerryAnimation.Idle;changed=-1;}
            }
            else if(Animation==FerryAnimation.Turning)
            {
                float t=Mathf.Clamp01(elapsed/.85f);Vector3 direction=Stop(destination)-Stop(departure);
                float angle=-Mathf.Atan2(direction.z,direction.x)*Mathf.Rad2Deg;
                boat.transform.rotation=Quaternion.Slerp(turnStart,Quaternion.Euler(0,angle,0),Mathf.SmoothStep(0,1,t));
                if(t>=1){Animation=FerryAnimation.Rowing;elapsed=0;}
            }
            else if(Animation==FerryAnimation.Rowing)
            {
                float t=Mathf.Clamp01(elapsed/definition.crossingDuration);boat.MoveBetween(Stop(departure),Stop(destination),t);
                if(t>=1){foreach(int i in Session.Aboard){people[i].transform.SetParent(null,true);starts[i]=people[i].transform.position;}Animation=FerryAnimation.Landing;elapsed=0;}
            }
            else if(Animation==FerryAnimation.Landing)
            {
                float t=Mathf.Clamp01(elapsed/definition.disembarkingDuration);foreach(int i in Session.Aboard)MoveArc(people[i].transform,starts[i],Slot(i,destination),t,.16f);
                if(t>=1){Session.FinishTrip();Animation=FerryAnimation.Idle;for(int i=0;i<4;i++)Place(i);if(IsFinished)CompleteLevel();}
            }
            Progress=(DeliveredCount+Session.BoatsDelivered)/6f;
        }
        protected override void AnimateActors(){for(int i=0;i<4;i++){int seat=SeatIndex(i);bool seated=seat>=0&&(Animation==FerryAnimation.Idle||Animation==FerryAnimation.Turning||IsRowing);people[i].Pose(seated,IsWalking&&(seat>=0||i==changed),IsCelebrating,animationClock,ReducedMotion);if(seated&&seat==0)people[i].Character.HoldOars(boat);people[i].FaceBadge(levelCamera);}}
        public override void Restart(){Session.Reset();boat=boats[0];Animation=FerryAnimation.Idle;changed=-1;base.Restart();RestoreBoats();for(int i=0;i<4;i++)Place(i);}
        private void RestoreBoats(){for(int i=0;i<2;i++){boats[i].transform.rotation=Quaternion.Euler(0,Session.BoatLocation(i)==0?0:180,0);boats[i].MoveBetween(Mooring(i,Session.BoatLocation(i)),Mooring(i,Session.BoatLocation(i)),0);boats[i].Animate(false,0,true);}}
        public void Undo(){if(!CanUndo||leaving||!Session.Undo())return;changed=-1;elapsed=0;boat=boats[Session.Selected];RestoreBoats();for(int i=0;i<4;i++)Place(i);Progress=(DeliveredCount+Session.BoatsDelivered)/6f;hud.ResetPanels();}
    }
}

using UnityEngine;
namespace RiverCrossing.Levels
{
    public sealed class IslandController : CrossingLevelController,IPuzzleLevel
    {
        public PuzzleHud hud;
        public FerryPerson[] people;
        public Transform[] islandSlots;
        public Transform islandMooring;
        public Transform secondIslandMooring; public Transform[] secondIslandSlots;
        public IslandSession Session {get;private set;}
        public FerryAnimation Animation {get;private set;}
        private Vector3[] starts;
        private int changed=-1,departure,destination;
        private Quaternion turnStart;
        public CrossingLevelDefinition Definition=>definition;
        public PuzzlePhase Phase=>Session.Phase;
        public int DeliveredCount=>Session.Delivered;
        public int PassengerCount=>people.Length;
        public int Crossings=>Session.Crossings;
        public bool CanGo=>Session.CanGo&&Animation==FerryAnimation.Idle&&!Paused&&!LandscapeOnly.Blocked;
        public bool CanUndo=>Session.CanUndo&&Animation==FerryAnimation.Idle&&!Paused;
        public string CounterNoun=>"PEOPLE";
        public string FailureReason=>"";
        public string FailureAdvice=>"Travel between neighboring stops.";
        public string CompletionCopy=>Session.Relay?"All four travellers completed the island relay!":"All five travellers reached Bank B via the island.";
        public string CapacityCopy=>Session.Relay?"BOAT: 2 PEOPLE - A & B ROW":"BOAT: 2 PEOPLE - EVERYONE CAN ROW";
        public string[] RuleCopy=>Session.Relay?new[]{"Travel Start - Island A - Island B - End, one stop at a time.","Only A and B row. Each has 8 charges; choose who rows when both are aboard.","Each crossing spends one charge from the selected rower.","Each island holds at most 2 people after landing. Everyone disembarks.","Bring all four people to End. The boat cannot move empty."}:new[]{"Travel only between Bank A and Island, or Island and Bank B.","At the island, choose Bank A or Bank B before GO.","Carry one or two people. The boat cannot move empty.","Bring all five people to Bank B. Each one-way leg counts as a crossing."};
        public string[] HelpCopy=>RuleCopy;
        protected override ICrossingHud Hud=>hud;
        protected override bool IsFinished=>Phase==PuzzlePhase.Completed;
        protected override bool IsRowing=>Animation==FerryAnimation.Rowing;
        protected override bool IsWalking=>Animation==FerryAnimation.Loading||Animation==FerryAnimation.Landing;
        protected override bool IsSeated=>false;
        protected override bool IsCelebrating=>IsFinished;
        protected override void Awake(){Session=((IslandDefinition)definition).CreateSession();starts=new Vector3[people.Length];base.Awake();}
        protected override void BindHud()=>hud.Bind(this);
        protected override void HandleHit(Collider hit){var p=hit.GetComponentInParent<FerryPerson>();if(p!=null)TapPerson(System.Array.IndexOf(people,p));}
        public int SeatIndex(int person){for(int i=0;i<Session.Aboard.Count;i++)if(Session.Aboard[i]==person)return i;return -1;}
        private Vector3 Stop(int stop)=>stop==0?leftMooring.position:stop==1?islandMooring.position:Session.Relay&&stop==2?secondIslandMooring.position:rightMooring.position;
        private Vector3 Slot(int person,int stop)=>stop==1?islandSlots[person].position:Session.Relay&&stop==2?secondIslandSlots[person].position:people[person].Slot(stop==0?RiverBank.Left:RiverBank.Right);
        private void Place(int i){people[i].transform.SetParent(null,true);people[i].transform.position=Slot(i,Session.Location(i));people[i].transform.rotation=Quaternion.Euler(0,Session.Location(i)==Session.End?-100:100,0);}
        public void SelectDestination(int stop){if(Animation==FerryAnimation.Idle&&!Paused&&!leaving)Session.SelectDestination(stop);}
        public void SelectRower(int i){if(Animation!=FerryAnimation.Idle||Paused||leaving||!Session.SelectRower(i))return;foreach(int person in Session.Aboard)people[person].Sit(boat.PersonSeat(SeatIndex(person)));}
        public void TapPerson(int i)
        {
            if(Paused||leaving||LandscapeOnly.Blocked||Animation!=FerryAnimation.Idle)return;
            if(!Session.Toggle(i)){hud.ShowFeedback("Board up to two people from the boat's current stop.");return;}
            changed=i;for(int j=0;j<people.Length;j++){starts[j]=people[j].transform.position;if(SeatIndex(j)>=0||j==i)people[j].transform.SetParent(null,true);}
            elapsed=0;Animation=FerryAnimation.Loading;
        }
        public override void PrimaryAction(){if(!CanGo||leaving||!Session.BeginTrip())return;departure=Session.Boat;destination=Session.Destination;turnStart=boat.transform.rotation;elapsed=0;Animation=FerryAnimation.Turning;}
        protected override void Advance(float deltaTime)
        {
            if(Animation==FerryAnimation.Loading)
            {
                float t=Mathf.Clamp01(elapsed/definition.boardingDuration);
                for(int i=0;i<people.Length;i++){int seat=SeatIndex(i);if(seat>=0||i==changed){MoveArc(people[i].transform,starts[i],seat>=0?people[i].SeatPosition(boat.PersonSeat(seat)):Slot(i,Session.Boat),t,.16f);if(t>=1){if(seat>=0)people[i].Sit(boat.PersonSeat(seat));else Place(i);}}}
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
                if(t>=1){Session.FinishTrip();Animation=FerryAnimation.Idle;for(int i=0;i<people.Length;i++)Place(i);if(IsFinished)CompleteLevel();}
            }
            Progress=DeliveredCount/(float)PassengerCount;
        }
        protected override void AnimateActors(){for(int i=0;i<people.Length;i++){int seat=SeatIndex(i);bool seated=seat>=0&&(Animation==FerryAnimation.Idle||Animation==FerryAnimation.Turning||IsRowing);people[i].Pose(seated,IsWalking&&(seat>=0||i==changed),IsCelebrating,animationClock,ReducedMotion);if(seated&&seat==0)people[i].Character.HoldOars(boat);people[i].FaceBadge(levelCamera);}}
        public override void Restart(){Session.Reset();Animation=FerryAnimation.Idle;changed=-1;base.Restart();boat.transform.rotation=Quaternion.identity;for(int i=0;i<people.Length;i++)Place(i);}
        public void Undo(){if(!CanUndo||leaving||!Session.Undo())return;changed=-1;elapsed=0;boat.MoveBetween(Stop(Session.Boat),Stop(Session.Boat),0);for(int i=0;i<people.Length;i++)Place(i);Progress=DeliveredCount/(float)PassengerCount;hud.ResetPanels();}
    }
}

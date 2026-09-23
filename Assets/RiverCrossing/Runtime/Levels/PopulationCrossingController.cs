using System.Collections.Generic;
using UnityEngine;
namespace RiverCrossing.Levels
{
    public enum FerryAnimation { Idle, Loading, Turning, Rowing, Landing, StormWarning, StormReturn }
    public sealed class PopulationCrossingController : CrossingLevelController,IPuzzleLevel
    {
        public PuzzleHud hud;
        public FerryPerson[] people;
        public PopulationCrossingSession Session { get; private set; }
        public FerryAnimation Animation { get; private set; }
        private Vector3[] starts;
        private string changed;
        private string[] crew;
        private RiverBank departure,destination;
        private Quaternion turnStart;
        private bool drifting;
        public PopulationLevelDefinition Puzzle => (PopulationLevelDefinition)definition;
        public CrossingLevelDefinition Definition=>definition;
        public PuzzlePhase Phase=>Session.Phase;
        public int DeliveredCount=>Session.DeliveredCount;
        public int PassengerCount=>Session.PassengerCount;
        public int Crossings=>Session.Crossings;
        public bool CanGo=>Session.CanGo&&Animation==FerryAnimation.Idle&&!Paused&&!LandscapeOnly.Blocked;
        public bool CanUndo=>Session.CanUndo&&Animation==FerryAnimation.Idle&&!Paused;
        public string CounterNoun=>string.IsNullOrEmpty(Puzzle.counterLabel)?"PEOPLE":Puzzle.counterLabel;
        public string FailureReason=>Session.FailureReason;
        public string FailureAdvice=>!string.IsNullOrEmpty(Puzzle.failureAdvice)?Puzzle.failureAdvice:Puzzle.RequiresSupervision?"Keep A with the Adult, or alone.":Puzzle.weightCapacityKg>0?"Keep the boat at or below "+Puzzle.weightCapacityKg+" kg.":Puzzle.jealousCouples?"Keep each wife with her husband whenever another husband is on the same bank.":"On each bank, missionaries must never be outnumbered. A bank with no missionaries is safe.";
        public string CompletionCopy=>Session.Potion!=null?"All three potions delivered with "+Session.Potion.Total.ToString("0.###")+" full containers of power.":!string.IsNullOrEmpty(Puzzle.completionText)?Puzzle.completionText:Puzzle.RequiresSupervision?"Everyone is safely across.":Puzzle.noBankRestrictions?"The whole team is safely\non the right bank.":Puzzle.weightCapacityKg>0?"The whole family is together\non the right bank.":Puzzle.jealousCouples?"All three couples are safely\non the right bank.":"All "+PassengerCount+" people are safely\non the right bank.";
        public string CapacityCopy=>!string.IsNullOrEmpty(Puzzle.capacityText)?Puzzle.capacityText:Puzzle.weightCapacityKg>0?"BOAT CAPACITY: "+Puzzle.weightCapacityKg+" KG":"BOAT CAPACITY: "+Puzzle.capacity+" PEOPLE";
        public string[] RuleCopy=>Puzzle.ruleText!=null&&Puzzle.ruleText.Length>0?Puzzle.ruleText:Puzzle.RequiresSupervision?new[]{"A needs the Adult when with other children.","A may stay alone on a bank.","Adult, B, C and D can row. A cannot."}:Puzzle.noBankRestrictions?new[]{"Only the Boss and the two Workers can row the boat.","The Intern cannot row and must travel with the Boss or a Worker.","The boat carries up to two people and cannot cross empty."}:Puzzle.weightCapacityKg>0?new[]{"Father and Mother weigh 80 kg each. Each son weighs 40 kg.","The boat carries at most 80 kg: one parent alone, or up to two sons.","The boat cannot cross empty. Anyone can row."}:Puzzle.jealousCouples?new[]{"No wife can be on a bank with another husband unless her own husband is also present.","A bank containing only wives is safe.","At least one person must be in the boat. Either spouse can row."}:new[]{"If cannibals outnumber missionaries on either bank, the missionaries are eaten.","A bank with no missionaries is safe.","At least one person must be in the boat. Either group can row."};
        public string[] HelpCopy=>Puzzle.helpText!=null&&Puzzle.helpText.Length>0?Puzzle.helpText:Puzzle.RequiresSupervision?new[]{"Board up to two people, then press GO.","Check both banks. A needs supervision around B, C or D.","A needs a rower in the boat. Undo takes back a crossing."}:Puzzle.noBankRestrictions?new[]{"BOSS, W1 and W2 can row. The INTERN rides as a passenger.","Tap up to two people to board, then press GO. You can select the Intern first; a skilled teammate will take the oars.","Plan who brings the boat back. Tap aboard people to unload; Undo takes back the last crossing."}:Puzzle.weightCapacityKg>0?new[]{"DAD and MOM weigh 80 kg each. S1 and S2 weigh 40 kg each.","Tap passengers to board. Tap an aboard person to unload. The weight display shows the current load.","Press GO to cross. Use the sons to bring the boat back for each parent. Undo takes back one crossing."}:Puzzle.jealousCouples?new[]{"H1 and W1 are a couple, as are H2/W2 and H3/W3. Matching colors identify partners.","Tap one or two people to board, then press GO. Tap an aboard person to step off.","Everyone steps ashore on arrival. Check both banks before leaving. UNDO takes back the last crossing."}:new[]{"Blue M badges are missionaries. Red C badges are cannibals.","Tap up to "+Puzzle.capacity+" people to board, then press GO. Tap an aboard person to step off. If the boat is full, unload someone first.","Press GO to cross. Everyone steps ashore on arrival. UNDO takes back the last crossing."};
        protected override ICrossingHud Hud=>hud;
        protected override bool IsFinished=>Phase==PuzzlePhase.Completed||Phase==PuzzlePhase.Failed;
        protected override bool IsRowing=>Animation==FerryAnimation.Rowing;
        protected override bool IsWalking=>Animation==FerryAnimation.Loading||Animation==FerryAnimation.Landing;
        protected override bool IsSeated=>false;
        protected override bool IsCelebrating=>Phase==PuzzlePhase.Completed;
        protected override void Awake() { Session=Puzzle.CreateSession(); starts=new Vector3[people.Length]; base.Awake(); }
        protected override void BindHud()=>hud.Bind(this);
        protected override void HandleHit(Collider hit)
        {
            var person=hit.GetComponentInParent<FerryPerson>(); if(person!=null) TapPerson(person.id);
        }
        private Transform Seat(int index)=>boat.PersonSeat(index);
        private Vector3 Mooring(RiverBank bank)=>(bank==RiverBank.Left?leftMooring:rightMooring).position;
        private int SeatIndex(string id)
        { if(Puzzle.HasElementalWard&&Session.IsAboard(id))return Session.IsFixedRower(id)?0:id==Puzzle.elementalWard.totemId?2:1; for(int i=0;i<Session.Aboard.Count;i++) if(Session.Aboard[i]==id) return !Session.HasRower&&Session.Aboard.Count==1?1:i; return -1; }
        public void TapPerson(string id)
        {
            if(Paused||leaving||LandscapeOnly.Blocked||Animation!=FerryAnimation.Idle) return;
            if(Session.IsFixedRower(id)){hud.ShowFeedback(Session.Guards!=null?"You stay at the controls. Board one guard, then choose a lever.":Puzzle.HasElementalWard?"The Summoner stays at the oars.":Session.Potion!=null?"You stay at the oars. Board a potion, then choose DRAIN.":"The zookeeper stays in the boat.");return;}
            if(!Session.Toggle(id)) { hud.ShowFeedback(Puzzle.HasElementalWard&&Session.BankOf(id)==Session.BoatBank?"Carry one elemental, plus the totem in its own slot.":Session.WouldExceedWeight(id)?"That would exceed "+Puzzle.weightCapacityKg+" kg. Unload someone first.":Session.Aboard.Count>=Puzzle.capacity?"The boat is full. Tap someone aboard to unload.":"That person is on the other bank."); return; }
            if(Session.CrewRestriction!=null)hud.ShowFeedback(Session.CrewRestriction);
            else if(!Session.HasRower&&Session.Aboard.Count>0)hud.ShowFeedback("A skilled rower must join the passenger before GO.");
            if((Session.ShiftingRaft!=null||Session.Tiered!=null)&&Session.CrewRestriction==null||(Session.HungryCrew!=null||Session.Magnetic||Session.Amnesiacs!=null||Session.Court!=null||Session.SharkLantern!=null||Session.IncompatibleCrew!=null||Session.Fuel!=null)&&Session.CanGo)hud.ClearFeedback();
            changed=id;
            for(int i=0;i<people.Length;i++)
            {
                starts[i]=people[i].transform.position;
                if(!Session.IsFixedRower(people[i].id)&&(Session.IsAboard(people[i].id)||people[i].id==changed)) people[i].transform.SetParent(null,true);
            }
            elapsed=0; Animation=FerryAnimation.Loading;
        }
        public override void PrimaryAction()
        {
            if(!CanGo||leaving||!Session.BeginTrip()) return;
            drifting=Session.WillDrift;crew=new List<string>(Session.Aboard).ToArray(); departure=Session.BoatBank; destination=departure==RiverBank.Left?RiverBank.Right:RiverBank.Left;
            turnStart=boat.transform.rotation; elapsed=0; Animation=FerryAnimation.Turning;
        }
        protected override void Advance(float deltaTime)
        {
            if(Animation==FerryAnimation.Loading)
            {
                float t=Mathf.Clamp01(elapsed/definition.boardingDuration);
                for(int i=0;i<people.Length;i++)
                {
                    if(Session.IsFixedRower(people[i].id))continue;
                    int seat=SeatIndex(people[i].id);
                    if(seat>=0||people[i].id==changed) MoveArc(people[i].transform,starts[i],seat>=0?people[i].SeatPosition(Seat(seat)):people[i].Slot(Session.BoatBank),t,.16f);
                    if(t>=1) { if(seat>=0) people[i].Sit(Seat(seat)); else if(people[i].id==changed) people[i].Place(Session.BoatBank); }
                }
                if(t>=1) { Animation=FerryAnimation.Idle; changed=null; }
            }
            else if(Animation==FerryAnimation.Turning)
            {
                float t=Mathf.Clamp01(elapsed/.85f);
                boat.transform.rotation=Quaternion.Slerp(turnStart,Quaternion.Euler(0,departure==RiverBank.Left?0:180,0),Mathf.SmoothStep(0,1,t));
                if(t>=1) { Animation=FerryAnimation.Rowing; elapsed=0; }
            }
            else if(Animation==FerryAnimation.Rowing)
            {
                float t=Mathf.Clamp01(elapsed/(definition.crossingDuration*(Session.Magnetic&&Session.Aboard.Count==1?2:1)));
                if(Session.Guards!=null&&!Session.Guards.SelectedIsSafe){boat.MoveBetween(Mooring(departure),Mooring(destination),t*.18f);boat.transform.position+=Vector3.down*(t*1.8f);if(t>=1){Session.FinishTrip();Animation=FerryAnimation.Idle;crew=null;foreach(var person in people)if(!Session.IsFixedRower(person.id))PlacePerson(person);}return;}
                boat.MoveBetween(Mooring(departure),Mooring(destination),drifting?Mathf.Sin(t*Mathf.PI)*.4f:t);
                if(t>=1)
                {
                    for(int i=0;i<people.Length;i++) if(Session.IsAboard(people[i].id)&&!Session.IsFixedRower(people[i].id)) { people[i].transform.SetParent(null,true); starts[i]=people[i].transform.position; }
                    if(drifting)destination=departure;Animation=FerryAnimation.Landing; elapsed=0;
                }
            }
            else if(Animation==FerryAnimation.Landing)
            {
                float t=Mathf.Clamp01(elapsed/definition.disembarkingDuration);
                for(int i=0;i<people.Length;i++) if(Session.IsAboard(people[i].id)&&!Session.IsFixedRower(people[i].id)) MoveArc(people[i].transform,starts[i],people[i].Slot(destination),t,.16f);
                if(t>=1)
                {
                    Session.FinishTrip();if(Session.Amnesiacs!=null)hud.ShowFeedback(Session.Amnesiacs.Clue); Animation=FerryAnimation.Idle;
                    foreach(var person in people) PlacePerson(person); crew=null;
                    if(Session.Storm!=null&&Session.Storm.Pending){for(int i=0;i<people.Length;i++)starts[i]=people[i].transform.position;Animation=FerryAnimation.StormWarning;elapsed=0;}
                    if(Phase==PuzzlePhase.Completed) CompleteLevel();
                }
            }
            else if(Animation==FerryAnimation.StormWarning)
            {
                if(elapsed>=2.5f){Animation=FerryAnimation.StormReturn;elapsed=0;}
            }
            else if(Animation==FerryAnimation.StormReturn)
            {
                float t=Mathf.Clamp01(elapsed/(ReducedMotion?.8f:2.5f));
                for(int i=0;i<people.Length;i++)if(Session.Storm.Returns(people[i].id))MoveArc(people[i].transform,starts[i],people[i].Slot(RiverBank.Left),t,ReducedMotion?0:.7f);
                if(t>=1){Session.ResolveStorm();foreach(var person in people)PlacePerson(person);Animation=FerryAnimation.Idle;hud.ShowFeedback("Storm passed. The boat stays on the right bank.");}
            }
            Progress=DeliveredCount/(float)PassengerCount;
        }
        protected override void AnimateActors()
        {
            foreach(var person in people)
            {
                if(Session.Fuel!=null&&Session.Fuel.CanIndex(person.id)>=0)person.badge.text=person.id+(Session.Fuel.Full(Session.Fuel.CanIndex(person.id))?" - 3 L":" - EMPTY");
                if(Session.Storm!=null){bool selected=Session.Storm.Pending&&Session.Storm.Returns(person.id);person.badge.text=person.id+(selected?"  WIND":"");person.badge.color=selected?new Color(1,.8f,.25f):Color.white;}
                int index=SeatIndex(person.id);
                bool seated=Session.IsFixedRower(person.id)||index>=0&&(Animation==FerryAnimation.Idle||Animation==FerryAnimation.Turning||Animation==FerryAnimation.Rowing);
                bool walking=(Animation==FerryAnimation.Loading&&(index>=0||person.id==changed))||(Animation==FerryAnimation.Landing&&index>=0);
                person.Pose(seated,walking||(seated&&index==0&&IsRowing),IsCelebrating,animationClock,ReducedMotion);
                if(seated&&index==0&&Session.CanRow(person.id)&&!person.isCargo) person.Character.HoldOars(boat);
                if(Session.Potion!=null)person.badge.gameObject.SetActive(!seated);
                if(Session.Potion!=null&&Session.Potion.Contains(person.id))
                {
                    double power=Session.Potion.Power(person.id);
                    person.badge.text=person.id+"  "+(power*100).ToString("0.##")+"%";
                    var liquid=person.transform.Find("Potion liquid");
                    if(liquid!=null)liquid.localScale=new Vector3(.58f,Mathf.Max(.06f,.8f*(float)power),.58f);
                }
                if(Puzzle.HasElementalWard&&person.id==Puzzle.elementalWard.totemId)
                {
                    bool wardActive=!Session.IsAboard(person.id);var ring=person.transform.Find("Ward halo");if(ring!=null)ring.gameObject.SetActive(wardActive);
                    person.badge.text=wardActive?"TOTEM - WARD":"TOTEM";
                }
                person.FaceBadge(levelCamera);
            }
        }
        private void PlacePerson(FerryPerson person){if(Session.IsFixedRower(person.id))person.Sit(boat.seat);else person.Place(Session.BankOf(person.id));}
        public override void Restart()
        {
            Session.Reset(); Animation=FerryAnimation.Idle; changed=null; crew=null; base.Restart(); boat.transform.rotation=Quaternion.identity;
            foreach(var person in people) { PlacePerson(person); person.Pose(Session.IsFixedRower(person.id),false,false,0,true); if(Session.IsFixedRower(person.id))person.Character.HoldOars(boat); person.FaceBadge(levelCamera); }
        }
        public void Refuel(int index){if(Paused||leaving||Animation!=FerryAnimation.Idle||!Session.Refuel(index))return;hud.ClearFeedback();AnimateActors();hud.Refresh();}
        public void Undo()
        {
            if(!CanUndo||leaving||!Session.Undo()) return;
            changed=null; crew=null; elapsed=0;
            boat.transform.rotation=Quaternion.Euler(0,Session.BoatBank==RiverBank.Left?0:180,0); boat.MoveBetween(Mooring(Session.BoatBank),Mooring(Session.BoatBank),0);
            foreach(var person in people) { PlacePerson(person); person.Pose(Session.IsFixedRower(person.id),false,false,0,true); if(Session.IsFixedRower(person.id))person.Character.HoldOars(boat); person.FaceBadge(levelCamera); }
            Progress=DeliveredCount/(float)PassengerCount; hud.ResetPanels();
        }
    }
}

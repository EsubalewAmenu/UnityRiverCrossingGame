using System;
using System.Collections.Generic;

namespace RiverCrossing.Levels
{
    public enum FerryRole { Missionary, Cannibal, Husband, Wife, Family, Knight, Squire, Cargo }
    /// <summary>Two-group ferry state. Loading is reversible; safety is checked on departure and arrival.</summary>
    public sealed class PopulationCrossingSession
    {
        public static bool IsProtectedRole(FerryRole role)=>role==FerryRole.Wife||role==FerryRole.Squire;
        public static bool IsSupervisorRole(FerryRole role)=>role==FerryRole.Husband||role==FerryRole.Knight;
        private readonly Dictionary<string,FerryRole> roles;
        private readonly Dictionary<string,RiverBank> banks=new Dictionary<string,RiverBank>();
        private readonly List<string> aboard=new List<string>();
        private readonly Stack<Snapshot> history=new Stack<Snapshot>();
        private string departureFailure;
        private readonly HashSet<string> nonRowers;
        private readonly bool noBankRestrictions;
        private readonly string outnumberingFailure;
        private readonly string tripLimitFailure;
        private readonly CargoEscortRule[] cargoEscortRules;
        private readonly GuardedCargoRule[] guardedCargoRules;
        public ElementalWardRule Ward { get; }
        public ClanFeudRule Feud { get; }
        public HungryCrewRule HungryCrew {get;}
        public CourtRule Court {get;}
        public CommandSupervisionRule CommandSupervision {get;}
        public IncompatibleCrewRule[] IncompatibleCrew {get;}
        public SharkLanternState SharkLantern {get;private set;}
        public bool SelectLantern(bool carry)=>Phase==PuzzlePhase.Ready&&SharkLantern!=null&&SharkLantern.Select(carry,BoatBank);
        public FuelState Fuel {get;private set;}
        public bool Refuel(int index){if(Fuel==null||!Fuel.CanRefuel(this,index))return false;PushSnapshot();Fuel.Refuel(index);return true;}
        public ShiftingGoalState Storm {get;private set;}
        public LyingGuardsState Guards {get;private set;}
        public bool SelectLever(int lever)=>Phase==PuzzlePhase.Ready&&Guards!=null&&Guards.Select(lever);
        public bool AskGuard(string guard,int question)=>Guards!=null&&Guards.Ask(this,guard,question);
        public bool Magnetic {get;}
        public AmnesiacState Amnesiacs {get;private set;}
        public bool WillDrift=>Amnesiacs!=null&&!Amnesiacs.HasBoatman(aboard);
        public int CreditsUsed {get;private set;}
        public int CreditsRemaining=>Math.Max(0,7-CreditsUsed);
        public int SelectedCreditCost=>Magnetic?MagneticRules.Cost(BoatBank,aboard):0;
        public ShiftingRaftState ShiftingRaft {get;private set;}
        public TieredRowingState Tiered {get;private set;}
        private void OrderTieredRower(){if(Tiered==null)return;string rower=Tiered.Rower(aboard);if(rower!=null){aboard.Remove(rower);aboard.Insert(0,rower);}}
        public string CrewRestriction=>(Guards!=null&&Guards.Selected<0?"Choose LEFT or RIGHT lever before GO.":null)??(Fuel!=null&&Fuel.Liters==0?"Tank empty. Refuel at the right dock, or Undo.":null)??IncompatibleCrewRule.Restriction(IncompatibleCrew,aboard)??SharkLantern?.Restriction(BoatBank,aboard.Count)??Court?.Failure(aboard,true)??Amnesiacs?.Restriction(BoatBank,aboard)??(Magnetic?MagneticRules.Restriction(BoatBank,aboard):null)??Tiered?.Restriction(aboard)??ShiftingRaft?.Restriction(BoatBank,aboard)??Ward?.CrewRestriction(aboard)??CargoEscortRule.Restriction(cargoEscortRules,aboard);
        private readonly SupervisionRule supervision;
        private readonly string fixedRowerId;
        private readonly UnattendedRule[] unattendedRules;
        public bool IsFixedRower(string id)=>!string.IsNullOrEmpty(fixedRowerId)&&id==fixedRowerId;
        private void KeepRower(){if(!string.IsNullOrEmpty(fixedRowerId)&&!aboard.Contains(fixedRowerId))aboard.Insert(0,fixedRowerId); }
        public bool CanRow(string id)=>roles.ContainsKey(id)&&!nonRowers.Contains(id)&&(Tiered==null||Tiered.Skilled(id))&&(Isotope==null||id!=Isotope.Rule.scientistId||Isotope.RowsLeft>0);
        public bool HasRower { get {if(Tiered!=null)return Tiered.Rower(aboard)!=null;foreach(string id in aboard)if(CanRow(id))return true;return false;} }
        private readonly Dictionary<string,string> spouses;
        private readonly Dictionary<string,int> weights;
        public PotionCargo Potion { get; }
        public IsotopeState Isotope {get;private set;}
        public bool SelectDrain(string id)=>Phase==PuzzlePhase.Ready&&Potion!=null&&Potion.Select(id,Aboard);
        public int WeightCapacityKg { get; }
        public int AboardWeightKg { get {int sum=0;if(weights!=null)foreach(string id in aboard)sum+=weights[id];return sum;} }
        public bool WouldExceedWeight(string id)=>weights!=null&&weights.ContainsKey(id)&&!aboard.Contains(id)&&AboardWeightKg+weights[id]>WeightCapacityKg;
        private sealed class Snapshot { public Dictionary<string,RiverBank> banks; public RiverBank boat; public int crossings,credits;public ShiftingGoalState storm;public FuelState fuel;public SharkLanternState lantern; public Dictionary<string,double> potion; public IsotopeState isotope; public ShiftingRaftState shifting;public TieredRowingState tiered; }
        public PuzzlePhase Phase { get; private set; }
        public RiverBank BoatBank { get; private set; }
        public int Capacity { get; }
        public int Crossings { get; private set; }
        public int MaxTrips { get; }
        public int TripsRemaining=>MaxTrips>0?Math.Max(0,MaxTrips-Crossings):int.MaxValue;
        public bool TimerExpired { get; private set; }
        public string FailureReason { get; private set; }
        public IReadOnlyList<string> Aboard => aboard.AsReadOnly();
        public int PassengerCount => banks.Count;
        public int DeliveredCount { get { int count=0; foreach(var b in banks.Values) if(b==RiverBank.Right) count++; return count; } }
        public bool CanUndo => (Amnesiacs==null||Amnesiacs.Mistakes<=2)&&history.Count>0&&(Phase==PuzzlePhase.Ready||Phase==PuzzlePhase.Failed);
        public bool CanGo => Phase==PuzzlePhase.Ready&&aboard.Count>0&&HasRower&&CrewRestriction==null&&(Potion==null||Potion.CanDrain(Aboard))&&aboard.Count<=Capacity&&(weights==null||AboardWeightKg<=WeightCapacityKg);
        public PopulationCrossingSession(IDictionary<string,FerryRole> people,int capacity=2,IDictionary<string,string> spouses=null,IDictionary<string,int> weights=null,int weightCapacityKg=0,IEnumerable<string> nonRowers=null,bool noBankRestrictions=false,SupervisionRule supervision=null,string fixedRowerId=null,UnattendedRule[] unattendedRules=null,string outnumberingFailure=null,int maxTrips=0,CargoEscortRule[] cargoEscortRules=null,PotionRule potionRule=null,GuardedCargoRule[] guardedCargoRules=null,ElementalWardRule elementalWard=null,ClanFeudRule clanFeud=null,IsotopeRule isotopeRule=null,bool shiftingRaft=false,TieredRowingRule tieredRowing=null,HungryCrewRule hungryCrew=null,bool magnetic=false,bool amnesiacs=false,CourtRule court=null,bool sharkLantern=false,IncompatibleCrewRule[] incompatibleCrew=null,bool fuelCrisis=false,CommandSupervisionRule commandSupervision=null,bool shiftingGoal=false,bool lyingGuards=false,string tripLimitFailure=null)
        {
            if(people==null||people.Count==0||capacity<1) throw new ArgumentException("People and a positive boat capacity are required.");
            this.tripLimitFailure=tripLimitFailure;
            if(maxTrips<0)throw new ArgumentOutOfRangeException(nameof(maxTrips));MaxTrips=maxTrips;this.cargoEscortRules=cargoEscortRules;this.guardedCargoRules=guardedCargoRules;
            Guards=lyingGuards?new LyingGuardsState(0):null;Storm=shiftingGoal?new ShiftingGoalState(UnityEngine.Random.Range(0,int.MaxValue)):null;CommandSupervision=commandSupervision;Fuel=fuelCrisis?new FuelState():null;IncompatibleCrew=incompatibleCrew;SharkLantern=sharkLantern?new SharkLanternState():null;Court=court;Amnesiacs=amnesiacs?new AmnesiacState():null;Magnetic=magnetic;HungryCrew=hungryCrew;Tiered=tieredRowing==null?null:new TieredRowingState(tieredRowing);ShiftingRaft=shiftingRaft?new ShiftingRaftState():null;Ward=elementalWard;Feud=clanFeud;Isotope=isotopeRule==null?null:new IsotopeState(isotopeRule);
            roles=new Dictionary<string,FerryRole>(people); Capacity=capacity;this.supervision=supervision;this.fixedRowerId=fixedRowerId;this.unattendedRules=unattendedRules;
            this.nonRowers=nonRowers==null?new HashSet<string>():new HashSet<string>(nonRowers);this.noBankRestrictions=noBankRestrictions;this.outnumberingFailure=outnumberingFailure;
            this.spouses=spouses==null?null:new Dictionary<string,string>(spouses);
            this.weights=weights==null?null:new Dictionary<string,int>(weights);WeightCapacityKg=weightCapacityKg;
            if(this.weights!=null)
            {
                if(weightCapacityKg<=0)throw new ArgumentException("Weight capacity must be positive.");
                foreach(string id in roles.Keys)if(!this.weights.ContainsKey(id)||this.weights[id]<=0)throw new ArgumentException("Passenger weights must be positive and complete.");
            }
            foreach(var pair in roles)
            {
                if(string.IsNullOrWhiteSpace(pair.Key)) throw new ArgumentException("Passenger IDs cannot be empty.");
                banks.Add(pair.Key,RiverBank.Left);
            }
            Potion=potionRule==null?null:new PotionCargo(potionRule);
            Reset();
        }
        public RiverBank BankOf(string id)=>banks[id];
        public bool IsAboard(string id)=>aboard.Contains(id);
        public bool Toggle(string id)
        {
            if(IsFixedRower(id))return false;
            if(Phase!=PuzzlePhase.Ready||id==null||!banks.ContainsKey(id)) return false;
            if(aboard.Remove(id)) { if(Potion?.Selected==id)Potion.ClearSelection();OrderTieredRower(); return true; }
            if(banks[id]!=BoatBank||aboard.Count>=Capacity||WouldExceedWeight(id)) return false;
            if(Ward!=null){var proposed=new List<string>(aboard){id};if(Ward.CrewRestriction(proposed)!=null)return false;}
            aboard.Add(id);
            if(aboard.Count>1&&!CanRow(aboard[0])&&CanRow(id)){aboard.Remove(id);aboard.Insert(0,id);}
            if(Isotope!=null&&aboard.Contains(Isotope.Rule.assistantId)){aboard.Remove(Isotope.Rule.assistantId);aboard.Insert(0,Isotope.Rule.assistantId);}
            OrderTieredRower();return true;
        }
        private void PushSnapshot(){history.Push(new Snapshot{banks=new Dictionary<string,RiverBank>(banks),storm=Storm?.Copy(),boat=BoatBank,crossings=Crossings,credits=CreditsUsed,fuel=Fuel?.Copy(),lantern=SharkLantern?.Copy(),potion=Potion?.Snapshot(),isotope=Isotope?.Copy(),shifting=ShiftingRaft?.Copy(),tiered=Tiered?.Copy()});}
        public bool BeginTrip()
        {
            if(!CanGo) return false;
            PushSnapshot();Fuel?.Depart();
            Potion?.Drain();
            departureFailure=supervision!=null&&supervision.checkBoat&&!supervision.IsSafe(aboard)?"Boat: "+SupervisionFailure:UnsafeBank(RiverBank.Left,true)??UnsafeBank(RiverBank.Right,true);
            Phase=PuzzlePhase.Travelling; return true;
        }
        public bool FinishTrip()
        {
            if(Phase!=PuzzlePhase.Travelling||(Storm!=null&&Storm.Pending)) return false;
            if(Guards!=null){Guards.Observe();if(!Guards.SelectedIsSafe){aboard.Clear();KeepRower();Crossings++;FailureReason="That lever sank the boat. The other lever is safe.";Phase=PuzzlePhase.Failed;return true;}}
            if(Amnesiacs!=null&&!Amnesiacs.Attempt(aboard)){history.Pop();aboard.Clear();FailureReason=Amnesiacs.Mistakes>2?"The third drift ended the attempt. Restart and use each clue.":null;Phase=FailureReason==null?PuzzlePhase.Ready:PuzzlePhase.Failed;return true;}
            if(Magnetic)CreditsUsed+=SelectedCreditCost;
            BoatBank=BoatBank==RiverBank.Left?RiverBank.Right:RiverBank.Left;
            foreach(string id in aboard) banks[id]=BoatBank;
            string radiation=null;if(Isotope!=null){var humans=new List<string>();foreach(var p in roles)if(p.Value!=FerryRole.Cargo)humans.Add(p.Key);radiation=Isotope.Arrive(BankOf,aboard,humans);}
            Tiered?.Arrive(aboard);ShiftingRaft?.Arrive(BoatBank,aboard);
            SharkLantern?.Arrive(BoatBank,aboard.Count);
            aboard.Clear(); Crossings++;
            FailureReason=radiation??departureFailure??UnsafeBank(RiverBank.Left,false)??UnsafeBank(RiverBank.Right,false);
            if(FailureReason==null&&Potion!=null&&Potion.Total<Potion.Rule.requiredPower)FailureReason="Too much potion power was lost. At least "+Potion.Rule.requiredPower+" full containers are needed.";
            Potion?.ClearSelection();
            TimerExpired=FailureReason==null&&DeliveredCount<PassengerCount&&MaxTrips>0&&Crossings>=MaxTrips;
            if(TimerExpired)FailureReason=string.IsNullOrEmpty(tripLimitFailure)?"The boat self-destructed after "+MaxTrips+" trips. The mission is incomplete.":tripLimitFailure;
            if(Magnetic&&(CreditsUsed>7||CreditsUsed==7&&DeliveredCount<PassengerCount))FailureReason="No trip credits remain. Everyone must arrive within 7 credits.";
            Phase=FailureReason!=null?PuzzlePhase.Failed:DeliveredCount==PassengerCount?PuzzlePhase.Completed:PuzzlePhase.Ready;
            if(FailureReason==null&&Storm!=null&&Storm.Prepare(ShiftingGoalState.Mask(this)))Phase=PuzzlePhase.Travelling;
            KeepRower();
            return true;
        }
        public bool ResolveStorm()
        {
            if(Storm==null||!Storm.Pending||Phase!=PuzzlePhase.Travelling)return false;
            foreach(string id in ShiftingGoalState.Ids)if(Storm.Returns(id))banks[id]=RiverBank.Left;
            Storm.Resolve();Phase=PuzzlePhase.Ready;return true;
        }
        private string SupervisionFailure=>string.IsNullOrEmpty(supervision.failureExplanation)?"A needs the Adult when other children are present.":supervision.failureExplanation;
        private string UnsafeBank(RiverBank bank,bool excludeAboard)
        {
            if(CommandSupervision!=null){var present=new List<string>();foreach(var p in banks)if(p.Value==bank&&(!excludeAboard||!aboard.Contains(p.Key)))present.Add(p.Key);var failure=CommandSupervision.Failure(present);if(failure!=null)return (bank==RiverBank.Left?"Left":"Right")+" bank: "+failure;}
            if(Court!=null){var present=new List<string>();foreach(var p in banks)if(p.Value==bank&&(!excludeAboard||!aboard.Contains(p.Key)))present.Add(p.Key);var failure=Court.Failure(present,false);if(failure!=null)return (bank==RiverBank.Left?"Left":"Right")+" bank: "+failure;}
            if(HungryCrew!=null){var present=new List<string>();foreach(var p in banks)if(p.Value==bank&&(!excludeAboard||!aboard.Contains(p.Key)))present.Add(p.Key);var failure=HungryCrew.Failure(present);return failure==null?null:(bank==RiverBank.Left?"Left":"Right")+" bank: "+failure;}
            if(Isotope!=null)return null;
            if(Feud!=null){var present=new List<string>();foreach(var p in banks)if(p.Value==bank&&(!excludeAboard||!aboard.Contains(p.Key)))present.Add(p.Key);var failure=Feud.Failure(present);return failure==null?null:(bank==RiverBank.Left?"Left":"Right")+" bank: "+failure;}
            if(Ward!=null){var present=new List<string>();foreach(var p in banks)if(p.Value==bank&&(!excludeAboard||!aboard.Contains(p.Key)))present.Add(p.Key);var failure=Ward.Failure(present);if(failure!=null)return (bank==RiverBank.Left?"Left":"Right")+" bank: "+failure;}

            if(unattendedRules!=null&&unattendedRules.Length>0){var present=new HashSet<string>();foreach(var p in banks)if(p.Value==bank&&(!excludeAboard||!aboard.Contains(p.Key)))present.Add(p.Key);if(present.Contains(fixedRowerId))return null;foreach(var rule in unattendedRules)if(present.Contains(rule.predator)&&present.Contains(rule.prey))return (bank==RiverBank.Left?"Left":"Right")+" bank: "+rule.explanation;return null;}
            if(supervision!=null)
            {
                var present=new List<string>();foreach(var pair in banks)if(pair.Value==bank&&(!excludeAboard||!aboard.Contains(pair.Key)))present.Add(pair.Key);
                return supervision.IsSafe(present)?null:(bank==RiverBank.Left?"Left":"Right")+" bank: "+SupervisionFailure;
            }
            if(guardedCargoRules!=null&&guardedCargoRules.Length>0)
            {
                var occupants=new List<string>();foreach(var pair in banks)if(pair.Value==bank&&(!excludeAboard||!aboard.Contains(pair.Key)))occupants.Add(pair.Key);
                var theft=GuardedCargoRule.Failure(guardedCargoRules,occupants);
                if(theft!=null)return (bank==RiverBank.Left?"Left":"Right")+" bank: "+theft;
            }
            if(noBankRestrictions)return null;
            if(spouses!=null)
            {
                var present=new HashSet<string>();
                foreach(var pair in banks) if(pair.Value==bank&&(!excludeAboard||!aboard.Contains(pair.Key))) present.Add(pair.Key);
                foreach(string wife in present)
                {
                    if(!IsProtectedRole(roles[wife])||present.Contains(spouses[wife])) continue;
                    foreach(string other in present) if(IsSupervisorRole(roles[other]))
                        return (bank==RiverBank.Left?"Left":"Right")+" bank: "+wife+" is with "+other+(roles[wife]==FerryRole.Squire?" while his Knight ":" while her husband ")+spouses[wife]+" is absent.";
                }
                return null;
            }
            if(weights!=null)return null;
            int missionaries=0,cannibals=0;
            foreach(var pair in banks)
            {
                if(pair.Value!=bank||(excludeAboard&&aboard.Contains(pair.Key))) continue;
                if(roles[pair.Key]==FerryRole.Missionary) missionaries++; else if(roles[pair.Key]!=FerryRole.Cargo)cannibals++;
            }
            return missionaries>0&&cannibals>missionaries?
                (bank==RiverBank.Left?"Left":"Right")+" bank: "+(string.IsNullOrEmpty(outnumberingFailure)?cannibals+" cannibals outnumber "+missionaries+" missionaries.":outnumberingFailure):null;
        }
        public bool Undo()
        {
            if(!CanUndo) return false;
            Guards?.ClearSelection();
            var previous=history.Pop(); foreach(var pair in previous.banks) banks[pair.Key]=pair.Value;
            if(Storm!=null)Storm=previous.storm.Copy();if(Potion!=null)Potion.Restore(previous.potion);if(Isotope!=null)Isotope=previous.isotope.Copy();if(ShiftingRaft!=null)ShiftingRaft=previous.shifting.Copy();if(Tiered!=null)Tiered=previous.tiered.Copy();
            if(Fuel!=null)Fuel=previous.fuel.Copy();BoatBank=previous.boat; Crossings=previous.crossings;CreditsUsed=previous.credits;if(SharkLantern!=null)SharkLantern=previous.lantern.Copy(); aboard.Clear(); Phase=PuzzlePhase.Ready; FailureReason=departureFailure=null;TimerExpired=false;KeepRower(); return true;
        }
        public void Reset()
        {
            foreach(string id in new List<string>(banks.Keys)) banks[id]=RiverBank.Left;
            if(Guards!=null)Guards=new LyingGuardsState(UnityEngine.Random.Range(0,4));
            if(Storm!=null)Storm=new ShiftingGoalState(Storm.Seed);
            if(Fuel!=null)Fuel=new FuelState();
            if(SharkLantern!=null)SharkLantern=new SharkLanternState();
            if(Amnesiacs!=null)Amnesiacs=new AmnesiacState();
            if(Tiered!=null)Tiered=new TieredRowingState(Tiered.Rule);
            if(ShiftingRaft!=null)ShiftingRaft=new ShiftingRaftState();
            Potion?.Reset();if(Isotope!=null)Isotope=new IsotopeState(Isotope.Rule);
            BoatBank=RiverBank.Left; Crossings=0;CreditsUsed=0; Phase=PuzzlePhase.Ready; aboard.Clear(); history.Clear(); FailureReason=departureFailure=null;TimerExpired=false;KeepRower();
        }
    }
}

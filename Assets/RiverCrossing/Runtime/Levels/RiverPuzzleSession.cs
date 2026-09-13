using System;
using System.Collections.Generic;

namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class UnattendedRule
    {
        public string predator, prey, explanation;
    }
    public enum PuzzlePhase { Ready, Travelling, Failed, Completed }

    /// <summary>Reusable, engine-independent one-item ferry puzzle with configurable unsafe pairs and undo.</summary>
    public sealed class RiverPuzzleSession
    {
        private readonly Dictionary<string,RiverBank> banks=new Dictionary<string,RiverBank>();
        private readonly List<UnattendedRule> rules;
        private readonly Stack<Snapshot> history=new Stack<Snapshot>();
        public PuzzlePhase Phase { get; private set; }
        public RiverBank FarmerBank { get; private set; }
        public string SelectedItem { get; private set; }
        public string TravellingItem { get; private set; }
        public string FailureReason { get; private set; }
        public int Crossings { get; private set; }
        public int CargoCapacity => 1;
        public int PassengerCount => banks.Count;
        public int DeliveredCount
        {
            get { int count=0; foreach(var bank in banks.Values) if(bank==RiverBank.Right) count++; return count; }
        }
        public bool CanUndo => history.Count>0&&(Phase==PuzzlePhase.Ready||Phase==PuzzlePhase.Failed);
        private string departureViolation;
        private sealed class Snapshot
        {
            public RiverBank farmer;
            public Dictionary<string,RiverBank> banks;
            public int crossings;
        }
        public RiverPuzzleSession(IEnumerable<string> ids,IEnumerable<UnattendedRule> unsafePairs)
        {
            foreach(string id in ids)
            {
                if(string.IsNullOrWhiteSpace(id)||banks.ContainsKey(id)) throw new ArgumentException("Passenger IDs must be unique and nonempty.");
                banks.Add(id,RiverBank.Left);
            }
            if(banks.Count==0) throw new ArgumentException("A puzzle needs passengers.");
            rules=new List<UnattendedRule>(unsafePairs);
            foreach(var rule in rules)
                if(!banks.ContainsKey(rule.predator)||!banks.ContainsKey(rule.prey)||rule.predator==rule.prey)
                    throw new ArgumentException("Each unsafe pair must reference two known passengers.");
            Reset();
        }
        public RiverBank BankOf(string id) => banks[id];
        public bool CanSelect(string id) => Phase==PuzzlePhase.Ready&&banks.TryGetValue(id,out var bank)&&bank==FarmerBank;
        public bool Select(string id)
        {
            if(Phase!=PuzzlePhase.Ready) return false;
            if(id!=null&&!CanSelect(id)) return false;
            // One selection replaces the previous one; the farmer never uses the item slot.
            SelectedItem=id; return true;
        }
        public bool BeginTrip()
        {
            if(Phase!=PuzzlePhase.Ready) return false;
            if(SelectedItem!=null&&!CanSelect(SelectedItem)) return false;
            history.Push(new Snapshot { farmer=FarmerBank,banks=new Dictionary<string,RiverBank>(banks),crossings=Crossings });
            TravellingItem=SelectedItem;
            // Both banks are unattended while the farmer is on the water. Cargo is excluded from the banks.
            departureViolation=FindUnsafePair(RiverBank.Left,TravellingItem)??FindUnsafePair(RiverBank.Right,TravellingItem);
            Phase=PuzzlePhase.Travelling; return true;
        }
        private string FindUnsafePair(RiverBank bank,string excluded)
        {
            foreach(var rule in rules)
                if(rule.predator!=excluded&&rule.prey!=excluded&&banks[rule.predator]==bank&&banks[rule.prey]==bank)
                    return rule.explanation+" ("+(bank==RiverBank.Left?"Left":"Right")+" bank)";
            return null;
        }
        public bool FinishTrip()
        {
            if(Phase!=PuzzlePhase.Travelling) return false;
            FarmerBank=FarmerBank==RiverBank.Left?RiverBank.Right:RiverBank.Left;
            if(TravellingItem!=null) banks[TravellingItem]=FarmerBank;
            Crossings++; SelectedItem=null; TravellingItem=null; FailureReason=departureViolation;
            Phase=FailureReason!=null?PuzzlePhase.Failed:
                FarmerBank==RiverBank.Right&&DeliveredCount==banks.Count?PuzzlePhase.Completed:PuzzlePhase.Ready;
            return true;
        }
        public bool Undo()
        {
            if(!CanUndo) return false;
            var prior=history.Pop(); FarmerBank=prior.farmer; Crossings=prior.crossings;
            foreach(var pair in prior.banks) banks[pair.Key]=pair.Value;
            SelectedItem=TravellingItem=FailureReason=departureViolation=null; Phase=PuzzlePhase.Ready; return true;
        }
        public void Reset()
        {
            foreach(string id in new List<string>(banks.Keys)) banks[id]=RiverBank.Left;
            FarmerBank=RiverBank.Left; Phase=PuzzlePhase.Ready; Crossings=0;
            SelectedItem=TravellingItem=FailureReason=departureViolation=null; history.Clear();
        }
    }
}

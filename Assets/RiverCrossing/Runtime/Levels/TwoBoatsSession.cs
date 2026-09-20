using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class TwoBoatsSession
    {
        private readonly TwoBoatsDefinition rules;
        private int peopleMask,boatsMask;
        private readonly List<int> aboard=new List<int>();
        private readonly Stack<(int people,int boats,int selected,int crossings)> history=new Stack<(int,int,int,int)>();
        public TwoBoatsSession(TwoBoatsDefinition definition){rules=definition;}
        public int Selected {get;private set;}
        public int Crossings {get;private set;}
        public PuzzlePhase Phase {get;private set;}=PuzzlePhase.Ready;
        public IReadOnlyList<int> Aboard=>aboard;
        public int Location(int person)=>(peopleMask>>person)&1;
        public int BoatLocation(int boat)=>(boatsMask>>boat)&1;
        public int Delivered=>BridgeSession.Count(peopleMask);
        public int BoatsDelivered=>BridgeSession.Count(boatsMask);
        public int Weight {get{int weight=0;foreach(int i in aboard)weight+=rules.weights[i];return weight;}}
        public bool CanGo=>Phase==PuzzlePhase.Ready&&Legal(peopleMask,boatsMask,Selected,CrewMask());
        public bool CanUndo=>Phase==PuzzlePhase.Ready&&history.Count>0;
        private int CrewMask(){int mask=0;foreach(int i in aboard)mask|=1<<i;return mask;}
        public static string BoatName(int boat)=>boat==0?"large boat":"small boat";
        public bool SelectBoat(int boat){if(Phase!=PuzzlePhase.Ready||aboard.Count>0||boat<0||boat>1)return false;Selected=boat;return true;}
        public bool Toggle(int person)
        {
            if(Phase!=PuzzlePhase.Ready||person<0||person>=rules.weights.Length)return false;
            if(aboard.Remove(person)){OrderRower();return true;}
            if(Location(person)!=BoatLocation(Selected)||aboard.Count>=rules.capacities[Selected]||Weight+rules.weights[person]>rules.weightLimits[Selected])return false;
            aboard.Add(person);OrderRower();return true;
        }
        private void OrderRower(){int index=aboard.FindIndex(i=>(rules.rowerMasks[Selected]&(1<<i))!=0);if(index>0){int rower=aboard[index];aboard.RemoveAt(index);aboard.Insert(0,rower);}}
        public bool BeginTrip(){if(!CanGo)return false;history.Push((peopleMask,boatsMask,Selected,Crossings));Phase=PuzzlePhase.Travelling;return true;}
        public bool FinishTrip(){if(Phase!=PuzzlePhase.Travelling)return false;peopleMask^=CrewMask();boatsMask^=1<<Selected;aboard.Clear();Crossings++;Phase=peopleMask==(1<<rules.weights.Length)-1&&boatsMask==3?PuzzlePhase.Completed:PuzzlePhase.Ready;return true;}
        public bool Undo(){if(!CanUndo)return false;var s=history.Pop();peopleMask=s.people;boatsMask=s.boats;Selected=s.selected;Crossings=s.crossings;aboard.Clear();return true;}
        public void Reset(){peopleMask=boatsMask=Selected=Crossings=0;aboard.Clear();history.Clear();Phase=PuzzlePhase.Ready;}
        // The same transition validator drives gameplay and the shortest-path search.
        private bool Legal(int people,int boats,int boat,int crew)
        {
            if(crew==0||BridgeSession.Count(crew)>rules.capacities[boat]||(crew&rules.rowerMasks[boat])==0)return false;
            int weight=0,side=(boats>>boat)&1;
            for(int i=0;i<rules.weights.Length;i++)if((crew&(1<<i))!=0){if(((people>>i)&1)!=side)return false;weight+=rules.weights[i];}
            return weight<=rules.weightLimits[boat];
        }
        private sealed class Node {public int people,boats,depth,firstBoat,firstCrew;}
        public CrossingHints.Advice Hint()
        {
            var queue=new Queue<Node>();var seen=new HashSet<int>();int all=(1<<rules.weights.Length)-1;
            queue.Enqueue(new Node{people=peopleMask,boats=boatsMask});seen.Add(peopleMask*4+boatsMask);
            while(queue.Count>0)
            {
                var n=queue.Dequeue();
                if(n.people==all&&n.boats==3)
                {
                    var crew=new List<string>();for(int i=0;i<rules.weights.Length;i++)if((n.firstCrew&(1<<i))!=0)crew.Add(((char)('A'+i)).ToString());
                    string side=BoatLocation(n.firstBoat)==0?"right":"left";
                    return new CrossingHints.Advice{remaining=n.depth,boatIndex=n.firstBoat,crew=crew.ToArray(),move=n.depth==0?"Everyone and both boats have arrived.":"Unload any current passengers, select the "+BoatName(n.firstBoat)+", and board "+string.Join(" + ",crew)+" only. Press GO to travel "+side+".",nudge="Track both boats. B can operate either one."};
                }
                for(int boat=0;boat<2;boat++)for(int crew=1;crew<=all;crew++)
                {
                    if(!Legal(n.people,n.boats,boat,crew))continue;int people=n.people^crew,boats=n.boats^(1<<boat);if(!seen.Add(people*4+boats))continue;
                    queue.Enqueue(new Node{people=people,boats=boats,depth=n.depth+1,firstBoat=n.depth==0?boat:n.firstBoat,firstCrew=n.depth==0?crew:n.firstCrew});
                }
            }
            return new CrossingHints.Advice{remaining=-1,move="No route remains. Undo a crossing or restart."};
        }
    }
}

using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class IslandSession
    {
        public const int Count=5;
        private int[] positions=new int[Count];
        private readonly List<int> aboard=new List<int>();
        private readonly Stack<(int[],int,int)> history=new Stack<(int[],int,int)>();
        public int Boat { get; private set; }
        public int Destination { get; private set; }=1;
        public int Crossings { get; private set; }
        public PuzzlePhase Phase { get; private set; }=PuzzlePhase.Ready;
        public IReadOnlyList<int> Aboard=>aboard;
        public int Location(int person)=>positions[person];
        public int Delivered { get {int n=0;foreach(int p in positions)if(p==2)n++;return n;} }
        public bool CanGo=>Phase==PuzzlePhase.Ready&&aboard.Count>0&&Adjacent(Boat,Destination);
        public bool CanUndo=>Phase==PuzzlePhase.Ready&&history.Count>0;
        public static bool Adjacent(int a,int b)=>b>=0&&b<=2&&Math.Abs(a-b)==1;
        public static string Name(int stop)=>stop==0?"Bank A":stop==1?"Island":"Bank B";
        public bool SelectDestination(int stop){if(Phase!=PuzzlePhase.Ready||!Adjacent(Boat,stop))return false;Destination=stop;return true;}
        public bool Toggle(int person)
        {
            if(Phase!=PuzzlePhase.Ready||person<0||person>=Count)return false;
            if(aboard.Remove(person))return true;
            if(positions[person]!=Boat||aboard.Count==2)return false;
            aboard.Add(person);return true;
        }
        public bool BeginTrip(){if(!CanGo)return false;history.Push(((int[])positions.Clone(),Boat,Crossings));Phase=PuzzlePhase.Travelling;return true;}
        public bool FinishTrip(){if(Phase!=PuzzlePhase.Travelling)return false;Boat=Destination;foreach(int i in aboard)positions[i]=Boat;aboard.Clear();Crossings++;Phase=Delivered==Count?PuzzlePhase.Completed:PuzzlePhase.Ready;Destination=Boat==1?-1:1;return true;}
        public bool Undo(){if(!CanUndo)return false;var s=history.Pop();positions=s.Item1;Boat=s.Item2;Crossings=s.Item3;aboard.Clear();Destination=Boat==1?-1:1;return true;}
        public void Reset(){positions=new int[Count];aboard.Clear();history.Clear();Boat=Crossings=0;Destination=1;Phase=PuzzlePhase.Ready;}
        private sealed class Node { public int[] positions;public int boat,depth,firstCrew,firstDestination; }
        public CrossingHints.Advice Hint()
        {
            var queue=new Queue<Node>();var seen=new HashSet<int>();queue.Enqueue(new Node{positions=(int[])positions.Clone(),boat=Boat});
            while(queue.Count>0)
            {
                var n=queue.Dequeue();int key=n.boat,delivered=0;foreach(int p in n.positions){key=key*3+p;if(p==2)delivered++;}
                if(!seen.Add(key))continue;
                if(delivered==Count)
                {
                    var crew=new List<string>();for(int i=0;i<Count;i++)if((n.firstCrew&(1<<i))!=0)crew.Add(((char)('A'+i)).ToString());
                    return new CrossingHints.Advice{remaining=n.depth,crew=crew.ToArray(),destination=n.firstDestination,nudge="Use the island as a staging point.",move=n.depth==0?"Everyone has arrived.":"Board "+string.Join(" + ",crew)+" only. Select "+Name(n.firstDestination)+", then press GO."};
                }
                for(int crew=1;crew<1<<Count;crew++)
                {
                    int count=0;bool present=true;for(int i=0;i<Count;i++)if((crew&(1<<i))!=0){count++;if(n.positions[i]!=n.boat)present=false;}
                    if(!present||count>2)continue;
                    for(int dest=0;dest<3;dest++)
                    {
                        if(!Adjacent(n.boat,dest))continue;
                        var next=(int[])n.positions.Clone();for(int i=0;i<Count;i++)if((crew&(1<<i))!=0)next[i]=dest;
                        queue.Enqueue(new Node{positions=next,boat=dest,depth=n.depth+1,firstCrew=n.depth==0?crew:n.firstCrew,firstDestination=n.depth==0?dest:n.firstDestination});
                    }
                }
            }
            return new CrossingHints.Advice{move="Unload and check the selected destination."};
        }
    }
}

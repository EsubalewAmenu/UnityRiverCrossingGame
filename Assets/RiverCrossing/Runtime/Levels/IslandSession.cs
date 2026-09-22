using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class IslandSession
    {
        public const int Count=5;
        public bool Relay {get;}
        public int PersonCount=>Relay?4:Count;
        public int End=>Relay?3:2;
        public int Rower {get;private set;}=-1;
        public int ChargesA {get;private set;}=8;
        public int ChargesB {get;private set;}=8;
        public IslandSession(bool relay=false){Relay=relay;positions=new int[PersonCount];}
        private int[] positions;
        private readonly List<int> aboard=new List<int>();
        private readonly Stack<(int[],int,int,int,int)> history=new Stack<(int[],int,int,int,int)>();
        public int Boat { get; private set; }
        public int Destination { get; private set; }=1;
        public int Crossings { get; private set; }
        public PuzzlePhase Phase { get; private set; }=PuzzlePhase.Ready;
        public IReadOnlyList<int> Aboard=>aboard;
        public int Location(int person)=>positions[person];
        public int Delivered { get {int n=0;foreach(int p in positions)if(p==End)n++;return n;} }
        public bool CanGo=>Phase==PuzzlePhase.Ready&&aboard.Count>0&&IsAdjacent(Boat,Destination)&&(!Relay||ValidRelay(positions,aboard,Destination,Rower,ChargesA,ChargesB));
        public bool CanUndo=>Phase==PuzzlePhase.Ready&&history.Count>0;
        public static bool Adjacent(int a,int b)=>b>=0&&b<=2&&Math.Abs(a-b)==1;
        public static string Name(int stop)=>stop==0?"Bank A":stop==1?"Island":"Bank B";
        public bool IsAdjacent(int a,int b)=>b>=0&&b<=End&&Math.Abs(a-b)==1;
        public string StopName(int stop)=>Relay?(stop==0?"Start":stop==1?"Island A":stop==2?"Island B":"End"):Name(stop);
        private int DefaultDestination=>Boat==0?1:Boat==End?End-1:-1;
        static bool ValidRelay(int[] p,IReadOnlyList<int> crew,int dest,int rower,int a,int b)
        {
            bool rows=false;foreach(int i in crew)if(i==rower)rows=true;
            if(!rows||rower<0||rower>1||(rower==0?a:b)<=0)return false;
            int occupants=crew.Count;foreach(int loc in p)if(loc==dest)occupants++;
            return dest==0||dest==3||occupants<=2;
        }
        public bool SelectRower(int person){if(!Relay||Phase!=PuzzlePhase.Ready||person<0||person>1||!aboard.Contains(person))return false;Rower=person;aboard.Remove(person);aboard.Insert(0,person);return true;}
        public bool SelectDestination(int stop){if(Phase!=PuzzlePhase.Ready||!IsAdjacent(Boat,stop))return false;Destination=stop;return true;}
        public bool Toggle(int person)
        {
            if(Phase!=PuzzlePhase.Ready||person<0||person>=PersonCount)return false;
            if(aboard.Remove(person)){if(Rower==person)Rower=-1;AutoRower();return true;}
            if(positions[person]!=Boat||aboard.Count==2)return false;
            aboard.Add(person);AutoRower();return true;
        }
        private void AutoRower(){if(Relay&&Rower<0)foreach(int i in aboard.ToArray())if(i<2){SelectRower(i);break;}}
        public bool BeginTrip(){if(!CanGo)return false;history.Push(((int[])positions.Clone(),Boat,Crossings,ChargesA,ChargesB));Phase=PuzzlePhase.Travelling;return true;}
        public bool FinishTrip(){if(Phase!=PuzzlePhase.Travelling)return false;if(Relay){if(Rower==0)ChargesA--;else ChargesB--;}Boat=Destination;foreach(int i in aboard)positions[i]=Boat;aboard.Clear();Rower=-1;Crossings++;Phase=Delivered==PersonCount?PuzzlePhase.Completed:PuzzlePhase.Ready;Destination=DefaultDestination;return true;}
        public bool Undo(){if(!CanUndo)return false;var s=history.Pop();positions=s.Item1;Boat=s.Item2;Crossings=s.Item3;ChargesA=s.Item4;ChargesB=s.Item5;Rower=-1;aboard.Clear();Destination=DefaultDestination;return true;}
        public void Reset(){positions=new int[PersonCount];ChargesA=ChargesB=8;Rower=-1;aboard.Clear();history.Clear();Boat=Crossings=0;Destination=1;Phase=PuzzlePhase.Ready;}
        private sealed class Node { public int[] positions;public int boat,depth,firstCrew,firstDestination,firstRower,a=8,b=8; }
        public CrossingHints.Advice Hint()
        {
            var queue=new Queue<Node>();var seen=new HashSet<long>();queue.Enqueue(new Node{positions=(int[])positions.Clone(),boat=Boat,a=ChargesA,b=ChargesB});
            while(queue.Count>0)
            {
                var n=queue.Dequeue();long key=n.boat;int delivered=0;foreach(int p in n.positions){key=key*(End+1)+p;if(p==End)delivered++;}
                key=(key*9+n.a)*9+n.b;
                if(!seen.Add(key))continue;
                if(delivered==PersonCount)
                {
                    var crew=new List<string>();for(int i=0;i<PersonCount;i++)if((n.firstCrew&(1<<i))!=0)crew.Add(((char)('A'+i)).ToString());
                    return new CrossingHints.Advice{remaining=n.depth,crew=crew.ToArray(),destination=n.firstDestination,rower=n.firstRower,nudge="Use the island as a staging point.",move=n.depth==0?"Everyone has arrived.":"Board "+string.Join(" + ",crew)+" only. Select "+StopName(n.firstDestination)+(Relay?"; ROW "+(char)('A'+n.firstRower):"")+", then press GO."};
                }
                for(int crew=1;crew<1<<PersonCount;crew++)
                {
                    int count=0;bool present=true;for(int i=0;i<PersonCount;i++)if((crew&(1<<i))!=0){count++;if(n.positions[i]!=n.boat)present=false;}
                    if(!present||count>2)continue;
                    for(int dest=0;dest<=End;dest++)
                    {
                        if(!IsAdjacent(n.boat,dest))continue;
                        var next=(int[])n.positions.Clone();for(int i=0;i<PersonCount;i++)if((crew&(1<<i))!=0)next[i]=dest;
                        for(int r=0;r<(Relay?2:1);r++){
                        var selected=new List<int>();for(int i=0;i<PersonCount;i++)if((crew&(1<<i))!=0)selected.Add(i);
                        if(Relay&&!ValidRelay(n.positions,selected,dest,r,n.a,n.b))continue;
                        queue.Enqueue(new Node{a=n.a-(Relay&&r==0?1:0),b=n.b-(Relay&&r==1?1:0),firstRower=n.depth==0?r:n.firstRower,positions=next,boat=dest,depth=n.depth+1,firstCrew=n.depth==0?crew:n.firstCrew,firstDestination=n.depth==0?dest:n.firstDestination});}
                    }
                }
            }
            return new CrossingHints.Advice{move="No safe route remains. Undo a crossing or restart to recover rowing charges."};
        }
    }
}

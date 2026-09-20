using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    // Immutable search snapshots include both torch locations and independent batteries.
    public sealed class DualTorchState
    {
        public int Locations { get; private set; } = 2;
        public int First { get; private set; } = 12;
        public int Second { get; private set; } = 19;
        public int Lit { get; private set; }
        public bool CarryBoth { get; private set; }
        public int Bank(int torch) => (Locations >> torch) & 1;
        public int Life(int torch) => torch == 0 ? First : Second;
        public bool Select(int torch, int bank)
        {
            if (torch < 0 || torch > 1 || Bank(torch) != bank || Life(torch) == 0) return false;
            Lit = torch; return true;
        }
        public void ToggleCarry(int bank) { if (Bank(0) == bank && Bank(1) == bank) CarryBoth = !CarryBoth; }
        public void Arrive(int bank, int minutes)
        {
            Locations ^= CarryBoth ? 3 : 1 << Lit;
            if (Lit == 0) First -= minutes; else Second -= minutes;
            CarryBoth = false;
            if (Life(Lit) == 0 && Bank(1-Lit) == bank && Life(1-Lit) > 0) Lit = 1-Lit;
        }
        public DualTorchState Copy() => (DualTorchState)MemberwiseClone();
        public struct Route { public int minutes, crew, lit; public bool both; }
        private sealed class Node
        {
            public int people, side, locations, a, b, cost;
            public Route first;
            public string Key => people+","+side+","+locations+","+a+","+b;
        }
        public Route Plan(int people, int side, int[] times)
        {
            int all=(1<<times.Length)-1;
            var pending=new SortedDictionary<int,Queue<Node>>();
            var distances=new Dictionary<string,int>();
            void Add(Node n) { if(distances.TryGetValue(n.Key,out int prior)&&prior<=n.cost)return;distances[n.Key]=n.cost;if(!pending.TryGetValue(n.cost,out var q))pending[n.cost]=q=new Queue<Node>();q.Enqueue(n); }
            Add(new Node{people=people,side=side,locations=Locations,a=First,b=Second});
            while(pending.Count>0)
            {
                var iterator=pending.GetEnumerator();iterator.MoveNext();var bucket=iterator.Current;var n=bucket.Value.Dequeue();if(bucket.Value.Count==0)pending.Remove(bucket.Key);
                if(distances[n.Key]!=n.cost)continue;
                if(n.people==all&&n.locations==3){var answer=n.first;answer.minutes=n.cost;return answer;}
                int shore=n.side==1?n.people:all^n.people;
                for(int crew=1;crew<=all;crew++)
                {
                    if((crew&shore)!=crew||BridgeSession.Count(crew)>2)continue;
                    int time=BridgeSession.Cost(crew,times);
                    for(int lit=0;lit<2;lit++)
                    {
                        if(((n.locations>>lit)&1)!=n.side||(lit==0?n.a:n.b)<time)continue;
                        for(int both=0;both<2;both++)
                        {
                            if(both==1&&((n.locations>>(1-lit))&1)!=n.side)continue;
                            Add(new Node{people=n.people^crew,side=1-n.side,locations=n.locations^(both==1?3:1<<lit),a=n.a-(lit==0?time:0),b=n.b-(lit==1?time:0),cost=n.cost+time,first=n.cost==0?new Route{crew=crew,lit=lit,both=both==1}:n.first});
                        }
                    }
                }
            }
            return new Route{minutes=10000};
        }
    }
}

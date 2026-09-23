using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    /// <summary>One safe storm per attempt. A fixed seed prevents undo from rerolling it.</summary>
    public sealed class ShiftingGoalState
    {
        public const int All=255;
        public static readonly string[] Ids={"M1","M2","M3","M4","C1","C2","C3","C4"};
        public int Seed {get;}
        public bool Used {get;private set;}
        public bool Pending {get;private set;}
        public int ReturnedMask {get;private set;}
        public ShiftingGoalState(int seed){Seed=seed;}
        public ShiftingGoalState Copy()=>new ShiftingGoalState(Seed){Used=Used,Pending=Pending,ReturnedMask=ReturnedMask};
        public static int Count(int mask){int n=0;for(;mask!=0;mask>>=1)n+=mask&1;return n;}
        public static bool Safe(int mask){int m=Count(mask&15),c=Count(mask&240);return m==0||m>=c;}
        public static List<int> SafePairs(int right)
        {
            var pairs=new List<int>();
            for(int pair=1;pair<=All;pair++)if(Count(pair)==2&&(pair&right)==pair&&Safe(right^pair)&&Safe(All^(right^pair)))pairs.Add(pair);
            return pairs;
        }
        public int PairFor(int right)
        {
            var pairs=SafePairs(right);
            if(pairs.Count==0)throw new InvalidOperationException("No safe storm pair at this landing.");
            // Stable per landing and attempt; hints use the same result without consuming randomness.
            uint hash=unchecked((uint)Seed^(uint)right*2654435761u);hash^=hash>>16;hash*=2246822519u;hash^=hash>>13;
            return pairs[(int)(hash%(uint)pairs.Count)];
        }
        public bool Prepare(int right)
        {
            if(Used||Pending||Count(right)<4)return false;
            ReturnedMask=PairFor(right);Pending=true;return true;
        }
        public void Resolve(){if(!Pending)return;Pending=false;Used=true;}
        public bool Returns(string id){int i=Array.IndexOf(Ids,id);return i>=0&&(ReturnedMask&(1<<i))!=0;}
        public string PairNames=>string.Join(" + ",Names(ReturnedMask));
        static string[] Names(int mask){var names=new List<string>();for(int i=0;i<8;i++)if((mask&(1<<i))!=0)names.Add(Ids[i]);return names.ToArray();}
        public static int Mask(PopulationCrossingSession session){int mask=0;for(int i=0;i<8;i++)if(session.BankOf(Ids[i])==RiverBank.Right)mask|=1<<i;return mask;}
        public static IEnumerable<(int mask,int bank,int crew)> Moves(int mask,int bank)
        {
            int shore=bank==1?mask:All^mask;
            for(int crew=1;crew<=All;crew++)
            {
                if((crew&shore)!=crew||Count(crew)>3||!Safe(mask&~crew)||!Safe((All^mask)&~crew))continue;
                int next=mask^crew;
                if(Safe(next)&&Safe(All^next))yield return (next,1-bank,crew);
            }
        }
        private sealed class Node {public int mask,bank,depth,first;public bool used;}
        public CrossingHints.Advice Hint(PopulationCrossingSession session)=>Solve(Mask(session),(int)session.BoatBank,Used);
        public CrossingHints.Advice Solve(int mask,int bank,bool used)
        {
            var queue=new Queue<Node>();var seen=new HashSet<int>();queue.Enqueue(new Node{mask=mask,bank=bank,used=used});
            while(queue.Count>0)
            {
                var n=queue.Dequeue();if(!seen.Add(n.mask|(n.bank<<8)|(n.used?512:0)))continue;
                if(n.mask==All&&n.used)return new CrossingHints.Advice{remaining=n.depth,crew=Names(n.first),nudge=used?"The storm has passed. Balance both banks.":"Prepare for one storm when at least four people reach the far bank.",move=n.depth==0?"Everyone is safely across.":"Board "+string.Join(" + ",Names(n.first))+" only, then GO to the "+(bank==0?"right":"left")+" bank."};
                foreach(var step in Moves(n.mask,n.bank))
                {
                    int next=step.mask;bool done=n.used;
                    if(!done&&Count(next)>=4){next^=PairFor(next);done=true;}
                    queue.Enqueue(new Node{mask=next,bank=step.bank,used=done,depth=n.depth+1,first=n.depth==0?step.crew:n.first});
                }
            }
            return new CrossingHints.Advice{move="No safe continuation. Undo the last crossing.",remaining=-1};
        }
    }
}

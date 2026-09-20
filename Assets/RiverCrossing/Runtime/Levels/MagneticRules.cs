using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public static class MagneticRules
    {
        public static readonly string[] Ids={"P1","P2","N1","N2"};
        public static string Restriction(RiverBank bank,IReadOnlyList<string> crew)
        {
            if(crew.Count==0)return "Board a Positive and a Negative passenger.";
            if(crew.Count==1)return bank==RiverBank.Right?null:"Solo travel is allowed only on returns. Add the opposite polarity.";
            return crew.Count==2&&crew[0][0]!=crew[1][0]?null:"The engine needs one Positive and one Negative.";
        }
        public static int Cost(RiverBank bank,IReadOnlyList<string> crew)=>Restriction(bank,crew)!=null?0:crew.Count==1?2:1;
        private sealed class Node{public int mask,bank,cost,first;}
        public static CrossingHints.Advice Hint(PopulationCrossingSession session)
        {
            int mask=0;for(int i=0;i<4;i++)if(session.BankOf(Ids[i])==RiverBank.Right)mask|=1<<i;
            var queue=new List<Node>{new Node{mask=mask,bank=(int)session.BoatBank}};var best=new Dictionary<int,int>{{mask*2+(int)session.BoatBank,0}};
            while(queue.Count>0)
            {
                queue.Sort((a,b)=>a.cost.CompareTo(b.cost));var n=queue[0];queue.RemoveAt(0);
                if(n.mask==15)
                {
                    var crew=new List<string>();for(int i=0;i<4;i++)if((n.first&(1<<i))!=0)crew.Add(Ids[i]);
                    if(n.cost>session.CreditsRemaining)return new CrossingHints.Advice{remaining=n.cost,move="This position needs "+n.cost+" credits, but only "+session.CreditsRemaining+" remain. Undo or restart."};
                    return new CrossingHints.Advice{remaining=n.cost,crew=crew.ToArray(),move=n.cost==0?"Everyone is across.":"Board "+string.Join(" + ",crew)+" only and press GO to travel "+(session.BoatBank==RiverBank.Left?"right":"left")+". Cost: "+Cost(session.BoatBank,crew)+" credit(s).",nudge="Pair opposite polarities; return with one person."};
                }
                for(int c=1;c<16;c++)
                {
                    var crew=new List<string>();bool present=true;for(int i=0;i<4;i++)if((c&(1<<i))!=0){crew.Add(Ids[i]);if(((n.mask>>i)&1)!=n.bank)present=false;}
                    int cost=Cost((RiverBank)n.bank,crew);if(!present||cost==0)continue;int next=n.mask^c,bank=1-n.bank,total=n.cost+cost,key=next*2+bank;
                    if(best.TryGetValue(key,out int prior)&&prior<=total)continue;best[key]=total;queue.Add(new Node{mask=next,bank=bank,cost=total,first=n.cost==0?c:n.first});
                }
            }
            return new CrossingHints.Advice{remaining=-1,move="Undo a crossing or restart."};
        }
    }
}

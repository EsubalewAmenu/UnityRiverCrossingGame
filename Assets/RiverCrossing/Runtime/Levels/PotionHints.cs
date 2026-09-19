using System;
using System.Collections.Generic;

namespace RiverCrossing.Levels
{
    public static class PotionHints
    {
        private sealed class Node
        {
            public int mask, bank, trips, firstCrew;
            public string firstDrain;
            public double[] power;
        }
        // At the same position, an earlier state with at least as much of every
        // potion can do everything a weaker state can. This also removes loops.
        public static CrossingHints.Advice Solve(PopulationLevelDefinition definition, PopulationCrossingSession session)
        {
            var ids=definition.potionRule.containerIds;
            int all=(1<<ids.Length)-1,mask=0;
            var powers=new double[ids.Length];
            for(int i=0;i<ids.Length;i++){powers[i]=session.Potion.Power(ids[i]);if(session.BankOf(ids[i])==RiverBank.Right)mask|=1<<i;}
            var queue=new Queue<Node>();
            var seen=new Dictionary<int,List<double[]>>();
            queue.Enqueue(new Node{mask=mask,bank=(int)session.BoatBank,power=powers});
            while(queue.Count>0)
            {
                var n=queue.Dequeue();int key=n.mask*2+n.bank;
                if(!seen.TryGetValue(key,out var previous)){previous=new List<double[]>();seen.Add(key,previous);}
                bool dominated=false;
                foreach(var p in previous){bool greater=true;for(int i=0;i<ids.Length;i++)if(p[i]<n.power[i])greater=false;if(greater){dominated=true;break;}}
                if(dominated)continue;previous.Add(n.power);
                if(n.mask==all&&n.bank==1)
                {
                    var crew=new List<string>{definition.fixedRowerId};
                    for(int i=0;i<ids.Length;i++)if((n.firstCrew&(1<<i))!=0)crew.Add(ids[i]);
                    return new CrossingHints.Advice{remaining=n.trips,crew=crew.ToArray(),drainId=n.firstDrain,
                        nudge="Preserve two full containers. Bring the weakened potion back.",
                        move=n.trips==0?"All potion is delivered.":"Board "+string.Join(" + ",crew.GetRange(1,crew.Count-1))+" only. Choose DRAIN "+n.firstDrain+", then press GO to the "+(session.BoatBank==RiverBank.Left?"right":"left")+" bank."};
                }
                int shore=n.bank==0?all^n.mask:n.mask;
                for(int crew=1;crew<=all;crew++)
                {
                    if((crew&shore)!=crew)continue;
                    int count=0;for(int bits=crew;bits!=0;bits>>=1)count+=bits&1;
                    if(count>definition.capacity-1)continue;
                    for(int drain=0;drain<ids.Length;drain++)
                    {
                        if((crew&(1<<drain))==0)continue;
                        var next=(double[])n.power.Clone();next[drain]*=.5;
                        double total=0;foreach(double p in next)total+=p;
                        if(total<definition.potionRule.requiredPower)continue;
                        queue.Enqueue(new Node{mask=n.bank==0?n.mask|crew:n.mask&~crew,bank=1-n.bank,power=next,trips=n.trips+1,
                            firstCrew=n.trips==0?crew:n.firstCrew,firstDrain=n.trips==0?ids[drain]:n.firstDrain});
                    }
                }
            }
            return new CrossingHints.Advice{nudge="Undo a crossing to preserve more potion.",move="No winning route remains with this potion power. Undo a crossing or restart."};
        }
    }
}

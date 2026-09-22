using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class FuelState
    {
        public static readonly string[] Ids={"A","B","C","D","F1","F2"};
        public int Liters {get;private set;}=3;
        public int UsedCans {get;private set;}
        public int CanIndex(string id)=>id=="F1"?0:id=="F2"?1:-1;
        public bool Full(int index)=>index>=0&&index<2&&(UsedCans&(1<<index))==0;
        public FuelState Copy()=>new FuelState{Liters=Liters,UsedCans=UsedCans};
        public bool CanRefuel(PopulationCrossingSession session,int index)=>index>=0&&index<2&&session.Phase==PuzzlePhase.Ready&&session.BoatBank==RiverBank.Right&&session.BankOf(Ids[index+4])==RiverBank.Right&&Full(index)&&Liters<=3;
        public void Refuel(int index){Liters+=3;UsedCans|=1<<index;}
        public void Depart(){Liters--;}
        private sealed class Node{public int mask,bank,fuel,used,trips,crew;public int refill=-1;public bool started;}
        // Dijkstra: refueling costs zero crossings; each crossing costs one.
        public static CrossingHints.Advice Hint(PopulationCrossingSession session)
        {
            int mask=0;for(int i=0;i<6;i++)if(session.BankOf(Ids[i])==RiverBank.Right)mask|=1<<i;
            var queue=new List<Node>{new Node{mask=mask,bank=(int)session.BoatBank,fuel=session.Fuel.Liters,used=session.Fuel.UsedCans}};
            var seen=new HashSet<int>();
            while(queue.Count>0)
            {
                int best=0;for(int i=1;i<queue.Count;i++)if(queue[i].trips<queue[best].trips)best=i;
                var n=queue[best];queue.RemoveAt(best);int key=(((n.mask*2+n.bank)*7+n.fuel)*4+n.used);if(!seen.Add(key))continue;
                if(n.mask==63){var crew=new List<string>();for(int i=0;i<6;i++)if((n.crew&(1<<i))!=0)crew.Add(Ids[i]);return new CrossingHints.Advice{remaining=n.trips,refuelCan=n.refill,crew=n.refill>=0?null:crew.ToArray(),nudge="Deliver a can before the tank runs dry. Refuel only at the right-bank dock.",move=n.refill>=0?"Press REFUEL "+Ids[n.refill+4]+" to add 3 liters. The empty can stays on the right bank. Then plan your next trip.":n.trips==0?"Everyone and both cans are across.":"Board "+string.Join(" + ",crew)+" only, then GO to the "+(session.BoatBank==RiverBank.Left?"right":"left")+" bank. This uses 1 liter. Shortest remaining route: "+n.trips+" crossings."};}
                if(n.bank==1&&n.fuel<=3)for(int i=0;i<2;i++)if((n.mask&(1<<(i+4)))!=0&&(n.used&(1<<i))==0)queue.Add(new Node{mask=n.mask,bank=n.bank,fuel=n.fuel+3,used=n.used|(1<<i),trips=n.trips,crew=n.crew,refill=n.started?n.refill:i,started=true});
                if(n.fuel==0)continue;int shore=n.bank==1?n.mask:63^n.mask;
                for(int crew=1;crew<64;crew++)if((crew&shore)==crew&&(crew&15)!=0&&BridgeSession.Count(crew)<=2)
                    queue.Add(new Node{mask=n.mask^crew,bank=1-n.bank,fuel=n.fuel-1,used=n.used,trips=n.trips+1,crew=n.started?n.crew:crew,refill=n.refill,started=true});
            }
            return new CrossingHints.Advice{remaining=-1,move="There is not enough accessible fuel to finish. Undo a crossing or refueling action, or restart.",nudge="The full cans must reach the right dock before their fuel can be used."};
        }
    }
}

using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class ShiftingRaftState
    {
        public int NextAcross {get;private set;}=2;
        public string LastReturner {get;private set;}
        public ShiftingRaftState Copy()=>new ShiftingRaftState{NextAcross=NextAcross,LastReturner=LastReturner};
        public string Restriction(RiverBank bank,IReadOnlyList<string> crew)
        {
            int required=bank==RiverBank.Left?NextAcross:1;
            if(crew.Count!=required)return "The enchantment requires exactly "+required+(required==1?" person":" people")+(bank==RiverBank.Left?" across.":" to return.");
            if(bank==RiverBank.Right&&crew[0]==LastReturner)return LastReturner+" returned last time. Choose someone else.";
            return null;
        }
        public void Arrive(RiverBank destination,IReadOnlyList<string> crew)
        {if(destination==RiverBank.Right)NextAcross=3-NextAcross;else LastReturner=crew[0];}
        private sealed class Node {public int mask,side;public ShiftingRaftState state;public List<int> path;}
        public static CrossingHints.Advice Hint(PopulationLevelDefinition d,PopulationCrossingSession session)
        {
            string[] ids=Array.ConvertAll(d.people,p=>p.id);int mask=0,all=(1<<ids.Length)-1;
            for(int i=0;i<ids.Length;i++)if(session.BankOf(ids[i])==RiverBank.Right)mask|=1<<i;
            var queue=new Queue<Node>();var seen=new HashSet<string>();queue.Enqueue(new Node{mask=mask,side=(int)session.BoatBank,state=session.ShiftingRaft.Copy(),path=new List<int>()});
            while(queue.Count>0)
            {
                var n=queue.Dequeue();if(!seen.Add(n.mask+","+n.side+","+n.state.NextAcross+","+n.state.LastReturner))continue;
                if(n.mask==all){if(n.path.Count==0)return new CrossingHints.Advice{remaining=0,move="Everyone is across."};var names=new List<string>();for(int i=0;i<ids.Length;i++)if((n.path[0]&(1<<i))!=0)names.Add(ids[i]);return new CrossingHints.Advice{remaining=n.path.Count,crew=names.ToArray(),nudge="Forward trips alternate 2, 1, 2, 1. Change the person on each return trip.",move="Board "+string.Join(" + ",names)+" only, then press GO to the "+(session.BoatBank==RiverBank.Left?"right":"left")+" bank. Shortest remaining route: "+n.path.Count+" trips."};}
                int shore=n.side==0?all^n.mask:n.mask;
                for(int crew=1;crew<=all;crew++)
                {
                    if((crew&shore)!=crew||BridgeSession.Count(crew)>d.capacity)continue;
                    var names=new List<string>();bool rower=false;for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0){names.Add(ids[i]);rower|=!d.people[i].cannotRow;}
                    if(!rower||n.state.Restriction((RiverBank)n.side,names)!=null)continue;
                    var state=n.state.Copy();state.Arrive((RiverBank)(1-n.side),names);var path=new List<int>(n.path){crew};queue.Enqueue(new Node{mask=n.mask^crew,side=1-n.side,state=state,path=path});
                }
            }
            return new CrossingHints.Advice{nudge="The enchantment leaves no legal route from here.",move="Undo the last crossing or restart."};
        }
    }
}

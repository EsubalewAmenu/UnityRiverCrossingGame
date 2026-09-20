using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable] public sealed class IsotopeRule
    {
        public string scientistId, assistantId;
        public string[] containerIds;
        public bool Active=>!string.IsNullOrEmpty(scientistId)&&!string.IsNullOrEmpty(assistantId)&&containerIds!=null&&containerIds.Length==2;
    }
    public sealed class IsotopeState
    {
        public readonly IsotopeRule Rule;
        public int ScientistRows {get;private set;}
        public int First {get;private set;}
        public int Second {get;private set;}
        public int RowsLeft=>2-ScientistRows;
        public IsotopeState(IsotopeRule rule){Rule=rule;}
        public IsotopeState Copy()=>new IsotopeState(Rule){ScientistRows=ScientistRows,First=First,Second=Second};
        public string Arrive(Func<string,RiverBank> bank,IEnumerable<string> crew,IEnumerable<string> humans)
        {
            var passengers=new HashSet<string>(crew);
            if(passengers.Contains(Rule.scientistId)&&!passengers.Contains(Rule.assistantId))ScientistRows++;
            First=bank(Rule.containerIds[0])==bank(Rule.scientistId)?0:Math.Min(2,First+1);
            Second=bank(Rule.containerIds[1])==bank(Rule.scientistId)?0:Math.Min(2,Second+1);
            for(int i=0;i<2;i++)if((i==0?First:Second)>=2)
                foreach(string human in humans)if(bank(human)==bank(Rule.containerIds[i]))return Rule.containerIds[i]+" reached exposure 2 and irradiated people on the "+(bank(human)==RiverBank.Left?"left":"right")+" bank.";
            return null;
        }
        private sealed class Node {public int mask,side;public IsotopeState state;public List<int> path;}
        public static CrossingHints.Advice Hint(PopulationLevelDefinition definition,PopulationCrossingSession session)
        {
            var ids=Array.ConvertAll(definition.people,p=>p.id);int mask=0,all=(1<<ids.Length)-1;
            for(int i=0;i<ids.Length;i++)if(session.BankOf(ids[i])==RiverBank.Right)mask|=1<<i;
            var humans=new List<string>();foreach(var p in definition.people)if(p.role!=FerryRole.Cargo)humans.Add(p.id);
            var queue=new Queue<Node>();var seen=new HashSet<string>();queue.Enqueue(new Node{mask=mask,side=(int)session.BoatBank,state=session.Isotope.Copy(),path=new List<int>()});
            while(queue.Count>0)
            {
                var n=queue.Dequeue();if(!seen.Add(n.mask+","+n.side+","+n.state.First+","+n.state.Second+","+n.state.ScientistRows))continue;
                if(n.mask==all){if(n.path.Count==0)return new CrossingHints.Advice{remaining=0,move="Everyone is across."};var crew=new List<string>();for(int i=0;i<ids.Length;i++)if((n.path[0]&(1<<i))!=0)crew.Add(ids[i]);return new CrossingHints.Advice{remaining=n.path.Count,crew=crew.ToArray(),nudge="Save the Scientist's two rowing trips. The Assistant rows when both are aboard.",move="Board "+string.Join(" + ",crew)+" only, then press GO to the "+(session.BoatBank==RiverBank.Left?"right":"left")+" bank. Safe remaining route: "+n.path.Count+" trips."};}
                int shore=n.side==0?all^n.mask:n.mask;
                for(int crew=1;crew<=all;crew++)
                {
                    if((crew&shore)!=crew||BridgeSession.Count(crew)>2)continue;
                    var passengers=new List<string>();for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0)passengers.Add(ids[i]);
                    if(!passengers.Contains(n.state.Rule.assistantId)&&!(passengers.Contains(n.state.Rule.scientistId)&&n.state.RowsLeft>0))continue;
                    int next=n.mask^crew;var state=n.state.Copy();if(state.Arrive(id=>(RiverBank)((next>>Array.IndexOf(ids,id))&1),passengers,humans)!=null)continue;
                    var path=new List<int>(n.path){crew};queue.Enqueue(new Node{mask=next,side=1-n.side,state=state,path=path});
                }
            }
            return new CrossingHints.Advice{nudge="No safe route remains with these exposure and rowing limits.",move="Undo a crossing or restart to recover the Scientist's rowing trips."};
        }
    }
}

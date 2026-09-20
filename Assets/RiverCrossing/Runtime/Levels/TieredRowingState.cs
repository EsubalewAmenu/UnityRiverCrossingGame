using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    [Serializable] public sealed class TieredRowingRule
    {
        public string masterId;public string[] adeptIds;
        public bool Active=>!string.IsNullOrEmpty(masterId)&&adeptIds!=null&&adeptIds.Length>0;
    }
    public sealed class TieredRowingState
    {
        public readonly TieredRowingRule Rule;
        public int MasterTrips {get;private set;}
        public bool PermitUsed {get;private set;}
        public TieredRowingState(TieredRowingRule rule){Rule=rule;}
        public TieredRowingState Copy()=>new TieredRowingState(Rule){MasterTrips=MasterTrips,PermitUsed=PermitUsed};
        public bool Skilled(string id)=>id==Rule.masterId?MasterTrips<2:Array.IndexOf(Rule.adeptIds,id)>=0;
        // With two occupants an Adept always rows, saving the Master's limited stamina.
        public string Rower(IReadOnlyList<string> crew)
        {
            if(crew.Count<1||crew.Count>3)return null;
            if(crew.Count==2)foreach(string id in crew)if(Array.IndexOf(Rule.adeptIds,id)>=0)return id;
            if(MasterTrips<2)foreach(string id in crew)if(id==Rule.masterId)return id;
            if(crew.Count==1&&!PermitUsed&&Array.IndexOf(Rule.adeptIds,crew[0])>=0)return crew[0];
            return null;
        }
        public string Restriction(IReadOnlyList<string> crew)=>Rower(crew)!=null?null:"Need a rested Master, an Adept with one companion, or an unused solo-Adept permit.";
        public void Arrive(IReadOnlyList<string> crew)
        {string rower=Rower(crew);if(rower==null)throw new InvalidOperationException("No legal rower.");if(rower==Rule.masterId)MasterTrips++;else if(crew.Count==1)PermitUsed=true;}
        private sealed class Node {public int mask,side;public TieredRowingState state;public List<int> path;}
        public static CrossingHints.Advice Hint(PopulationLevelDefinition d,PopulationCrossingSession session)
        {
            string[] ids=Array.ConvertAll(d.people,p=>p.id);int mask=0,all=(1<<ids.Length)-1;for(int i=0;i<ids.Length;i++)if(session.BankOf(ids[i])==RiverBank.Right)mask|=1<<i;
            var queue=new Queue<Node>();var seen=new HashSet<string>();queue.Enqueue(new Node{mask=mask,side=(int)session.BoatBank,state=session.Tiered.Copy(),path=new List<int>()});
            while(queue.Count>0)
            {
                var n=queue.Dequeue();if(!seen.Add(n.mask+","+n.side+","+n.state.MasterTrips+","+n.state.PermitUsed))continue;
                if(n.mask==all){if(n.path.Count==0)return new CrossingHints.Advice{remaining=0,move="Everyone is across."};var crew=new List<string>();for(int i=0;i<ids.Length;i++)if((n.path[0]&(1<<i))!=0)crew.Add(ids[i]);return new CrossingHints.Advice{remaining=n.path.Count,crew=crew.ToArray(),nudge="Save Master stamina for solo or three-person trips. Adepts row pairs for free.",move="Board "+string.Join(" + ",crew)+" only. "+session.Tiered.Rower(crew)+" rows. Press GO to the "+(session.BoatBank==RiverBank.Left?"right":"left")+" bank. Shortest remaining route: "+n.path.Count+" trips."};}
                int shore=n.side==0?all^n.mask:n.mask;
                for(int bits=1;bits<=all;bits++){if((bits&shore)!=bits||BridgeSession.Count(bits)>d.capacity)continue;var crew=new List<string>();for(int i=0;i<ids.Length;i++)if((bits&(1<<i))!=0)crew.Add(ids[i]);if(n.state.Rower(crew)==null)continue;var state=n.state.Copy();state.Arrive(crew);var path=new List<int>(n.path){bits};queue.Enqueue(new Node{mask=n.mask^bits,side=1-n.side,state=state,path=path});}
            }
            return new CrossingHints.Advice{nudge="No safe route remains with the available stamina and permit.",move="Undo a crossing or restart to recover rowing resources."};
        }
    }
}

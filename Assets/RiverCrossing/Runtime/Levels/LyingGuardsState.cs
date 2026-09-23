using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class LyingGuardsState
    {
        public static readonly string[] Questions={"Is the LEFT lever safe?","Are you the truthful guard?","Would the other guard say the LEFT lever is safe?"};
        readonly bool leftSafe,truthfulA;
        int observedSafe=-1;
        public int Selected {get;private set;}=-1;
        public int Question {get;private set;}=-1;
        public string AskedGuard {get;private set;}
        public bool Answer {get;private set;}
        public bool Asked=>Question>=0;
        public string Record=>Asked?"Guard "+AskedGuard+": "+(Answer?"YES":"NO")+"\n"+Questions[Question]:"ONE QUESTION FOR THIS ATTEMPT";
        public LyingGuardsState(int setup){leftSafe=(setup&1)==0;truthfulA=(setup&2)==0;}
        static bool Reply(bool safe,bool truthA,string guard,int question)
        {
            bool truth=guard=="A"?truthA:!truthA;
            bool fact=question==0?safe:question==1?truth:(!truth?safe:!safe);
            return truth?fact:!fact;
        }
        public bool Ask(PopulationCrossingSession session,string guard,int question)
        {
            if(Asked||session.Phase!=PuzzlePhase.Ready||(guard!="A"&&guard!="B")||question<0||question>=Questions.Length||session.BankOf(guard)!=session.BoatBank||session.IsAboard(guard))return false;
            AskedGuard=guard;Question=question;Answer=Reply(leftSafe,truthfulA,guard,question);return true;
        }
        public bool Select(int lever){if(lever<0||lever>1)return false;Selected=lever;return true;}
        public bool SelectedIsSafe=>Selected==(leftSafe?0:1);
        public void Observe(){observedSafe=SelectedIsSafe?Selected:1-Selected;}
        public void ClearSelection(){Selected=-1;}
        // Deduction uses the visible answer and observed trips, never hidden assignments.
        public int DeducedLever
        {
            get
            {
                if(observedSafe>=0)return observedSafe;if(!Asked)return -1;
                int possible=-1;
                for(int setup=0;setup<4;setup++){
                    bool safe=(setup&1)==0,truth=(setup&2)==0;
                    if(Reply(safe,truth,AskedGuard,Question)!=Answer)continue;
                    int lever=safe?0:1;if(possible>=0&&possible!=lever)return -1;possible=lever;
                }
                return possible;
            }
        }
        public CrossingHints.Advice Hint(PopulationCrossingSession session)
        {
            if(!Asked&&DeducedLever<0)return new CrossingHints.Advice{move="Ask either guard: 'Would the other guard say the LEFT lever is safe?' YES means pull RIGHT; NO means pull LEFT. Unload the guard before asking."};
            int lever=DeducedLever;
            if(lever<0)return new CrossingHints.Advice{move="That answer does not identify the safe lever: either guard could have given it. Restart for a new question, or risk a lever."};
            var crew=new List<string>{"You"};
            if(session.BoatBank==RiverBank.Left){foreach(string id in new[]{"A","B"})if(session.BankOf(id)==RiverBank.Left){crew.Add(id);break;}}
            return new CrossingHints.Advice{crew=crew.ToArray(),move="Board "+string.Join(" + ",crew)+" only. Select the "+(lever==0?"LEFT":"RIGHT")+" lever, then GO "+(session.BoatBank==RiverBank.Left?"across.":"back alone.")};
        }
    }
}

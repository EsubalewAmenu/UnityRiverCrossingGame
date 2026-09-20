using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class AmnesiacState
    {
        private readonly string boatman;
        private readonly HashSet<string> candidates=new HashSet<string>{"A","B","C","D"};
        public int Mistakes {get;private set;}
        public string Clue {get;private set;}="The boatman could be anyone. Test a pair.";
        public string CandidateLabel=> (candidates.Count==1?"BOATMAN: ":"POSSIBLE: ")+string.Join(", ",Candidates);
        public string[] Candidates {get{var list=new List<string>(candidates);list.Sort();return list.ToArray();}}
        public AmnesiacState(string identity=null){boatman=identity??((char)('A'+UnityEngine.Random.Range(0,4))).ToString();}
        public bool HasBoatman(IReadOnlyList<string> crew){foreach(string id in crew)if(id==boatman)return true;return false;}
        public string Restriction(RiverBank bank,IReadOnlyList<string> crew)=>crew.Count==(bank==RiverBank.Left?2:1)?null:bank==RiverBank.Left?"Board exactly two people to cross right.":"Exactly one person must return left.";
        public bool Attempt(IReadOnlyList<string> crew)
        {
            bool success=HasBoatman(crew);var selected=new HashSet<string>(crew);
            if(success){candidates.IntersectWith(selected);Clue=crew.Count==1?crew[0]+" is the boatman!":"The boatman is one of these passengers: "+string.Join(" + ",crew)+".";}
            else{candidates.ExceptWith(selected);Mistakes++;Clue=(crew.Count==1?crew[0]+" is not the boatman.":"Neither passenger is the boatman.")+" Drift "+Mistakes+"/2.";}
            if(candidates.Count==1)Clue+=" Boatman: "+Candidates[0]+".";return success;
        }
        // Hints use only publicly discovered candidates, never the hidden identity.
        public CrossingHints.Advice Hint(PopulationCrossingSession session)
        {
            var available=new List<string>();foreach(string id in new[]{"A","B","C","D"})if(session.BankOf(id)==session.BoatBank)available.Add(id);
            string chosen=available.Find(id=>candidates.Contains(id));
            if(chosen==null)return new CrossingHints.Advice{move="The possible boatman is on the other bank. Undo the last crossing."};
            var crew=new List<string>{chosen};
            if(session.BoatBank==RiverBank.Left){string other=available.Find(id=>id!=chosen&&candidates.Contains(id))??available.Find(id=>id!=chosen);if(other==null)return new CrossingHints.Advice{move="Undo: two people must depart from the left bank."};crew.Add(other);}
            return new CrossingHints.Advice{crew=crew.ToArray(),move=Clue+" Board "+string.Join(" + ",crew)+" only, then press GO to "+(session.BoatBank==RiverBank.Left?"cross right.":"return left.")};
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
namespace RiverCrossing.Levels
{
    /// <summary>Bounded breadth-first search of bank states; never mutates the live puzzle.</summary>
    public static class CrossingHints
    {
        public sealed class Advice { public string nudge,move,drainId; public int remaining; public int destination; public int boatIndex; public int rower=-1; public int refuelCan=-1; public bool carryLantern; public string[] crew; }
        private sealed class Node { public int mask,bank; public List<int> path; }
        public static Advice For(IPuzzleLevel level)
        {
            if(level is TwoBoatsController two)return two.Session.Hint();
            if(level is IslandController island)return island.Session.Hint();
            if(level is BridgeController bridge)return bridge.Hint();
            if(level.Phase!=PuzzlePhase.Ready) return new Advice{nudge="Finish this crossing, or undo an unsafe arrival, before planning the next move.",move="Resume the game to finish the crossing."};
            if(level is RiverPuzzleController original)
            {
                int mask=0; for(int i=0;i<original.Puzzle.passengers.Length;i++) if(original.Session.BankOf(original.Puzzle.passengers[i].id)==RiverBank.Right) mask|=1<<i;
                return Solve(original.Puzzle,mask,(int)original.Session.FarmerBank);
            }
            if(level is PopulationCrossingController population)
            {
                if(population.Session.Guards!=null)return population.Session.Guards.Hint(population.Session);
                if(population.Session.Storm!=null)return population.Session.Storm.Hint(population.Session);
                if(population.Session.Fuel!=null)return FuelState.Hint(population.Session);
                if(population.Session.SharkLantern!=null)return SharkLanternState.Hint(population.Session);
                if(population.Session.Amnesiacs!=null)return population.Session.Amnesiacs.Hint(population.Session);
                if(population.Session.Magnetic)return MagneticRules.Hint(population.Session);
                if(population.Session.Tiered!=null)return TieredRowingState.Hint(population.Puzzle,population.Session);
                if(population.Session.ShiftingRaft!=null)return ShiftingRaftState.Hint(population.Puzzle,population.Session);
                if(population.Session.Isotope!=null)return IsotopeState.Hint(population.Puzzle,population.Session);
                if(population.Session.Potion!=null)return PotionHints.Solve(population.Puzzle,population.Session);
                int mask=0;for(int i=0;i<population.Puzzle.people.Length;i++)if(population.Session.BankOf(population.Puzzle.people[i].id)==RiverBank.Right)mask|=1<<i;
                var advice=Solve(population.Puzzle,mask,(int)population.Session.BoatBank);
                if(population.Puzzle.maxTrips>0&&advice.remaining>population.Session.TripsRemaining)
                    return new Advice{remaining=advice.remaining,nudge="Not enough trips remain. Undo a crossing or restart.",move="This position needs "+advice.remaining+" trips, but only "+population.Session.TripsRemaining+" remain. Undo a crossing or restart the mission."};
                return advice;
            }
            return new Advice{nudge="Board the traveller before pressing GO.",move="Tap the traveller, then press GO."};
        }
        public static int Minimum(CrossingLevelDefinition definition)=>definition is PopulationLevelDefinition guards&&guards.lyingGuards?3:definition is PopulationLevelDefinition storm&&storm.shiftingGoal?11:definition is PopulationLevelDefinition fuel&&fuel.fuelCrisis?FuelState.Hint(fuel.CreateSession()).remaining:definition is PopulationLevelDefinition shark&&shark.sharkLantern?SharkLanternState.Hint(shark.CreateSession()).remaining:definition is PopulationLevelDefinition amnesia&&amnesia.amnesiacs?5:definition is PopulationLevelDefinition magnetic&&magnetic.magnetic?5:definition is TwoBoatsDefinition two?new TwoBoatsSession(two).Hint().remaining:definition is PopulationLevelDefinition tiered&&tiered.HasTieredRowing?TieredRowingState.Hint(tiered,tiered.CreateSession()).remaining:definition is PopulationLevelDefinition shifting&&shifting.shiftingRaft?ShiftingRaftState.Hint(shifting,shifting.CreateSession()).remaining:definition is PopulationLevelDefinition isotope&&isotope.HasIsotope?IsotopeState.Hint(isotope,isotope.CreateSession()).remaining:definition is IslandDefinition island?island.CreateSession().Hint().remaining:definition is PopulationLevelDefinition potion&&potion.HasPotionRule?PotionHints.Solve(potion,potion.CreateSession()).remaining:definition is BridgeDefinition bridgeDefinition?(bridgeDefinition.dualTorches?new DualTorchState().Plan(0,0,bridgeDefinition.crossingTimes).minutes:BridgeSession.Plan(0,0,bridgeDefinition.crossingTimes,bridgeDefinition.weights,bridgeDefinition.weightCapacityKg,bridgeDefinition.timeBomb).minutes):definition.levelNumber==0?1:Solve(definition,0,0).remaining;
        private static Advice Solve(CrossingLevelDefinition definition,int mask,int bank)
        {
            var original=definition as RiverPuzzleDefinition; var population=definition as PopulationLevelDefinition;
            if(original==null&&population==null)return new Advice{remaining=0,nudge="Check the rules before choosing your passengers.",move="No hint is available for this level yet."};
            string[] ids=original!=null?Array.ConvertAll(original.passengers,p=>p.id):Array.ConvertAll(population.people,p=>p.id);
            if(ids.Length>12)return new Advice{remaining=0,nudge="Check both banks before leaving.",move="This larger puzzle has no automatic hint yet."};
            int all=(1<<ids.Length)-1;
            bool Safe(int shore)
            {
                if(original!=null)
                {
                    foreach(var rule in original.unattendedRules)if((shore&(1<<Array.IndexOf(ids,rule.predator)))!=0&&(shore&(1<<Array.IndexOf(ids,rule.prey)))!=0)return false;
                    return true;
                }
                if(population.unattendedRules!=null&&population.unattendedRules.Length>0){if((shore&(1<<Array.IndexOf(ids,population.fixedRowerId)))!=0)return true;foreach(var rule in population.unattendedRules)if((shore&(1<<Array.IndexOf(ids,rule.predator)))!=0&&(shore&(1<<Array.IndexOf(ids,rule.prey)))!=0)return false;return true;}
                if(population.HasCommandSupervision){var present=new List<string>();for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)present.Add(ids[i]);if(population.commandSupervision.Failure(present)!=null)return false;}
                if(population.HasCourt){var present=new List<string>();for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)present.Add(ids[i]);if(population.court.Failure(present,false)!=null)return false;}
                if(population.HasHungryCrew){var present=new List<string>();for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)present.Add(ids[i]);return population.hungryCrew.Failure(present)==null;}
                if(population.HasClanFeud){var present=new List<string>();for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)present.Add(ids[i]);return population.clanFeud.Failure(present)==null;}
                if(population.HasElementalWard){var present=new List<string>();for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)present.Add(ids[i]);if(population.elementalWard.Failure(present)!=null)return false;}
                if(population.RequiresSupervision){var present=new List<string>();for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)present.Add(ids[i]);return population.supervision.IsSafe(present);}
                if(population.guardedCargoRules!=null&&population.guardedCargoRules.Length>0)
                {
                    var occupants=new List<string>();for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)occupants.Add(ids[i]);
                    if(GuardedCargoRule.Failure(population.guardedCargoRules,occupants)!=null)return false;
                }
                if(population.noBankRestrictions||(population.weightCapacityKg>0&&!population.jealousCouples))return true;
                int m=0,c=0;
                for(int i=0;i<ids.Length;i++)if((shore&(1<<i))!=0)
                {
                    var person=population.people[i];
                    if(population.jealousCouples)
                    {
                        if(!PopulationCrossingSession.IsProtectedRole(person.role)||(shore&(1<<Array.IndexOf(ids,person.spouseId)))!=0)continue;
                        for(int j=0;j<ids.Length;j++)if((shore&(1<<j))!=0&&PopulationCrossingSession.IsSupervisorRole(population.people[j].role))return false;
                    }
                    else if(person.role==FerryRole.Missionary)m++;else if(person.role!=FerryRole.Cargo)c++;
                }
                return population.jealousCouples||m==0||m>=c;
            }
            var queue=new Queue<Node>();var seen=new HashSet<int>();queue.Enqueue(new Node{mask=mask,bank=bank,path=new List<int>()});
            while(queue.Count>0)
            {
                var node=queue.Dequeue();if(!seen.Add(node.mask|(node.bank<<ids.Length)))continue;
                if(node.mask==all&&node.bank==1)
                {
                    if(node.path.Count==0)return new Advice{remaining=0,nudge="Everyone is already safe.",move="The crossing is complete."};
                    int first=node.path[0];var crew=new List<string>();var names=new List<string>();if(original!=null){crew.Add("farmer");names.Add("the farmer");}
                    for(int i=0;i<ids.Length;i++)if((first&(1<<i))!=0){crew.Add(ids[i]);names.Add(original!=null?original.passengers[i].displayName:ids[i]);}
                    return new Advice{remaining=node.path.Count,crew=crew.ToArray(),nudge=population!=null&&!string.IsNullOrEmpty(population.hintNudge)?population.hintNudge:population!=null&&population.RequiresSupervision?"Keep A supervised, or leave A completely alone. Plan who returns the boat.":population!=null&&population.noBankRestrictions?"Keep a skilled rower available for return trips. The Intern needs a teammate in the boat.":population!=null&&population.weightCapacityKg>0?(bank==1?"Someone must bring the boat back before another family member can cross. Plan how the sons can handle return trips.":"Both sons fit together. Think about keeping a son available to return the boat after a parent crosses."):bank==1?"A return trip can be useful. Think about who needs to come back to keep both banks safe.":original!=null?"Think about which passenger belongs to both unsafe pairs. Plan who can safely stay behind.":population.jealousCouples?"Check each wife's partner on the bank you will leave. A wives-only bank is safe.":"Count both groups on the bank you will leave. A bank with no missionaries is safe.",move="Set the boat to "+string.Join(" + ",names)+" only, then press GO to the "+(bank==0?"right":"left")+" bank. Unload anyone else first."};
                }
                int shore=node.bank==1?node.mask:all^node.mask;
                for(int crew=0;crew<=all;crew++)
                {
                    if((crew&shore)!=crew)continue;int count=0;for(int bits=crew;bits!=0;bits>>=1)count+=bits&1;
                    if(original!=null?count>1:count<1||count>population.capacity)continue;
                    if(population!=null){bool rower=false;for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0&&!population.people[i].cannotRow)rower=true;if(!rower)continue;}
                    if(population!=null&&population.HasElementalWard){var aboard=new List<string>();for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0)aboard.Add(ids[i]);if(!aboard.Contains(population.fixedRowerId)||population.elementalWard.CrewRestriction(aboard)!=null)continue;}
                    if(population!=null&&population.weightCapacityKg>0)
                    {
                        int weight=0;for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0)weight+=population.people[i].weightKg;
                        if(weight>population.weightCapacityKg)continue;
                    }
                    if(population!=null&&population.RequiresSupervision&&population.supervision.checkBoat){var aboard=new List<string>();for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0)aboard.Add(ids[i]);if(!population.supervision.IsSafe(aboard))continue;}
                    if(population!=null&&population.cargoEscortRules!=null&&population.cargoEscortRules.Length>0){var passengers=new List<string>();for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0)passengers.Add(ids[i]);if(CargoEscortRule.Restriction(population.cargoEscortRules,passengers)!=null)continue;}
                    if(population!=null&&population.HasCourt){var passengers=new List<string>();for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0)passengers.Add(ids[i]);if(population.court.Failure(passengers,true)!=null)continue;}
                    if(population!=null&&population.incompatibleCrew!=null&&population.incompatibleCrew.Length>0){var passengers=new List<string>();for(int i=0;i<ids.Length;i++)if((crew&(1<<i))!=0)passengers.Add(ids[i]);if(IncompatibleCrewRule.Restriction(population.incompatibleCrew,passengers)!=null)continue;}
                    int left=(all^node.mask)&~crew,right=node.mask&~crew;
                    if(!Safe(left)||!Safe(right))continue;
                    int next=node.bank==0?node.mask|crew:node.mask&~crew;
                    if(population!=null&&(!Safe(next)||!Safe(all^next)))continue;
                    var path=new List<int>(node.path){crew};queue.Enqueue(new Node{mask=next,bank=1-node.bank,path=path});
                }
            }
            return new Advice{nudge="This position has no safe continuation. Undo the last crossing.",move="Use Undo to return to a safe position."};
        }
    }
    public static class CrossingRecords
    {
        public static string CompletionKey(int level)=>"RiverCrossing.Progress.Level"+(level+1);
        public static bool IsUnlocked(int level)=>level==0||PlayerPrefs.GetInt(CompletionKey(level-1),0)==1;
        public static int Stars(int score,int minimum)=>score<=0?0:minimum<=0?1:score<=minimum?3:score<=minimum+2?2:1;
        public static string StarText(int stars)=>new string('★',Mathf.Clamp(stars,0,3))+new string('☆',3-Mathf.Clamp(stars,0,3));
        public static int Stars(LevelCatalogEntry entry)
        {
            if(PlayerPrefs.GetInt(CompletionKey(entry.number),0)!=1)return 0;
            int best=PlayerPrefs.GetInt(CompletionKey(entry.number)+(entry.scoreInMinutes?".BestMinutes":".BestCrossings"),0);
            return best>0?Stars(best,entry.minimumScore):1;
        }
        public static string Key(CrossingLevelDefinition definition)=>definition.CompletionKey+(definition is BridgeDefinition bridge&&!bridge.WeightMode?".BestMinutes":".BestCrossings");
        public static int Best(CrossingLevelDefinition definition)=>PlayerPrefs.GetInt(Key(definition),0);
        public static bool Record(CrossingLevelDefinition definition,int crossings)
        {
            if(crossings<1)return false;int best=Best(definition);if(best>0&&crossings>=best)return false;
            PlayerPrefs.SetInt(Key(definition),crossings);PlayerPrefs.Save();return true;
        }
    }
}

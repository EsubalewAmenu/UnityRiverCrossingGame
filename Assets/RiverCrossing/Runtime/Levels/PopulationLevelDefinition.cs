using System;
using System.Collections.Generic;
using UnityEngine;
namespace RiverCrossing.Levels
{
    [Serializable] public sealed class FerryPersonDefinition
    {
        public string id;
        public FerryRole role;
        public string spouseId;
        public int weightKg;
        public bool cannotRow;
        public GameObject prefab;
    }
    [CreateAssetMenu(menuName="River Crossing/Population Puzzle")]
    public sealed class PopulationLevelDefinition : CrossingLevelDefinition
    {
        public int capacity=2;
        public bool fuelCrisis;
        public bool shiftingGoal;
        public bool lyingGuards;
        public CommandSupervisionRule commandSupervision;
        public bool HasCommandSupervision=>commandSupervision!=null&&commandSupervision.Active;
        public IncompatibleCrewRule[] incompatibleCrew;
        public bool magnetic;
        public bool amnesiacs;
        public bool sharkLantern;
        public CourtRule court;
        public bool HasCourt=>court!=null&&court.Active;
        public HungryCrewRule hungryCrew;
        public bool HasHungryCrew=>hungryCrew!=null&&hungryCrew.Active;
        public bool shiftingRaft;
        public TieredRowingRule tieredRowing;
        public bool HasTieredRowing=>tieredRowing!=null&&tieredRowing.Active;
        public PotionRule potionRule;
        public IsotopeRule isotopeRule;
        public bool HasIsotope=>isotopeRule!=null&&isotopeRule.Active;
        public ClanFeudRule clanFeud;
        public bool HasClanFeud=>clanFeud!=null&&clanFeud.Active;
        public ElementalWardRule elementalWard;
        public bool HasElementalWard=>elementalWard!=null&&elementalWard.Active;
        public bool HasPotionRule=>potionRule!=null&&potionRule.containerIds!=null&&potionRule.containerIds.Length>0;
        [Min(0)] public int maxTrips; // Zero means unlimited.
        public string fixedRowerId, capacityText;
        public string tripLimitFailure;
        public string outnumberingFailure;
        public UnattendedRule[] unattendedRules;
        public CargoEscortRule[] cargoEscortRules;
        public GuardedCargoRule[] guardedCargoRules;
        public string[] ruleText, helpText;
        public string completionText, counterLabel, hintNudge, failureAdvice;
        public bool jealousCouples;
        public bool noBankRestrictions;
        public SupervisionRule supervision;
        public bool RequiresSupervision=>supervision!=null&&!string.IsNullOrEmpty(supervision.subjectId);
        [Min(0)] public int weightCapacityKg;
        public FerryPersonDefinition[] people;
        public PopulationCrossingSession CreateSession()
        {
            var roles=new Dictionary<string,FerryRole>(); foreach(var person in people) roles.Add(person.id,person.role);
            Dictionary<string,string> spouses=null;
            if(jealousCouples)
            {
                spouses=new Dictionary<string,string>();
                foreach(var person in people)
                {
                    // Neutral cargo has no spouse and does not participate in jealousy.
                    if(person.role==FerryRole.Cargo)continue;
                    if(string.IsNullOrEmpty(person.spouseId)||!roles.ContainsKey(person.spouseId)||roles[person.spouseId]==person.role||roles[person.spouseId]==FerryRole.Cargo)
                        throw new InvalidOperationException("Each person needs a paired partner of the other role.");
                    spouses.Add(person.id,person.spouseId);
                }
                foreach(var person in people) if(person.role!=FerryRole.Cargo&&spouses[person.spouseId]!=person.id) throw new InvalidOperationException("Pair links must be reciprocal.");
            }
            Dictionary<string,int> weights=null;
            if(weightCapacityKg>0)
            {
                weights=new Dictionary<string,int>();
                foreach(var person in people) { if(person.weightKg<=0) throw new InvalidOperationException("Every passenger needs a positive weight."); weights.Add(person.id,person.weightKg); }
            }
            var nonRowers=new List<string>();foreach(var person in people)if(person.cannotRow)nonRowers.Add(person.id);
            return new PopulationCrossingSession(roles,capacity,spouses,weights,weightCapacityKg,nonRowers,noBankRestrictions,RequiresSupervision?supervision:null,fixedRowerId,unattendedRules,outnumberingFailure,maxTrips,cargoEscortRules,HasPotionRule?potionRule:null,guardedCargoRules,HasElementalWard?elementalWard:null,HasClanFeud?clanFeud:null,HasIsotope?isotopeRule:null,shiftingRaft,HasTieredRowing?tieredRowing:null,HasHungryCrew?hungryCrew:null,magnetic,amnesiacs,HasCourt?court:null,sharkLantern,incompatibleCrew,fuelCrisis,HasCommandSupervision?commandSupervision:null,shiftingGoal,lyingGuards,tripLimitFailure);
        }
    }
}

using System;
using System.Collections.Generic;

namespace RiverCrossing.Levels
{
    [Serializable]
    public sealed class PotionRule
    {
        public string[] containerIds;
        public double requiredPower = 2;
    }

    /// <summary>Power is halved only when a selected, aboard container actually departs.</summary>
    public sealed class PotionCargo
    {
        public readonly PotionRule Rule;
        private readonly Dictionary<string, double> powers = new Dictionary<string, double>();
        public string Selected { get; private set; }
        public double Total { get { double sum=0; foreach(var value in powers.Values)sum+=value; return sum; } }
        public PotionCargo(PotionRule rule) { Rule=rule; Reset(); }
        public bool Contains(string id)=>id!=null&&powers.ContainsKey(id);
        public double Power(string id)=>powers[id];
        public bool Select(string id,IReadOnlyList<string> aboard)
        {
            if(!Contains(id))return false;
            foreach(var passenger in aboard)if(passenger==id){Selected=id;return true;}
            return false;
        }
        public void ClearSelection()=>Selected=null;
        public bool CanDrain(IReadOnlyList<string> aboard)
        {
            if(!Contains(Selected))return false;
            foreach(var id in aboard)if(id==Selected)return true;
            return false;
        }
        public void Drain()=>powers[Selected]*=.5;
        public Dictionary<string,double> Snapshot()=>new Dictionary<string,double>(powers);
        public void Restore(Dictionary<string,double> saved){powers.Clear();foreach(var p in saved)powers.Add(p.Key,p.Value);ClearSelection();}
        public void Reset(){powers.Clear();foreach(var id in Rule.containerIds)powers.Add(id,1);ClearSelection();}
    }
}

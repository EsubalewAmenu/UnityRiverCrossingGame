using System;
using System.IO;
using RiverCrossing.Levels;
using RiverCrossing.Ads;
using UnityEditor;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
 public static class FuelCrisisVerification
 {
  static void Check(bool value,string message){if(!value)throw new Exception(message);}
  static void Trip(PopulationCrossingSession s,params string[] crew){foreach(var id in crew)Check(s.Toggle(id),"Board "+id);Check(s.BeginTrip()&&s.FinishTrip(),"Trip resolves");}
  [MenuItem("River Crossing/Levels/Verify Fuel Crisis Models")]
  public static void Models()
  {
   var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/FuelCrisis.asset");var s=d.CreateSession();
   Check(s.Fuel.Liters==3&&!s.BeginTrip()&&!s.Refuel(0),"Initial tank, empty boat, wrong dock");s.Toggle("F1");s.Toggle("F2");Check(!s.CanGo&&!s.Toggle("A"),"Cans cannot row and use seats");s.Reset();
   Trip(s,"A","B");Trip(s,"A");Trip(s,"A","F1");Check(s.Fuel.Liters==0&&s.Phase==PuzzlePhase.Ready,"Zero-fuel arrival permits refueling");s.Toggle("A");Check(!s.BeginTrip(),"Zero-fuel departure blocked");s.Toggle("A");Check(!s.Refuel(1)&&s.Refuel(0)&&s.Fuel.Liters==3&&!s.Fuel.Full(0)&&!s.Refuel(0),"Can location, transfer, reuse blocked");
   Check(s.Undo()&&s.Fuel.Liters==0&&s.Fuel.Full(0)&&s.Crossings==3,"Undo refuel");Check(s.Undo()&&s.Fuel.Liters==1&&s.BankOf("F1")==RiverBank.Left&&s.Crossings==2,"Undo fuel delivery");s.Reset();
   Check(FuelState.Hint(s).remaining==9&&CrossingHints.Minimum(d)==9,"Nine-trip optimum");
   int actions=0;while(s.Phase==PuzzlePhase.Ready&&actions++<20){var h=FuelState.Hint(s);Check(h.remaining>=0,"Solvable hint");if(h.refuelCan>=0)Check(s.Refuel(h.refuelCan),"Refuel hint");else Trip(s,h.crew);}
   Check(s.Phase==PuzzlePhase.Completed&&s.Crossings==9&&s.Fuel.Liters==0&&s.Fuel.UsedCans==3&&s.DeliveredCount==6,"All people and empty cans delivered on zero");
   s.Reset();Trip(s,"A");Trip(s,"A");Trip(s,"A");Check(FuelState.Hint(s).remaining==-1&&!s.Refuel(0),"Stranded without accessible fuel");Check(s.Undo()&&s.Fuel.Liters==1,"Undo stranding");s.Reset();Check(!s.CanUndo&&s.Fuel.Liters==3&&s.Fuel.UsedCans==0,"Reset fuel and cans");
   Trip(s,"A","F1");Check(s.Refuel(0)&&s.Fuel.Liters==5,"Early refill");Trip(s,"A");Trip(s,"A","F2");Check(s.Refuel(1)&&s.Fuel.Liters==6,"Exact full tank");
   var state=new FuelState();state.Refuel(0);Check(state.Liters==6&&!state.CanRefuel(s,1),"Overflow prevented");
   Check(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/PickyBoat.asset"))==3,"Previous hint regression");
   Directory.CreateDirectory("work/fuel-crisis-verification");File.WriteAllText("work/fuel-crisis-verification/models.txt","PASS: initial/empty/cargo capacity, fuel consumption, zero arrival, blocked zero departure, refuel dock/location/overflow/reuse, undo refuel and trip, reset, stranded hint, nine-trip solution, both empty cans delivered, previous solver regression.");
  }
  public static void Runtime()
  {
   var g=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();Check(g!=null&&g.Puzzle.fuelCrisis,"Fuel level active");var keys=new[]{g.definition.CompletionKey,CrossingRecords.Key(g.definition)};var exists=Array.ConvertAll(keys,PlayerPrefs.HasKey);var values=Array.ConvertAll(keys,k=>PlayerPrefs.GetInt(k));bool prior=AdService.Instance.SimulateUnavailable;
   try{
    Check(g.Paused,"Opening rules");g.ReplayNormally();Physics.SyncTransforms();
    foreach(var p in g.people){var v=g.levelCamera.WorldToViewportPoint(p.transform.TransformPoint(0,p.isCargo?.6f:1.15f,0));Check(v.x>.03f&&v.x<.97f&&v.y>.03f&&v.y<.97f,"Visible "+p.id);Check(Physics.Raycast(g.levelCamera.ViewportPointToRay(v),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==p,"Clickable "+p.id);}
    g.Tick(100);Check(g.Session.Fuel.Liters==3,"Free planning");AdService.Instance.SimulateUnavailable=true;
    for(int n=0;n<20&&g.Phase==PuzzlePhase.Ready;n++){var h=CrossingHints.For(g);Check(h.remaining>=0,"Live hint");if(h.refuelCan>=0){g.Refuel(h.refuelCan);continue;}foreach(var id in h.crew){g.TapPerson(id);g.Tick(1);}Check(g.CanGo,"GO");g.PrimaryAction();g.Tick(1);g.Tick(4);g.Tick(1);g.hud.Refresh();}
    Check(g.Phase==PuzzlePhase.Completed&&g.Crossings==9&&g.Session.Fuel.Liters==0,"Live nine-trip win");Check(Array.Find(g.people,p=>p.id=="F1").badge.text.Contains("EMPTY"),"Empty can visual");File.WriteAllText("work/fuel-crisis-verification/runtime.txt","PASS: rules, visible/clickable characters and cans, free planning, fuel-aware hints/refueling controls, live nine-crossing win and empty can labels.");
   }finally{AdService.Instance.SimulateUnavailable=prior;for(int i=0;i<keys.Length;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();}
  }
 }
}

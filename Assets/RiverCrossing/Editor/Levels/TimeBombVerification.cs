using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
 public static class TimeBombVerification
 {
  static void Check(bool value,string message){if(!value)throw new Exception(message);}
  static BridgeSession New()=>new BridgeSession(new[]{1,2,5,10,0},21,names:new[]{"Scout","Engineer","Guard","Veteran","Bomb"},timeBomb:true);
  static void Trip(BridgeSession s,params int[] crew){foreach(int i in crew)Check(s.Toggle(i),"Select crew");Check(s.Begin()&&s.Finish(),"Resolve trip");}
  public static void Models()
  {
   var s=New();Check(!s.Begin(),"No empty trip");s.Toggle(4);Check(!s.Begin(),"Bomb cannot cross alone");s.Toggle(0);Check(!s.Begin(),"Scout cannot carry bomb");s.Toggle(0);s.Toggle(1);Check(s.CanGo&&!s.Toggle(2)&&s.SelectedMinutes==2,"Engineer plus bomb uses both slots and two minutes");Check(s.Begin()&&s.Finish(),"Bomb trip");Check(s.RightMask==18&&s.UsedMinutes==2,"Bomb arrives with engineer");Check(!s.Toggle(0),"Torch bank enforced");Check(s.Undo()&&s.RightMask==0&&s.UsedMinutes==0,"Undo restores cargo and fuse");
   Check(BridgeSession.Plan(0,0,s.Times,timeBomb:true).minutes==21,"21 minute optimum");
   for(int n=0;n<12&&s.Phase==PuzzlePhase.Ready;n++){var p=BridgeSession.Plan(s.RightMask,s.TorchBank,s.Times,timeBomb:true);Check(p.crew!=0&&p.minutes<=s.Remaining,"Hint fits fuse");for(int i=0;i<5;i++)if((p.crew&(1<<i))!=0)s.Toggle(i);Check(s.Begin()&&s.Finish(),"Hint trip");}
   Check(s.Phase==PuzzlePhase.Completed&&s.UsedMinutes==21&&s.Crossings==7&&s.RightMask==31,"Exact deadline success includes bomb");
   s.Reset();Trip(s,3);Trip(s,3);Trip(s,0);Check(s.Phase==PuzzlePhase.Failed,"Deadline without all cargo fails");Check(s.Undo()&&s.UsedMinutes==20,"Undo deadline failure");Trip(s,1);Check(s.Phase==PuzzlePhase.Failed,"Over deadline fails");s.Reset();Check(s.Remaining==21&&s.RightMask==0&&!s.CanUndo,"Reset clears history");
   Check(BridgeSession.Plan(0,0).minutes==15,"Original bridge regression");Check(BridgeSession.Plan(0,0,new[]{1,3,6,8,12}).minutes==29,"Five traveler regression");Check(BridgeSession.Plan(0,0,new[]{1,1,1,1,1},new[]{85,55,70,120,50},140).minutes==9,"Weight bridge regression");
   Directory.CreateDirectory("work/time-bomb-verification");File.WriteAllText("work/time-bomb-verification/models.txt","PASS: bomb escort/capacity, torch bank, exact 21-minute seven-trip solution, hint route, timeout, undo, reset, previous bridge solvers.");
  }
  [MenuItem("River Crossing/Levels/Verify Time Bomb Models")]
  public static void Run()=>Models();
  public static void Runtime()
  {
   var game=UnityEngine.Object.FindFirstObjectByType<BridgeController>();Check(game!=null&&game.Session.TimeBomb,"Level 43 active");
   string[] keys={game.definition.CompletionKey,CrossingRecords.Key(game.definition)};var exists=Array.ConvertAll(keys,PlayerPrefs.HasKey);var values=Array.ConvertAll(keys,k=>PlayerPrefs.GetInt(k));
   try{
    Check(game.Paused,"Opening rules pause game");game.ReplayNormally();game.Tick(100);Check(game.Session.UsedMinutes==0,"Planning time is free");
    Physics.SyncTransforms();foreach(var p in game.people){var point=p.transform.TransformPoint(0,p.isCargo?.65f:1.15f,0);var viewport=game.levelCamera.WorldToViewportPoint(point);Check(viewport.x>.03f&&viewport.x<.97f&&viewport.y>.03f&&viewport.y<.97f,"Actor visible: "+p.id);Check(Physics.Raycast(game.levelCamera.ViewportPointToRay(viewport),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==p,"Actor clickable: "+p.id);}
    game.TapPerson(4);game.Tick(1);Check(!game.CanGo,"Bomb alone blocked in UI");game.TapPerson(1);game.Tick(1);Check(game.CanGo,"Engineer enables GO");game.PrimaryAction();game.Tick(10);game.Undo();Check(game.Session.RightMask==0&&game.Session.Remaining==21,"Runtime undo restores bomb");
    for(int n=0;n<10&&game.Phase==PuzzlePhase.Ready;n++){var hint=game.Hint();Check(hint.crew!=null,"Runtime hint route");foreach(var id in hint.crew){game.TapPerson(Array.IndexOf(game.Session.Ids,id));game.Tick(1);}Check(game.CanGo,"Hint GO");game.PrimaryAction();game.Tick(12);game.hud.Refresh();}
    Check(game.Phase==PuzzlePhase.Completed&&game.Session.UsedMinutes==21&&game.Session.Crossings==7,"Runtime solution");Check(game.people[4].badge.text=="DISARMED","Bomb disarmed visual");
    File.WriteAllText("work/time-bomb-verification/runtime.txt","PASS: opening rules, visible/clickable actors, free planning, bomb selection, cargo animation, undo, seven-trip hint solution, disarmed visual.");
   }finally{for(int i=0;i<keys.Length;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();}
  }
 }
}

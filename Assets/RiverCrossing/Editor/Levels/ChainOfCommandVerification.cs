using System;
using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using RiverCrossing.Ads;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
 public static class ChainOfCommandVerification
 {
  static void Check(bool value,string message){if(!value)throw new Exception(message);}
  static void Trip(PopulationCrossingSession s,params string[] crew){foreach(var id in crew)Check(s.Toggle(id),"Board "+id);Check(s.BeginTrip()&&s.FinishTrip(),"Trip");}
  [MenuItem("River Crossing/Levels/Verify Chain of Command Models")]
  public static void Models()
  {
   var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ChainOfCommand.asset");var s=d.CreateSession();string[] ids={"General","Colonel","Sergeant","Private","Radio"};
   for(int mask=0;mask<32;mask++){var present=new List<string>();for(int i=0;i<5;i++)if((mask&(1<<i))!=0)present.Add(ids[i]);bool unsafeBank=(mask&17)==0&&BridgeSession.Count(mask&14)>1;Check((d.commandSupervision.Failure(present)!=null)==unsafeBank,"All bank subsets");}
   Check(!s.BeginTrip(),"Empty blocked");s.Toggle("Radio");Check(!s.CanGo,"Radio cannot row");s.Toggle("General");Check(!s.Toggle("Colonel"),"Two slots");Check(s.BeginTrip()&&s.FinishTrip()&&s.Phase==PuzzlePhase.Failed,"Radio aboard does not protect departure bank");Check(s.Undo()&&s.DeliveredCount==0,"Undo unsafe departure");
   Trip(s,"Colonel","Sergeant");Check(s.Phase==PuzzlePhase.Failed,"Unsafe destination");s.Undo();
   foreach(var crew in new[]{new[]{"General","Colonel"},new[]{"General"},new[]{"General","Sergeant"},new[]{"Colonel"},new[]{"Colonel","Private"},new[]{"Colonel"},new[]{"Colonel","Radio"}}){Trip(s,crew);Check(s.Phase!=PuzzlePhase.Failed,"Published safe route");}
   Check(s.Phase==PuzzlePhase.Completed&&s.Crossings==7&&s.DeliveredCount==5,"Everyone and radio finish");Check(CrossingHints.Minimum(d)==7,"Seven-trip optimum");s.Reset();Check(!s.CanUndo&&s.DeliveredCount==0,"Reset");
   foreach(var pair in new[]{("PickyBoat",3),("FuelCrisis",9),("MadKingsCourt",7)})Check(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Existing hints regression");
   Directory.CreateDirectory("work/command-verification");File.WriteAllText("work/command-verification/models.txt","PASS: all 32 bank subsets, General/radio protection, lone soldiers, radio capacity and non-rower, departure/arrival failure, undo/reset, seven-trip route and optimum, prior-level regressions.");
  }
  public static void Runtime()
  {
   var g=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();Check(g!=null&&g.Puzzle.HasCommandSupervision,"Level 46");var keys=new[]{g.definition.CompletionKey,CrossingRecords.Key(g.definition)};var exists=Array.ConvertAll(keys,PlayerPrefs.HasKey);var values=Array.ConvertAll(keys,k=>PlayerPrefs.GetInt(k));bool prior=AdService.Instance.SimulateUnavailable;
   try{
    Check(g.Paused,"Opening rules");g.ReplayNormally();Physics.SyncTransforms();foreach(var p in g.people){var v=g.levelCamera.WorldToViewportPoint(p.transform.TransformPoint(0,p.isCargo?.6f:1.15f,0));Check(v.x>.03f&&v.x<.97f&&v.y>.03f&&v.y<.97f,"Visible "+p.id);Check(Physics.Raycast(g.levelCamera.ViewportPointToRay(v),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==p,"Clickable "+p.id);}
    g.TapPerson("Radio");g.Tick(1);Check(!g.CanGo,"Radio alone blocked");g.TapPerson("General");g.Tick(1);Check(g.CanGo&&g.Session.Aboard[0]=="General","Cargo-first rower ordering");g.PrimaryAction();g.Tick(1);g.Tick(4);g.Tick(1);Check(g.Phase==PuzzlePhase.Failed,"Unsafe crossing detected");g.Undo();Check(g.Phase==PuzzlePhase.Ready&&g.Crossings==0,"Runtime undo recovery");
    AdService.Instance.SimulateUnavailable=true;for(int n=0;n<12&&g.Phase==PuzzlePhase.Ready;n++){var h=CrossingHints.For(g);Check(h.crew!=null,"Live hint");foreach(var id in h.crew){g.TapPerson(id);g.Tick(1);}Check(g.CanGo,"Hint GO");g.PrimaryAction();g.Tick(1);g.Tick(4);g.Tick(1);g.hud.Refresh();}
    Check(g.Phase==PuzzlePhase.Completed&&g.Crossings==7&&g.DeliveredCount==5,"Live seven-trip win");Check(g.hud.GetComponent<UIDocument>().rootVisualElement.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars");File.WriteAllText("work/command-verification/runtime.txt","PASS: rules, visible/clickable soldiers/radio, radio-first boarding, departure failure, undo, live seven-trip hint victory with radio and three stars.");
   }finally{AdService.Instance.SimulateUnavailable=prior;for(int i=0;i<keys.Length;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();}
  }
 }
}

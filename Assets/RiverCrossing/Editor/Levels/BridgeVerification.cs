using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
 public static class BridgeVerification
 {
  static BridgeController game; static LevelRenderCapture capture; static int step; static double due; static bool background;
  static string[] keys; static int[] values; static bool[] exists;
  static void Require(bool value,string message){if(!value)throw new Exception(message);}
  static void ModelTrip(BridgeSession s,params int[] crew){foreach(int i in crew)Require(s.Toggle(i),"Select valid crew");Require(s.Begin()&&s.Finish(),"Crossing resolves");}
  static void Models()
  {
   var s=new BridgeSession();Require(!s.Begin(),"Empty bridge cannot cross");Require(s.Toggle(0)&&s.Toggle(1)&&!s.Toggle(2),"Capacity two");Require(s.SelectedMinutes==2,"Slower person sets cost");s.Begin();s.Finish();Require(!s.Toggle(2)&&s.TorchBank==1,"Torch bank enforced");Require(s.Undo()&&s.UsedMinutes==0&&s.RightMask==0,"Undo restores torch, people and battery");
   ModelTrip(s,0,1);ModelTrip(s,0);ModelTrip(s,2,3);ModelTrip(s,1);ModelTrip(s,0,1);Require(s.Phase==PuzzlePhase.Completed&&s.UsedMinutes==15,"15-minute optimum");Require(BridgeSession.Plan(0,0).minutes==15,"Solver optimum");
   s.Reset();ModelTrip(s,0,3);ModelTrip(s,0);ModelTrip(s,0,2);ModelTrip(s,0);ModelTrip(s,0,1);Require(s.Phase==PuzzlePhase.Completed&&s.Remaining==0,"Exactly 17 succeeds");
   s.Reset();ModelTrip(s,3);ModelTrip(s,3);ModelTrip(s,0,1);Require(s.Phase==PuzzlePhase.Failed&&s.Remaining==0&&s.Undo()&&s.UsedMinutes==16,"Over budget fails and undo recovers");
   s.Reset();ModelTrip(s,3);ModelTrip(s,3);ModelTrip(s,0);Require(s.Phase==PuzzlePhase.Failed,"17 minutes without everyone across fails");
  }
  [MenuItem("River Crossing/Levels/Verify Bridge and Torch")]
  public static void Run()
  {
   if(!EditorApplication.isPlaying)return;game=UnityEngine.Object.FindFirstObjectByType<BridgeController>();if(game==null)return;
   Directory.CreateDirectory("work/bridge-verification");File.WriteAllText("work/bridge-verification/result.txt","RUNNING");
   keys=new[]{game.definition.CompletionKey,CrossingRecords.Key(game.definition)};values=new int[2];exists=new bool[2];for(int i=0;i<2;i++){exists[i]=PlayerPrefs.HasKey(keys[i]);values[i]=PlayerPrefs.GetInt(keys[i]);}
   background=Application.runInBackground;Application.runInBackground=true;game.enabled=false;
   try{Models();Require(game.Paused,"Opening rules pause the level");Require(game.environment.night,"Night environment"); Physics.SyncTransforms(); foreach(var person in game.people){var point=person.transform.TransformPoint(0,1.15f,0);var screen=game.levelCamera.WorldToViewportPoint(point);Require(screen.x>.03f&&screen.x<.97f,"Person fits screen: "+person.id);Require(Physics.Raycast(game.levelCamera.ViewportPointToRay(screen),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==person,"Person clickable: "+person.id);}capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>());step=0;due=EditorApplication.timeSinceStartup+1;EditorApplication.update+=Tick;}catch(Exception e){End(e);}
  }
  static void Board(params int[] crew){foreach(int i in crew){game.TapPerson(i);game.Tick(1);}Require(game.CanGo,"Staging allows GO");}
  static void Trip(params int[] crew){Board(crew);game.PrimaryAction();game.Tick(10);game.hud.Refresh();}
  static void Save(string name){capture.Save("work/bridge-verification/"+name+".png");}
  static void Tick()
  {
   EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();if(EditorApplication.timeSinceStartup<due)return;
   try{
    switch(step++){
     case 0:Save("opening");game.ReplayNormally();game.hud.Refresh();break;
     case 1:Save("ready");Board(0,1);Require(game.Session.UsedMinutes==0&&game.Session.TorchBank==0,"Selection waits for GO");game.Tick(100);Require(game.Session.UsedMinutes==0,"Planning consumes no battery");game.hud.Refresh();break;
     case 2:Save("selected");game.PrimaryAction();game.Tick(1);var p=game.people[0].transform.position;game.SetPaused(true);game.Tick(10);Require(game.people[0].transform.position==p,"Pause freezes walking");game.SetPaused(false);Require(Vector3.Distance(game.torch.position,game.people[0].Character.rightArm.Find("Hand").position)<.2f,"Torch carried");game.hud.Refresh();break;
     case 3:Save("crossing");game.Tick(10);Require(game.Session.UsedMinutes==2,"Pair costs two");Board(0);game.PrimaryAction();game.Tick(1);Require(game.people[0].transform.forward.x<-.9f,"Return faces left");game.hud.Refresh();break;
     case 4:Save("return");game.Tick(10);game.Undo();Require(game.Session.UsedMinutes==2&&game.Session.TorchBank==1,"Runtime undo restores battery and torch");game.ReplayNormally();PlayerPrefs.DeleteKey(keys[1]);for(int n=0;n<10&&game.Phase!=PuzzlePhase.Completed;n++){var hint=game.Hint();Require(hint.crew!=null,"Hint route exists");Trip(Array.ConvertAll(hint.crew,id=>id[0]-'A'));}Require(game.Phase==PuzzlePhase.Completed&&game.Session.UsedMinutes==15&&CrossingRecords.Best(game.definition)==15,"Hint solution and minute record");game.hud.Refresh();break;
     case 5:Save("completion");game.StartChallenge();Trip(0,3);Trip(0);Trip(0,2);Trip(0);Trip(0,1);Require(game.Phase==PuzzlePhase.Completed&&game.Session.UsedMinutes==17&&CrossingRecords.Best(game.definition)==15,"17 accepted without overwriting better record");break;
     case 6:game.ReplayNormally();Trip(3);Trip(3);Require(game.Hint().crew==null,"Impossible battery state recommends undo");Trip(0,1);Require(game.Phase==PuzzlePhase.Failed,"Runtime depleted battery");game.hud.Refresh();break;
     case 7:Save("failure");game.Undo();Require(game.Phase==PuzzlePhase.Ready&&game.Session.UsedMinutes==16,"Recover failure with undo");End(null);return;
    }due=EditorApplication.timeSinceStartup+.8;
   }catch(Exception e){End(e);}
  }
  static void End(Exception error){EditorApplication.update-=Tick;capture?.Dispose();capture=null;for(int i=0;i<2;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();Application.runInBackground=background;game.ReplayNormally();game.enabled=true;File.WriteAllText("work/bridge-verification/result.txt",error==null?"PASS: capacity, torch bank, slower-person cost, 15-minute hints, exact 17-minute success, depleted battery, undo, staging, planning time, pause, torch carrying, return facing, minute records, challenge and opening rules. Player preferences restored.":"FAIL: "+error);if(error!=null)Debug.LogException(error);}
 }
}



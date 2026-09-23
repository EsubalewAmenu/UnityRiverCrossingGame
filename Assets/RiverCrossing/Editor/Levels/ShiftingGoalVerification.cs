using System;
using System.Collections.Generic;
using System.IO;
using RiverCrossing.Ads;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class ShiftingGoalVerification
    {
        const string Folder="work/shifting-goal-verification/";
        static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Shifting Goal Models")]
        public static void Models()
        {
            Directory.CreateDirectory(Folder);
            var seen=new HashSet<int>();var triggers=new HashSet<int>();var q=new Queue<(int mask,int bank)>();q.Enqueue((0,0));
            while(q.Count>0){var n=q.Dequeue();if(!seen.Add(n.mask|(n.bank<<8)))continue;foreach(var next in ShiftingGoalState.Moves(n.mask,n.bank)){if(ShiftingGoalState.Count(next.mask)>=4)triggers.Add(next.mask);else q.Enqueue((next.mask,next.bank));}}
            int outcomes=0;var storm=new ShiftingGoalState(17);
            foreach(int right in triggers){var pairs=ShiftingGoalState.SafePairs(right);Check(pairs.Count>0,"Safe pair available");foreach(int pair in pairs){Check(storm.Solve(right^pair,1,true).remaining>0,"Every outcome solvable");outcomes++;}}
            Check(triggers.Count==37&&outcomes==186,"Matches independent enumeration");
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ShiftingGoal.asset");
            for(int seed=0;seed<100;seed++)Check(new ShiftingGoalState(seed).Solve(0,0,false).remaining==11,"11-trip optimum across seeds");
            var s=d.CreateSession();Check(!s.BeginTrip(),"No empty crossing");s.Toggle("M1");s.BeginTrip();s.FinishTrip();Check(s.Phase==PuzzlePhase.Failed&&!s.Storm.Pending&&!s.Storm.Used,"Unsafe trip fails before storm");s.Reset();
            int events=0;
            for(int i=0;i<11;i++)
            {
                var h=s.Storm.Hint(s);foreach(string id in h.crew)Check(s.Toggle(id),"Board hint");Check(s.BeginTrip()&&s.FinishTrip(),"Execute hint");
                if(s.Storm.Pending){events++;int pair=s.Storm.ReturnedMask,mask=ShiftingGoalState.Mask(s);Check(s.BoatBank==RiverBank.Right&&!s.CanGo&&!s.CanUndo,"Warning locks gameplay");Check(!s.Toggle("M1")&&!s.FinishTrip(),"Storm input lock");Check(s.ResolveStorm()&&s.BoatBank==RiverBank.Right&&ShiftingGoalState.Mask(s)==(mask^pair),"Exactly two returned without boat");Check(!s.ResolveStorm(),"Storm cannot repeat");Check(s.Undo()&&!s.Storm.Used,"Undo storm crossing");foreach(string id in h.crew)s.Toggle(id);s.BeginTrip();s.FinishTrip();Check(s.Storm.ReturnedMask==pair,"Undo cannot reroll");s.ResolveStorm();}
                Check(s.Phase!=PuzzlePhase.Failed,"Safe route");
            }
            Check(events==1&&s.Crossings==11&&s.Phase==PuzzlePhase.Completed,"One storm and 11-trip victory");s.Reset();Check(!s.Storm.Used&&!s.Storm.Pending&&!s.CanUndo&&s.Crossings==0,"Reset");
            Check(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ADifferentBoat.asset"))==9,"Level6 regression");
            Check(new IslandSession(true).Hint().remaining==15,"Level47 regression");
            File.WriteAllText(Folder+"models.txt","PASS: 37 trigger states, all 186 safe outcomes solvable, 100 seeds optimal in 11 trips; unsafe arrival, single storm, input locks, boat unchanged, undo replay, reset, Levels 6 and 47 regressions.");
        }
        static PopulationCrossingController game;static LevelRenderCapture capture;static int stage;static double due;
        static bool background,ads;static string[] keys;static int[] values;static bool[] exists;
        [MenuItem("River Crossing/Levels/Verify Shifting Goal Runtime")]
        public static void Runtime()
        {
            if(!EditorApplication.isPlaying)return;
            game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();Check(game.Puzzle.shiftingGoal,"Level48 open");
            keys=new[]{game.definition.CompletionKey,CrossingRecords.Key(game.definition)};exists=Array.ConvertAll(keys,PlayerPrefs.HasKey);values=Array.ConvertAll(keys,k=>PlayerPrefs.GetInt(k));
            background=Application.runInBackground;Application.runInBackground=true;ads=AdService.Instance.SimulateUnavailable;AdService.Instance.SimulateUnavailable=true;game.enabled=false;
            capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);stage=0;due=EditorApplication.timeSinceStartup+3;File.WriteAllText(Folder+"runtime.txt","RUNNING");EditorApplication.update+=Tick;
        }
        static void Cross()
        {
            var h=CrossingHints.For(game);Check(h.crew!=null,"Live hint");foreach(var id in h.crew){game.TapPerson(id);game.Tick(1);}Check(game.CanGo,"Legal hint boarding");game.PrimaryAction();game.Tick(1);game.Tick(10);game.Tick(1);game.hud.Refresh();
        }
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();if(EditorApplication.timeSinceStartup<due)return;
            try
            {
                if(stage==0){Check(game.Paused,"Opening rules");capture.Save(Folder+"rules.png");game.ReplayNormally();game.hud.Refresh();}
                if(stage==1){capture.Save(Folder+"gameplay.png");Physics.SyncTransforms();foreach(var p in game.people){var v=game.levelCamera.WorldToViewportPoint(p.transform.TransformPoint(0,1.15f,0));Check(v.x>0&&v.x<1&&v.y>0&&v.y<1,"Visible "+p.id);Check(Physics.Raycast(game.levelCamera.ViewportPointToRay(v),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==p,"Clickable "+p.id);}for(int i=0;i<10&&!game.Session.Storm.Pending;i++)Cross();Check(game.Animation==FerryAnimation.StormWarning,"Warning before return");}
                if(stage==2){capture.Save(Folder+"storm-warning.png");Check(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Label>("storm-status").text.Contains(game.Session.Storm.PairNames),"Named storm pair");game.SetPaused(true);game.Tick(20);Check(game.Animation==FerryAnimation.StormWarning,"Pause freezes storm");game.SetPaused(false);game.Tick(3);game.Tick(1);game.hud.Refresh();}
                if(stage==3){capture.Save(Folder+"storm-return.png");game.Tick(3);Check(game.Session.Storm.Used&&game.Animation==FerryAnimation.Idle,"Storm resolved");game.hud.Refresh();}
                if(stage==4){capture.Save(Folder+"after-storm.png");for(int i=0;i<12&&game.Phase==PuzzlePhase.Ready;i++)Cross();Check(game.Phase==PuzzlePhase.Completed&&game.Crossings==11,"Live 11-trip finish");game.hud.Refresh();}
                if(stage==5){capture.Save(Folder+"completion.png");Check(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars");File.WriteAllText(Folder+"runtime.txt","PASS: opening rules, all eight travellers visible/clickable, warning naming pair, pause, animated return, hint adaptation, 11-trip three-star finish.");Cleanup();return;}
                stage++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText(Folder+"runtime.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=ads;for(int i=0;i<keys.Length;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

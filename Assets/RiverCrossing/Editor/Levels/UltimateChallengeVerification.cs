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
    public static class UltimateChallengeVerification
    {
        const string Folder="work/ultimate-verification/";
        static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Ultimate Challenge Models")]
        public static void Models()
        {
            Directory.CreateDirectory(Folder);var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/UltimateChallenge.asset");
            var s=d.CreateSession();Check(CrossingHints.Minimum(d)==9,"Nine-crossing minimum");Check(!s.CanGo,"Empty boat");
            s.Toggle("W2");s.Toggle("W3");Check(!s.CanGo,"Unskilled wives cannot row");s.Reset();s.Toggle("W1");Check(s.CanGo,"W1 rows alone");s.Reset();
            s.Toggle("H1");Check(s.BeginTrip()&&s.FinishTrip()&&s.Phase==PuzzlePhase.Failed,"Jealousy remains active with weights");Check(s.Undo()&&s.Crossings==0,"Undo unsafe bank");
            s.Toggle("H1");s.Toggle("H2");s.Toggle("H3");Check(s.AboardWeightKg==240&&s.CanGo&&!s.Toggle("H4"),"Three husbands fit exactly; fourth rejected");s.Reset();
            string[][] route={new[]{"H1","W1"},new[]{"H1"},new[]{"H1","H2","W2"},new[]{"H2","W2"},new[]{"H2","H3","H4"},new[]{"W1"},new[]{"W1","W2"},new[]{"W1"},new[]{"W1","W3","W4"}};
            foreach(var crew in route){foreach(string id in crew)Check(s.Toggle(id),"Board independent route");Check(s.BeginTrip()&&s.FinishTrip()&&s.Phase!=PuzzlePhase.Failed,"Independent route legal");}
            Check(s.Phase==PuzzlePhase.Completed&&s.Crossings==9&&!s.TimerExpired,"Exact-limit win");s.Reset();
            for(int i=0;i<9;i++){s.Toggle("W1");Check(s.BeginTrip()&&s.FinishTrip(),"Wasteful safe crossing");}
            Check(s.Phase==PuzzlePhase.Failed&&s.TimerExpired&&s.FailureReason==d.tripLimitFailure,"Nine-trip incomplete failure");Check(!s.BeginTrip()&&s.Undo()&&s.TripsRemaining==1&&!s.TimerExpired,"Undo restores last trip");s.Reset();Check(!s.CanUndo&&s.TripsRemaining==9,"Reset budget");
            Check(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/JealousyIntensifies.asset"))==9,"Level15 regression");
            LyingGuardsVerification.Models();File.WriteAllText(Folder+"models.txt","PASS: independent nine-trip solution; solver optimum; rowing restrictions; jealousy with weights; 240kg load; capacity; exact-limit win; exhausted limit failure; undo/reset; Levels15,48,49 regressions.");
        }
        static PopulationCrossingController game;static LevelRenderCapture capture;static int stage;static double due;
        static bool background,ads;static string[] keys;static int[] values;static bool[] exists;
        [MenuItem("River Crossing/Levels/Verify Ultimate Challenge Runtime")]
        public static void Runtime()
        {
            if(!EditorApplication.isPlaying)return;
            game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();Check(game.Puzzle.levelNumber==50,"Level50 open");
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
                if(stage==1){capture.Save(Folder+"gameplay.png");Physics.SyncTransforms();foreach(var p in game.people){var v=game.levelCamera.WorldToViewportPoint(p.transform.TransformPoint(0,1.15f,0));Check(v.x>0&&v.x<1&&v.y>0&&v.y<1,"Visible "+p.id);Check(Physics.Raycast(game.levelCamera.ViewportPointToRay(v),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==p,"Clickable "+p.id);}for(int i=0;i<9;i++){game.TapPerson("W1");game.Tick(1);game.PrimaryAction();game.Tick(1);game.Tick(10);game.Tick(1);}game.hud.Refresh();Check(game.Phase==PuzzlePhase.Failed&&game.Session.TimerExpired,"Runtime limit failure");}
                if(stage==2){capture.Save(Folder+"limit.png");game.Undo();Check(game.Session.TripsRemaining==1&&game.Phase==PuzzlePhase.Ready,"Runtime undo");game.ReplayNormally();for(int i=0;i<9;i++)Cross();Check(game.Phase==PuzzlePhase.Completed&&game.Crossings==9,"Live nine-trip finish");}
                if(stage==3){capture.Save(Folder+"completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Check(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars");Check(root.Q<Button>("next-level")==null&&!game.HasNextLevel,"Final level has no broken next link");File.WriteAllText(Folder+"runtime.txt","PASS: opening rules; eight clickable travellers; nine-trip failure; undo budget restore; live hint solution in nine crossings; three stars; final-level completion.");Cleanup();return;}
                stage++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText(Folder+"runtime.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=ads;for(int i=0;i<keys.Length;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

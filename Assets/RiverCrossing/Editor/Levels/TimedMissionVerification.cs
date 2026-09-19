using System;
using System.IO;
using RiverCrossing.Ads;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class TimedMissionVerification
    {
        static bool background; static int step; static double due; static AsyncOperation loading;
        static PopulationCrossingController game; static UIDocument ui; static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level22","RiverCrossing.Progress.Level22.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        [MenuItem("River Crossing/Levels/Verify Timed Mission")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            Directory.CreateDirectory("work/timed-mission-verification");File.WriteAllText("work/timed-mission-verification/result.txt","RUNNING");
            VerifySessions();background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level21_TimedMission");step=0;due=0;EditorApplication.update+=Tick;
        }
        static void VerifySessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TimedMission.asset");
            Require(d.maxTrips==11&&CrossingHints.Minimum(d)==11,"Minimum and budget 11");
            var s=d.CreateSession();Require(!s.BeginTrip(),"No empty trip");s.Toggle("A1");s.Toggle("A2");Require(!s.Toggle("A3"),"Capacity two");s.Toggle("A1");s.Toggle("A2");Require(s.TripsRemaining==11,"Boarding consumes no trips");
            string[][] route={new[]{"A1","A2"},new[]{"A1"},new[]{"A1","A3"},new[]{"A1"},new[]{"S1","S2"},new[]{"S1","A2"},new[]{"S1","S3"},new[]{"A3"},new[]{"A1","A2"},new[]{"A1"},new[]{"A1","A3"}};
            foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Safe solution step");}
            Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==11&&!s.TimerExpired,"Final trip wins");
            s.Reset();for(int i=0;i<11;i++)Trip(s,new[]{"A1","A2"});Require(s.Phase==PuzzlePhase.Failed&&s.TimerExpired&&!s.CanGo,"Trip 11 expires");
            Require(s.Undo()&&s.Crossings==10&&s.TripsRemaining==1&&!s.TimerExpired,"Undo restores timer");s.Reset();Require(s.TripsRemaining==11&&!s.CanUndo,"Reset restores mission");
            Trip(s,new[]{"S1"});Require(s.Phase==PuzzlePhase.Failed&&!s.TimerExpired,"Spy left outnumbered");
            var unlimited=UnityEngine.Object.Instantiate(d);unlimited.maxTrips=0;s=unlimited.CreateSession();for(int i=0;i<12;i++)Trip(s,new[]{"A1","A2"});Require(s.Phase==PuzzlePhase.Ready,"Unlimited levels unaffected");UnityEngine.Object.DestroyImmediate(unlimited);
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(EditorApplication.timeSinceStartup<due)return;
            try
            {
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();ui=game.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,ui,1560,720);}
                if(step==1){Trip(game.Session,new[]{"A1","A2"});Trip(game.Session,new[]{"A1","A2"});var blocked=CrossingHints.For(game);Require(blocked.crew==null&&blocked.remaining==11,"Hint respects remaining budget");game.Session.Reset();game.hud.Refresh();Require(AdService.Instance.BannerPixels>0,"Rules retain banner");capture.Save("work/timed-mission-verification/rules.png");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/timed-mission-verification/header.png");var root=ui.rootVisualElement;var heading=root.Q(className:"level-heading").worldBound;Require(heading.xMin>=root.Q<Button>("home-level").worldBound.xMax,"Header clears Home");Require(heading.xMax<=root.Q(className:"utilities").worldBound.xMin,"Header clears tools");AdService.Instance.SimulateUnavailable=true;for(int n=0;n<30&&game.Phase!=PuzzlePhase.Completed;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Solution available");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}game.hud.Refresh();Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==11,"Completed on trip 11");}
                if(step==3){var root=ui.rootVisualElement;var card=root.Q("puzzle-complete");Require(AdService.Instance.BannerPixels>0,"Completion retains banner");Require(card.worldBound.yMin>=root.Q(className:"tutorial-overlay").worldBound.yMin,"Card below banner");var buttons=card.Q(className:"completion-actions").Query<Button>().ToList();Require(Mathf.Abs(buttons[0].worldBound.y-buttons[1].worldBound.y)<2,"Two columns");Require(card.worldBound.yMax<=root.worldBound.yMax,"Completion fits screen");capture.Save("work/timed-mission-verification/completion.png");File.WriteAllText("work/timed-mission-verification/result.txt","PASS: minimum 11; win on trip 11; expiry on unfinished trip 11; undo/reset; unsafe bank; unlimited regression; live controller and UI completion.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/timed-mission-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Cleanup(){EditorApplication.update-=Tick;Application.runInBackground=background;capture?.Dispose();AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

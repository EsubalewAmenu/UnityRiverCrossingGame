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
    public static class MasterAndApprenticesVerification
    {
        static bool background; static int step; static double due; static AsyncOperation loading;
        static PopulationCrossingController game; static UIDocument ui; static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level23","RiverCrossing.Progress.Level23.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        [MenuItem("River Crossing/Levels/Verify Master and Apprentices")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            Directory.CreateDirectory("work/master-apprentices-verification");File.WriteAllText("work/master-apprentices-verification/result.txt","RUNNING");
            VerifySessions();background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level22_MasterAndApprentices");step=0;due=0;EditorApplication.update+=Tick;
        }
        static void VerifySessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MasterAndApprentices.asset");
            Require(d.maxTrips==0&&CrossingHints.Minimum(d)==13,"Minimum 13, no timer");
            var s=d.CreateSession();Require(!s.BeginTrip(),"No empty trip");s.Toggle("A1");s.Toggle("A2");Require(!s.CanGo&&!s.BeginTrip(),"Juniors cannot row");Require(!s.Toggle("M1"),"Capacity two");
            s.Reset();s.Toggle("A1");s.Toggle("SA");Require(s.CanGo&&s.Aboard[0]=="SA","Senior rows even when boarded second");s.Reset();
            string[][] route={new[]{"M1","A1"},new[]{"M1"},new[]{"SA","A2"},new[]{"SA"},new[]{"M1","M2"},new[]{"M1","A1"},new[]{"M1","SA"},new[]{"M1","A2"},new[]{"M1","M3"},new[]{"SA"},new[]{"SA","A1"},new[]{"M1"},new[]{"M1","A2"}};
            foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Safe solution step");}
            Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==13,"Thirteen-trip victory");
            s.Reset();Trip(s,new[]{"M1"});Require(s.Phase==PuzzlePhase.Failed,"Outnumbered departure fails");Require(s.Undo()&&s.Crossings==0&&s.DeliveredCount==0,"Undo recovers unsafe trip");
            s.Reset();Require(!s.CanUndo&&s.Crossings==0,"Reset clears history");

        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(EditorApplication.timeSinceStartup<due)return;
            try
            {
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();ui=game.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,ui,1560,720);}
                if(step==1){Require(AdService.Instance.BannerPixels>0,"Rules retain banner");capture.Save("work/master-apprentices-verification/rules.png");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/master-apprentices-verification/header.png");var root=ui.rootVisualElement;var heading=root.Q(className:"level-heading").worldBound;Require(heading.xMin>=root.Q<Button>("home-level").worldBound.xMax,"Header clears Home");Require(heading.xMax<=root.Q(className:"utilities").worldBound.xMin,"Header clears tools");AdService.Instance.SimulateUnavailable=true;for(int n=0;n<30&&game.Phase!=PuzzlePhase.Completed;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Solution available");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}game.hud.Refresh();Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==13,"Completed on trip 13");}
                if(step==3){var root=ui.rootVisualElement;var card=root.Q("puzzle-complete");Require(AdService.Instance.BannerPixels>0,"Completion retains banner");Require(card.worldBound.yMin>=root.Q(className:"tutorial-overlay").worldBound.yMin,"Card below banner");var buttons=card.Q(className:"completion-actions").Query<Button>().ToList();Require(Mathf.Abs(buttons[0].worldBound.y-buttons[1].worldBound.y)<2,"Two columns");Require(card.worldBound.yMax<=root.worldBound.yMax,"Completion fits screen");capture.Save("work/master-apprentices-verification/completion.png");File.WriteAllText("work/master-apprentices-verification/result.txt","PASS: minimum 13; junior rowing blocked; senior rows; capacity; safe solution; unsafe bank; undo/reset; live hints/controller complete in 13; landscape UI fits.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/master-apprentices-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Cleanup(){EditorApplication.update-=Tick;Application.runInBackground=background;capture?.Dispose();AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

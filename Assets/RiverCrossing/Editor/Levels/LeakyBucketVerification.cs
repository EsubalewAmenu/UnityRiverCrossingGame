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
    public static class LeakyBucketVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level26","RiverCrossing.Progress.Level26.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Leaky Bucket")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/leaky-bucket-verification");File.WriteAllText("work/leaky-bucket-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/leaky-bucket-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level25_LeakyBucket");step=0;due=0;deadline=EditorApplication.timeSinceStartup+90;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/LeakyBucket.asset");var s=d.CreateSession();
            Require(CrossingHints.Minimum(d)==3,"Three-trip optimum");Require(!s.BeginTrip(),"Cannot return without a potion");
            Require(!s.SelectDrain("A")&&!s.SelectDrain("You"),"Only aboard potions can drain");
            s.Toggle("A");s.Toggle("B");Require(!s.Toggle("C"),"Two-container capacity");Require(!s.CanGo,"Explicit selection required");
            Require(s.SelectDrain("A")&&s.CanGo,"Selection enables GO");s.Toggle("A");Require(s.Potion.Selected==null&&!s.CanGo,"Unloading clears selection");s.Toggle("A");s.SelectDrain("A");
            Require(s.Potion.Total==3,"Planning is free");s.BeginTrip();Require(!s.SelectDrain("B"),"Drain locked in transit");s.FinishTrip();Require(s.Potion.Power("A")==.5,"First half");
            s.Toggle("A");s.SelectDrain("A");s.BeginTrip();s.FinishTrip();Require(s.Potion.Power("A")==.25,"Return also halves");
            Require(s.Undo()&&s.Potion.Power("A")==.5&&s.Crossings==1&&s.BoatBank==RiverBank.Right,"Undo restores power and position");
            s.Toggle("A");s.SelectDrain("A");s.BeginTrip();s.FinishTrip();s.Toggle("A");s.Toggle("C");s.SelectDrain("A");s.BeginTrip();s.FinishTrip();
            Require(s.Phase==PuzzlePhase.Completed&&s.Potion.Total==2.125,"All three arrive above two");
            s.Reset();Require(s.Potion.Total==3&&s.Potion.Selected==null&&!s.CanUndo,"Reset clears depletion/history");
            s.Toggle("A");s.Toggle("B");s.SelectDrain("A");s.BeginTrip();s.FinishTrip();s.Toggle("B");s.SelectDrain("B");s.BeginTrip();s.FinishTrip();
            Require(s.Phase==PuzzlePhase.Ready&&s.Potion.Total==2,"Boundary is not premature failure");Require(PotionHints.Solve(d,s).crew==null,"Hint detects dead end at exactly two");
            s.Toggle("B");s.Toggle("C");s.SelectDrain("C");s.BeginTrip();s.FinishTrip();Require(s.Phase==PuzzlePhase.Failed,"Below target fails even when all delivered");Require(s.Undo()&&s.Potion.Total==2,"Failed trip undo restores potion");
            foreach(var pair in new[]{("VampireHunters",15),("MasterAndApprentices",13),("TwoRafts",5),("TimedMission",11)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Regression "+pair.Item1);
        }
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/leaky-bucket-verification/rules.png");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/leaky-bucket-verification/gameplay.png");AdService.Instance.SimulateUnavailable=true;var advice=CrossingHints.For(game);foreach(var id in advice.crew)if(id!="You"){game.TapPerson(id);game.Tick(1);}Require(!game.CanGo,"Live GO requires drain");game.Session.SelectDrain(advice.drainId);game.hud.Refresh();}
                if(step==3){capture.Save("work/leaky-bucket-verification/loaded.png");for(int trip=0;trip<3;trip++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew)if(id!="You"&&!game.Session.IsAboard(id)){game.TapPerson(id);game.Tick(1);}game.Session.SelectDrain(advice.drainId);game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Session.Potion.Total==2.125,"Live hinted completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/leaky-bucket-verification/completion.png");File.WriteAllText("work/leaky-bucket-verification/result.txt","PASS: 3-trip optimum; capacity; explicit aboard drain; locked transit; return halving; planning free; power undo/reset; failure boundary; dead-end hints; prior-level regression; live hint-guided 2.125 completion.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/leaky-bucket-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

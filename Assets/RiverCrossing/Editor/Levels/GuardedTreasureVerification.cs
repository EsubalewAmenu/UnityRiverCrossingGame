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
    public static class GuardedTreasureVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level28","RiverCrossing.Progress.Level28.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Guarded Treasure")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/guarded-treasure-verification");File.WriteAllText("work/guarded-treasure-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/guarded-treasure-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level27_GuardedTreasure");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/GuardedTreasure.asset");var s=d.CreateSession();
            Require(CrossingHints.Minimum(d)==9,"Nine-trip optimum");Require(!s.BeginTrip(),"Empty boat blocked");
            s.Toggle("Gold1");s.Toggle("Gold2");Require(!s.BeginTrip(),"Gold cannot row");Require(!s.Toggle("G1"),"Two-seat capacity");
            Require(GuardedCargoRule.Failure(d.guardedCargoRules,new[]{"G1","Gold2","Gold3"})==null,"Captain never steals");
            Require(GuardedCargoRule.Failure(d.guardedCargoRules,new[]{"G1","G2","Gold3"})!=null,"Captain cannot prevent theft");
            Require(GuardedCargoRule.Failure(d.guardedCargoRules,new[]{"G2","G3","Gold3"})==null,"Owner prevents theft");
            Require(GuardedCargoRule.Failure(d.guardedCargoRules,new[]{"Gold1","Gold2","Gold3"})==null,"Unguarded gold safe");
            s.Reset();Trip(s,new[]{"G1"});Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("Gold1"),"Departure theft");Require(s.Undo()&&s.Crossings==0,"Undo restores failed departure");
            s.Reset();string[][] route={new[]{"G1","Gold1"},new[]{"G1"},new[]{"G1","Gold2"},new[]{"G1"},new[]{"G1","G2"},new[]{"G2"},new[]{"G2","G3"},new[]{"G3"},new[]{"G3","Gold3"}};
            foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Safe route");}
            Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==9&&s.DeliveredCount==6,"Nine-trip victory includes every bag");
            s.Reset();Require(!s.CanUndo&&s.DeliveredCount==0,"Reset");
            Require(CrossingRecords.Stars(9,9)==3&&CrossingRecords.Stars(11,9)==2&&CrossingRecords.Stars(12,9)==1,"Star thresholds");
            foreach(var pair in new[]{("ThreeCouplesAgain",17),("VampireHunters",15),("LeakyBucket",3)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Regression "+pair.Item1);
            Require(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ThreeCouplesAgain.asset").nextLevelScene=="Level27_GuardedTreasure","Previous-level link");
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level27")!=null,"Thumbnail");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/guarded-treasure-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/guarded-treasure-verification/gameplay.png");game.TapPerson("Gold2");game.Tick(1);game.TapPerson("G1");game.Tick(1);Require(game.CanGo&&Array.Find(game.people,p=>p.id=="Gold2").transform.parent==game.boat.companionSeat,"Cargo-first boarding");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<12&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==9,"Live nine-trip completion");game.hud.Refresh();}
                if(step==3){capture.Save("work/guarded-treasure-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/guarded-treasure-verification/result.txt","PASS: nine-trip optimum; honest Captain; owner protection; Captain does not prevent theft; gold cannot row; capacity; departure theft; undo/reset; stars; prior-level regression; gallery and progression; live hint-guided victory.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/guarded-treasure-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

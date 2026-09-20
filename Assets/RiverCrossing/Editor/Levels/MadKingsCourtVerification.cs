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
    public static class MadKingsCourtVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level42","RiverCrossing.Progress.Level42.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Mad Kings Court")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/court-verification");File.WriteAllText("work/court-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/court-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level41_MadKingsCourt");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MadKingsCourt.asset");var s=d.CreateSession();Require(d.HasCourt&&CrossingHints.Minimum(d)==7,"Seven-trip optimum");
            string[] ids={"King","Queen","Knight","Jester","Crown"};
            for(int mask=0;mask<32;mask++){var present=new System.Collections.Generic.List<string>();for(int i=0;i<5;i++)if((mask&(1<<i))!=0)present.Add(ids[i]);int humans=mask&15;bool pair=humans==9||humans==6;Require((d.court.Failure(present,false)!=null)==pair,"All bank subsets including Crown");bool theft=(mask&24)==24&&(mask&1)==0;Require((GuardedCargoRule.Failure(d.guardedCargoRules,present)!=null)==theft,"All theft subsets");}
            Require(!s.BeginTrip(),"Empty blocked");s.Toggle("Queen");s.Toggle("Jester");Require(!s.CanGo,"Nonrowers blocked");s.Reset();s.Toggle("King");s.Toggle("Jester");Require(!s.CanGo,"King Jester boat blocked");s.Reset();s.Toggle("Queen");s.Toggle("Knight");Require(!s.CanGo,"Queen Knight boat blocked");s.Reset();s.Toggle("Crown");s.Toggle("Knight");Require(!s.CanGo,"Crown needs King");s.Reset();
            Trip(s,new[]{"King","Queen"});Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("stole"),"Departure theft despite Knight");Require(s.Undo()&&s.DeliveredCount==0,"Undo failure");
            Trip(s,new[]{"King","Crown"});Require(s.Phase==PuzzlePhase.Ready,"Three people keep peace");Trip(s,new[]{"King"});Trip(s,new[]{"Knight","Jester"});Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("stole"),"Arrival theft");s.Reset();
            foreach(var crew in new[]{new[]{"Knight","Jester"},new[]{"Knight"},new[]{"King","Queen"},new[]{"King"},new[]{"King","Knight"},new[]{"King"},new[]{"King","Crown"}}){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Safe route");}Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==7&&s.DeliveredCount==5,"Seven-crossing victory");s.Reset();Require(!s.CanUndo&&s.DeliveredCount==0,"Reset");
            foreach(var pair in new[]{("HungryCrew",7),("GuardedTreasure",9),("FiveCouples",11)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Regression");Require(Resources.Load<Texture2D>("LevelThumbnails/Level41")!=null,"Thumbnail");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/court-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/court-verification/gameplay.png");foreach(var id in new[]{"Crown","King"}){game.TapPerson(id);game.Tick(1);}Require(game.CanGo&&game.Session.Aboard.Count==2,"Two passengers board");Require(Array.Find(game.people,p=>p.id=="Crown").transform.parent==game.boat.PersonSeat(1),"Cargo-first boarding selects King as rower");game.hud.Refresh();}
                if(step==3){capture.Save("work/court-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<15&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==7,"Live seven-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/court-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/court-verification/result.txt","PASS: all 32 bank subsets and theft combinations; forbidden boat pairs; only King/Knight row; Crown escort; departure and arrival theft; seven-trip optimum and independent route; Crown-first seating; undo/reset; regressions; live hint-guided victory and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/court-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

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
    public static class HungryCrewVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level38","RiverCrossing.Progress.Level38.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Hungry Crew")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/hungry-crew-verification");File.WriteAllText("work/hungry-crew-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/hungry-crew-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level37_HungryCrew");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/HungryCrew.asset");var s=d.CreateSession();Require(d.HasHungryCrew&&s.PassengerCount==6&&s.Capacity==3,"Crew configuration");Require(CrossingHints.Minimum(d)==7,"Seven-trip optimum");
            string[] ids={"Captain","S1","S2","R1","R2","R3"};for(int mask=0;mask<64;mask++){var present=new System.Collections.Generic.List<string>();for(int i=0;i<6;i++)if((mask&(1<<i))!=0)present.Add(ids[i]);int sailors=BridgeSession.Count(mask&7),rum=BridgeSession.Count(mask>>3);bool safe=sailors==0||rum==0||(rum<=sailors&&(sailors!=1||(mask&1)!=0));Require((d.hungryCrew.Failure(present)==null)==safe,"Bank subset "+mask);}
            Require(!s.BeginTrip(),"Empty boat forbidden");s.Toggle("R1");s.Toggle("R2");s.Toggle("R3");Require(!s.CanGo&&!s.Toggle("Captain"),"Cargo cannot row; three seats");s.Reset();Trip(s,new[]{"Captain"});Require(s.Phase==PuzzlePhase.Failed,"Departure outnumbering fails");Require(s.Undo()&&s.DeliveredCount==0&&s.Crossings==0,"Undo failure");
            s.Reset();Trip(s,new[]{"S1","R1"});Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("Only the Captain"),"Lone ordinary sailor fails on arrival");s.Reset();
            string[][] route={new[]{"Captain","R1"},new[]{"Captain"},new[]{"Captain","S1","S2"},new[]{"S1","S2"},new[]{"S1","S2","R2"},new[]{"Captain"},new[]{"Captain","R3"}};foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Independent safe route");}Require(s.Phase==PuzzlePhase.Completed&&s.DeliveredCount==6&&s.Crossings==7,"Seven-trip victory");s.Reset();Require(!s.CanUndo&&s.DeliveredCount==0,"Reset");
            foreach(var pair in new[]{("TieredRowing",5),("ThreeWayFeud",11),("GuardedTreasure",9),("FiveCouples",11)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Prior-level regression");Require(Resources.Load<Texture2D>("LevelThumbnails/Level37")!=null,"Thumbnail");Require(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TieredRowing.asset").nextLevelScene=="Level37_HungryCrew","Progression");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/hungry-crew-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/hungry-crew-verification/gameplay.png");foreach(var id in new[]{"R1","Captain"}){game.TapPerson(id);game.Tick(1);}Require(game.CanGo&&game.Session.Aboard.Count==2,"Two passengers board");Require(Array.Find(game.people,p=>p.id=="R1").transform.parent==game.boat.PersonSeat(1),"Cargo-first boarding selects Captain as rower");game.hud.Refresh();}
                if(step==3){capture.Save("work/hungry-crew-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<15&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==7,"Live seven-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/hungry-crew-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/hungry-crew-verification/result.txt","PASS: all 64 bank subsets; seven-trip optimum; Captain single-cask exception; outnumbering and lone-sailor failures; unattended rum safe; capacity and cargo restrictions; cargo-first seating; undo/reset; regressions; live hint-guided victory and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/hungry-crew-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

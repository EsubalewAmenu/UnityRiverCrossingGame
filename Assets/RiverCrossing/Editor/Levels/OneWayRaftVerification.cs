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
    public static class OneWayRaftVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level35","RiverCrossing.Progress.Level35.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify One-Way Raft")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/one-way-raft-verification");File.WriteAllText("work/one-way-raft-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/one-way-raft-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level34_OneWayRaft");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/OneWayRaft.asset");var s=d.CreateSession();
            Require(d.shiftingRaft&&s.PassengerCount==4&&s.Capacity==2,"Raft configuration");Require(CrossingHints.Minimum(d)==9,"Nine-trip optimum");
            Require(!s.BeginTrip(),"Empty departure rejected");s.Toggle("A");Require(!s.CanGo&&!s.BeginTrip(),"First forward trip requires two");s.Toggle("B");Require(s.CanGo&&!s.Toggle("C"),"Two-person capacity");Require(s.ShiftingRaft.NextAcross==2&&s.ShiftingRaft.LastReturner==null,"Boarding changes no magic");Require(s.BeginTrip()&&s.FinishTrip(),"First forward crossing");Require(s.ShiftingRaft.NextAcross==1,"Forward arrival changes capacity");
            s.Toggle("A");s.Toggle("B");Require(!s.CanGo&&!s.BeginTrip(),"Paired return forbidden");s.Toggle("B");Require(s.BeginTrip()&&s.FinishTrip(),"A returns");Require(s.ShiftingRaft.NextAcross==1&&s.ShiftingRaft.LastReturner=="A","Return preserves forward phase and records A");
            s.Toggle("A");s.Toggle("C");Require(!s.CanGo&&!s.BeginTrip(),"Solo forward phase rejects pair");s.Toggle("C");Require(s.BeginTrip()&&s.FinishTrip(),"A crosses solo");Require(s.ShiftingRaft.NextAcross==2,"Solo forward restores two-person phase");s.Toggle("A");Require(!s.CanGo&&s.CrewRestriction.Contains("returned last"),"Repeated returner rejected");s.Toggle("A");Trip(s,new[]{"B"});Require(s.ShiftingRaft.LastReturner=="B","Different returner accepted");Require(s.Undo()&&s.ShiftingRaft.LastReturner=="A"&&s.ShiftingRaft.NextAcross==2&&s.BoatBank==RiverBank.Right,"Undo return restores last returner");Require(s.Undo()&&s.ShiftingRaft.NextAcross==1&&s.ShiftingRaft.LastReturner=="A","Undo forward restores enchantment");
            s.Reset();string[][] route={new[]{"A","B"},new[]{"A"},new[]{"A"},new[]{"B"},new[]{"B","C"},new[]{"A"},new[]{"A"},new[]{"B"},new[]{"B","D"}};foreach(var crew in route)Trip(s,crew);Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==9&&s.DeliveredCount==4,"Independent optimal route");
            s.Reset();Require(s.ShiftingRaft.NextAcross==2&&s.ShiftingRaft.LastReturner==null&&!s.CanUndo,"Reset magic and history");
            foreach(var pair in new[]{("UnstableIsotope",7),("ThreeWayFeud",11),("FiveCouples",11),("TwoRafts",5)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Prior-level regression");
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level34")!=null,"Thumbnail");Require(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/UnstableIsotope.asset").nextLevelScene=="Level34_OneWayRaft","Progression link");
            Require(CrossingRecords.Stars(9,9)==3&&CrossingRecords.Stars(11,9)==2&&CrossingRecords.Stars(12,9)==1,"Star thresholds");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/one-way-raft-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/one-way-raft-verification/gameplay.png");foreach(var id in new[]{"A","B"}){game.TapPerson(id);game.Tick(1);}Require(game.CanGo&&game.Session.Aboard.Count==2,"Two passengers board");Require(Array.Find(game.people,p=>p.id=="B").transform.parent==game.boat.PersonSeat(1),"Second raft seat");game.hud.Refresh();}
                if(step==3){capture.Save("work/one-way-raft-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<15&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==9,"Live nine-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/one-way-raft-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/one-way-raft-verification/result.txt","PASS: nine-trip optimum; forward 2/1 alternation; single returns; no consecutive repeat returner; invalid GO blocked without state mutation; undo/reset restores both enchantments; progression and prior-level regressions; live hint-guided victory and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/one-way-raft-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

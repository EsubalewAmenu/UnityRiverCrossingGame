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
    public static class UnstableIsotopeVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level34","RiverCrossing.Progress.Level34.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Unstable Isotope")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/isotope-verification");File.WriteAllText("work/isotope-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/isotope-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level33_UnstableIsotope");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/UnstableIsotope.asset");var s=d.CreateSession();
            Require(d.HasIsotope&&s.PassengerCount==5&&s.Capacity==2,"Isotope configuration");Require(CrossingHints.Minimum(d)==7,"Seven-trip optimum");
            Require(!s.BeginTrip(),"Empty crossing rejected");s.Toggle("Layman");s.Toggle("I1");Require(!s.CanGo&&!s.Toggle("I2"),"Unskilled crew and capacity");s.Reset();
            s.Toggle("Scientist");s.Toggle("Assistant");Require(s.Aboard[0]=="Assistant","Assistant takes oars regardless of boarding order");Require(s.Isotope.ScientistRows==0&&s.Isotope.First==0,"Boarding consumes nothing");s.Reset();
            Trip(s,new[]{"Scientist","Assistant"});Require(s.Isotope.First==1&&s.Isotope.Second==1&&s.Isotope.ScientistRows==0,"Both counters and passenger exemption");Trip(s,new[]{"Assistant"});Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("I1"),"Second exposure irradiates occupied bank");Require(s.Undo()&&s.Isotope.First==1&&s.Isotope.Second==1&&s.Crossings==1,"Undo failure restores counters");
            s.Reset();Trip(s,new[]{"Assistant","I1"});Require(s.Isotope.First==1&&s.Isotope.Second==0,"Separate counters");Trip(s,new[]{"Assistant"});Require(s.Phase==PuzzlePhase.Ready&&s.Isotope.First==2,"Empty bank has no victims");Trip(s,new[]{"Scientist","Assistant"});Require(s.Isotope.First==0&&s.Isotope.Second==1&&s.Isotope.ScientistRows==0,"Arrival resets before danger check");Trip(s,new[]{"Scientist"});Require(s.Isotope.First==1&&s.Isotope.Second==0&&s.Isotope.RowsLeft==1,"First Scientist rowing trip");Trip(s,new[]{"Scientist","I2"});Require(s.Isotope.First==0&&s.Isotope.Second==0&&s.Isotope.RowsLeft==0,"Second Scientist trip and timely reset");s.Toggle("Scientist");Require(!s.CanGo,"Exhausted Scientist cannot row");s.Toggle("Assistant");Require(s.CanGo&&s.Aboard[0]=="Assistant","Exhausted Scientist may ride");s.Toggle("Scientist");s.Toggle("Assistant");Trip(s,new[]{"Assistant"});Trip(s,new[]{"Assistant","Layman"});Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==7&&s.DeliveredCount==5,"Optimal route");
            s.Reset();Trip(s,new[]{"Scientist"});Require(s.Isotope.ScientistRows==1,"Scientist row consumed");Require(s.Undo()&&s.Isotope.ScientistRows==0&&s.Isotope.First==0,"Undo restores rowing allowance");
            s.Reset();Require(!s.CanUndo&&s.Isotope.RowsLeft==2&&s.Isotope.First==0&&s.Isotope.Second==0,"Reset");
            foreach(var pair in new[]{("ThreeWayFeud",11),("FiveCouples",11),("Elementals",5),("GuardedTreasure",9)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Prior rules regression");
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level33")!=null,"Thumbnail");Require(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ThreeWayFeud.asset").nextLevelScene=="Level33_UnstableIsotope","Progression link");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/isotope-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/isotope-verification/gameplay.png");foreach(var id in new[]{"Assistant","I1"}){game.TapPerson(id);game.Tick(1);}Require(game.CanGo&&game.Session.Aboard.Count==2,"Two passengers board");Require(Array.Find(game.people,p=>p.id=="I1").transform.parent==game.boat.PersonSeat(1),"Container seat");game.hud.Refresh();}
                if(step==3){capture.Save("work/isotope-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<15&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==7,"Live seven-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/isotope-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/isotope-verification/result.txt","PASS: seven-trip optimum; separate exposure; second-trip irradiation; empty bank exemption; arrival reset before danger; Scientist two-trip rowing limit; automatic Assistant rowing; exhausted Scientist can ride; undo/reset; regressions; live hint-guided victory and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/isotope-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

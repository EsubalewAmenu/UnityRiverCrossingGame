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
    public static class IslandStopVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static IslandController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level29","RiverCrossing.Progress.Level29.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Island Stop")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/island-stop-verification");File.WriteAllText("work/island-stop-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/island-stop-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level28_IslandStop");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<IslandDefinition>("Assets/RiverCrossing/Levels/IslandStop.asset");var s=new IslandSession();
            Require(CrossingHints.Minimum(d)==14,"14-leg minimum");Require(!s.BeginTrip(),"Empty boat blocked");Require(!s.SelectDestination(2),"Direct A-B rejected");
            s.Toggle(0);s.Toggle(1);Require(!s.Toggle(2),"Capacity two");Require(s.BeginTrip()&&!s.SelectDestination(0)&&!s.Toggle(0),"Transit locks input");s.FinishTrip();
            Require(s.Boat==1&&s.Location(0)==1&&s.Delivered==0,"Island is not final bank");s.Toggle(0);Require(!s.CanGo,"Island requires destination");Require(s.SelectDestination(0)&&s.BeginTrip()&&s.FinishTrip(),"Island return to A");Require(s.Undo()&&s.Boat==1&&s.Location(0)==1&&s.Crossings==1,"Undo restores three-stop state");
            s.Reset();Require(s.Crossings==0&&!s.CanUndo,"Reset");
            for(int n=0;n<14;n++){var hint=s.Hint();Require(hint.crew!=null,"Hint available");foreach(var id in hint.crew)Require(s.Toggle(id[0]-'A'),"Board hint");Require(s.SelectDestination(hint.destination)&&s.BeginTrip()&&s.FinishTrip(),"Execute adjacent hint");}
            Require(s.Phase==PuzzlePhase.Completed&&s.Delivered==5&&s.Crossings==14,"Everyone across in 14");
            foreach(var pair in new[]{("GuardedTreasure",9),("ThreeCouplesAgain",17),("LeakyBucket",3)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Regression "+pair.Item1);
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level28")!=null,"Thumbnail");
        }
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<IslandController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/island-stop-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/island-stop-verification/gameplay.png");AdService.Instance.SimulateUnavailable=true;Cross(1);game.hud.Refresh();}
                if(step==3){capture.Save("work/island-stop-verification/island-choice.png");Require(game.Session.Boat==1&&!game.CanGo,"Island choice visible");Cross(6);game.hud.Refresh();}
                if(step==4){capture.Save("work/island-stop-verification/island-full.png");Cross(7);Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==14,"Live 14-trip victory");game.hud.Refresh();}
                if(step==5){capture.Save("work/island-stop-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/island-stop-verification/result.txt","PASS: 14-leg optimum; adjacent-only travel; capacity; empty boat; transit locks; island destination choice; undo/reset; prior-level regressions; thumbnail; live hint-guided three-star victory.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/island-stop-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cross(int count){for(int n=0;n<count;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint");foreach(var id in advice.crew){game.TapPerson(id[0]-'A');game.Tick(1);}game.SelectDestination(advice.destination);game.PrimaryAction();game.Tick(1);game.Tick(3);game.Tick(1);}}
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

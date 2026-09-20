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
    public static class IslandDistrustVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level43","RiverCrossing.Progress.Level43.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Island of Distrust")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/island-distrust-verification");File.WriteAllText("work/island-distrust-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/island-distrust-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level42_IslandDistrust");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/IslandDistrust.asset");var s=d.CreateSession();Require(s.SharkLantern!=null&&s.Capacity==2&&CrossingHints.Minimum(d)==11,"Eleven-trip optimum");
            s.Toggle("W1");Require(!s.CanGo,"Solo without lantern blocked");s.SelectLantern(true);Require(s.CanGo,"Lantern permits solo");s.Reset();
            s.SelectLantern(true);Trip(s,new[]{"H1","W1"});Require(s.SharkLantern.Bank==RiverBank.Right&&s.SharkLantern.Charges==4,"Pair transports without spending");s.Toggle("H1");Require(!s.CanGo,"Carry must be explicit each trip");s.SelectLantern(true);Require(s.BeginTrip()&&s.FinishTrip(),"Solo return");Require(s.SharkLantern.Charges==3,"One charge spent");Require(s.Undo()&&s.SharkLantern.Charges==4&&s.SharkLantern.Bank==RiverBank.Right&&s.SharkLantern.Carry,"Undo restores state");s.Reset();
            Trip(s,new[]{"H1","W1"});Require(!s.SelectLantern(true),"Cannot fetch remote lantern");Require(SharkLanternState.Hint(s).remaining>0,"Remote lantern recovery hint");s.Reset();s.SelectLantern(true);Trip(s,new[]{"W1"});s.SelectLantern(true);Trip(s,new[]{"W1"});Require(SharkLanternState.Hint(s).remaining<0,"Wasted-charge dead end");s.Reset();
            string[][] route={new[]{"H1","W1"},new[]{"H1"},new[]{"W2","W3"},new[]{"W1"},new[]{"H2","H3"},new[]{"H2","W2"},new[]{"H1","H2"},new[]{"W3"},new[]{"W1","W2"},new[]{"H3"},new[]{"H3","W3"}};
            for(int i=0;i<route.Length;i++){s.SelectLantern(i!=4&&i!=5);Trip(s,route[i]);Require(s.Phase!=PuzzlePhase.Failed,"Verified route step "+i);}Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==11&&s.SharkLantern.Charges==0,"Exact four-charge victory");s.Reset();Require(s.SharkLantern.Charges==4&&!s.SharkLantern.Carry&&!s.CanUndo,"Reset");
            for(int charges=0;charges<4;charges++){typeof(SharkLanternState).GetProperty("Charges").SetValue(s.SharkLantern,charges);Require(SharkLanternState.Hint(s).remaining<0,"Fewer than four charges impossible");}s.Toggle("W1");s.SelectLantern(true);typeof(SharkLanternState).GetProperty("Charges").SetValue(s.SharkLantern,0);Require(!s.CanGo,"Exhausted solo blocked");s.Toggle("W2");Require(s.CanGo,"Pair with empty lantern allowed");
            Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MadKingsCourt.asset"))==7,"Prior-level regression");Require(Resources.Load<Texture2D>("LevelThumbnails/Level42")!=null,"Thumbnail");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/island-distrust-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/island-distrust-verification/gameplay.png");game.Session.SelectLantern(true);foreach(string id in new[]{"H1","W1"}){game.TapPerson(id);game.Tick(1);}game.hud.Refresh();}
                if(step==3){capture.Save("work/island-distrust-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<16&&game.Phase==PuzzlePhase.Ready;n++){var hint=CrossingHints.For(game);Require(hint.crew!=null,"Live hint");Require(game.Session.SelectLantern(hint.carryLantern),"Hint lantern choice");foreach(string id in hint.crew){game.TapPerson(id);game.Tick(1);}Require(game.CanGo,"Live valid crossing");game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==11&&game.Session.SharkLantern.Charges==0,"Live eleven-trip victory");game.hud.Refresh();}
                if(step==4){capture.Save("work/island-distrust-verification/completion.png");Require(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Stars");File.WriteAllText("work/island-distrust-verification/result.txt","PASS: eleven-trip optimum; minimum four charges; solo protection and exhausted lantern; pair transport; remote lantern and dead-end hints; charge/location/carry undo; reset; independent route; live hint-guided eleven-crossing victory; three stars; regression.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/island-distrust-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

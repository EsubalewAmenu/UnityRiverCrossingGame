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
    public static class AmnesiacsVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level41","RiverCrossing.Progress.Level41.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Amnesiacs")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/amnesiacs-verification");File.WriteAllText("work/amnesiacs-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/amnesiacs-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level40_Amnesiacs");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/Amnesiacs.asset");Require(d.amnesiacs&&CrossingHints.Minimum(d)==5,"Configuration");
            foreach(string identity in new[]{"A","B","C","D"})
            {
                var s=d.CreateSession();typeof(PopulationCrossingSession).GetProperty("Amnesiacs").SetValue(s,new AmnesiacState(identity));
                Require(!s.BeginTrip(),"Empty forbidden");s.Toggle("A");Require(!s.CanGo,"Solo outbound forbidden");s.Reset();typeof(PopulationCrossingSession).GetProperty("Amnesiacs").SetValue(s,new AmnesiacState(identity));
                for(int n=0;n<10&&s.Phase==PuzzlePhase.Ready;n++){var hint=s.Amnesiacs.Hint(s);Require(hint.crew!=null,"Deduction hint");var bank=s.BoatBank;int delivered=s.DeliveredCount,mistakes=s.Amnesiacs.Mistakes,crossings=s.Crossings;Trip(s,hint.crew);if(s.Amnesiacs.Mistakes>mistakes)Require(s.BoatBank==bank&&s.DeliveredCount==delivered&&s.Crossings==crossings,"Drift preserves banks and crossings");}
                Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==5&&s.Amnesiacs.Mistakes<=2,"Guaranteed discovery for "+identity);
            }
            var t=d.CreateSession();typeof(PopulationCrossingSession).GetProperty("Amnesiacs").SetValue(t,new AmnesiacState("D"));Trip(t,new[]{"A","B"});Trip(t,new[]{"C","D"});Trip(t,new[]{"C"});Require(t.Amnesiacs.Mistakes==2&&t.Amnesiacs.Candidates.Length==1,"Two clues");Require(t.Undo()&&t.Amnesiacs.Mistakes==2&&t.Amnesiacs.Candidates[0]=="D","Undo preserves knowledge and mistakes");Trip(t,new[]{"A","B"});Require(t.Phase==PuzzlePhase.Failed&&!t.CanUndo,"Third error terminal");t.Reset();Require(t.Amnesiacs.Mistakes==0&&t.Amnesiacs.Candidates.Length==4,"Restart mystery");
            Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MagneticPersonalities.asset"))==5,"Level39 regression");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/amnesiacs-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/amnesiacs-verification/gameplay.png");typeof(PopulationCrossingSession).GetProperty("Amnesiacs").SetValue(game.Session,new AmnesiacState("D"));game.TapPerson("A");game.Tick(1);game.TapPerson("B");game.Tick(1);game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);Require(game.Session.Amnesiacs.Mistakes==1,"Live drift");game.hud.Refresh();}
                if(step==3){capture.Save("work/amnesiacs-verification/clue.png");AdService.Instance.SimulateUnavailable=true;for(int n=0;n<10&&game.Phase==PuzzlePhase.Ready;n++){var hint=CrossingHints.For(game);Require(hint.crew!=null,"Live hint");foreach(string id in hint.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==5&&game.Session.Amnesiacs.Mistakes==2,"Live deduction win");game.hud.Refresh();}
                if(step==4){capture.Save("work/amnesiacs-verification/completion.png");Require(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Stars");File.WriteAllText("work/amnesiacs-verification/result.txt","PASS: all four hidden identities solved using public clues within two mistakes; drift preserves banks; direction capacities; undo preserves discoveries and mistakes; third-error failure; reset; live two-error/five-crossing victory; three stars; regression.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/amnesiacs-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

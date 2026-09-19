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
    public static class ThreeCouplesAgainVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level27","RiverCrossing.Progress.Level27.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Three Couples Again")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/three-couples-again-verification");File.WriteAllText("work/three-couples-again-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/three-couples-again-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level26_ThreeCouplesAgain");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ThreeCouplesAgain.asset");var s=d.CreateSession();
            Require(CrossingHints.Minimum(d)==17,"17-trip optimum");Require(!s.BeginTrip(),"Empty boat blocked");
            Require(s.CanRow("W1")&&!s.CanRow("W2")&&!s.CanRow("W3")&&!s.CanRow("Trunk"),"Sailor rowing exception");
            foreach(var id in new[]{"H2","H3","W1"}){s.Reset();s.Toggle("Trunk");s.Toggle(id);Require(!s.CanGo&&s.CrewRestriction!=null&&!s.BeginTrip(),"Trunk rejects "+id);}
            s.Reset();s.Toggle("Trunk");s.Toggle("H1");Require(s.CanGo&&s.Aboard[0]=="H1"&&!s.Toggle("W1"),"H1 escorts and trunk uses seat");
            s.Reset();s.Toggle("W2");s.Toggle("W3");Require(!s.BeginTrip(),"Non-rower wives cannot depart");
            s.Reset();Trip(s,new[]{"H1"});Require(s.Phase==PuzzlePhase.Failed,"Unsupervised wife fails with other husbands");Require(s.Undo()&&s.Crossings==0&&s.BankOf("H1")==RiverBank.Left,"Undo restores failed departure");
            s.Reset();string[][] route={new[]{"H1","W1"},new[]{"H1"},new[]{"H1","Trunk"},new[]{"H1","W1"},new[]{"H2","W2"},new[]{"H2"},new[]{"W1","W3"},new[]{"W1"},new[]{"H2","H3"},new[]{"H2","W2"},new[]{"H1","W1"},new[]{"H3","W3"},new[]{"H2","H3"},new[]{"W1"},new[]{"W1","W2"},new[]{"H3"},new[]{"H3","W3"}};
            foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Safe route with neutral trunk");}
            Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==17&&s.DeliveredCount==7,"Everyone and trunk arrive in 17");
            s.Reset();Require(!s.CanUndo&&s.DeliveredCount==0,"Reset clears history");
            Require(CrossingRecords.Stars(17,17)==3&&CrossingRecords.Stars(19,17)==2&&CrossingRecords.Stars(20,17)==1,"Star thresholds");
            foreach(var pair in new[]{("JealousHusbands",11),("JealousyIntensifies",9),("VampireHunters",15),("LeakyBucket",3)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Regression "+pair.Item1);
            Require(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/LeakyBucket.asset").nextLevelScene=="Level26_ThreeCouplesAgain","Previous-level navigation");
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level26")!=null,"Gallery thumbnail");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/three-couples-again-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/three-couples-again-verification/gameplay.png");game.TapPerson("Trunk");game.Tick(1);game.TapPerson("W1");game.Tick(1);Require(!game.CanGo,"Live sailor cannot carry trunk");game.TapPerson("W1");game.Tick(1);game.TapPerson("H1");game.Tick(1);Require(game.CanGo&&Array.Find(game.people,p=>p.id=="Trunk").transform.parent==game.boat.companionSeat,"Cargo-first seating gives H1 oars");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<20&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==17,"Live hint-guided 17-trip completion");game.hud.Refresh();}
                if(step==3){capture.Save("work/three-couples-again-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/three-couples-again-verification/result.txt","PASS: 17-trip optimum; jealousy and neutral cargo; H1-only trunk escort; sailor rowing exception; capacity; undo/reset; stars; prior-level regression; gallery and progression link; live hint-guided completion.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/three-couples-again-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

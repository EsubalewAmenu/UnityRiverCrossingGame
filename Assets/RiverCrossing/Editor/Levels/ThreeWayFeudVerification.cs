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
    public static class ThreeWayFeudVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level33","RiverCrossing.Progress.Level33.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Three-Way Feud")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/three-way-feud-verification");File.WriteAllText("work/three-way-feud-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/three-way-feud-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level32_ThreeWayFeud");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/ThreeWayFeud.asset");var s=d.CreateSession();
            Require(d.people.Length==7&&d.capacity==2&&d.HasClanFeud,"Six clan members plus Mediator");Require(CrossingHints.Minimum(d)==11,"11-trip optimum");
            // Exhaustively compare all bank subsets with an independent count-based oracle.
            string[] ids={"A1","A2","B1","B2","C1","C2","M"};
            for(int mask=0;mask<128;mask++){var present=new System.Collections.Generic.List<string>();for(int i=0;i<7;i++)if((mask&(1<<i))!=0)present.Add(ids[i]);int a=BridgeSession.Count(mask&3),b=BridgeSession.Count((mask>>2)&3),c=BridgeSession.Count((mask>>4)&3);bool safe=(mask&64)!=0||!((b>0&&a>b)||(c>0&&b>c)||(a>0&&c>a));Require((d.clanFeud.Failure(present)==null)==safe,"Bank safety subset "+mask);}
            Require(!s.CanGo&&!s.BeginTrip(),"Empty crossing forbidden");foreach(var id in ids)Require(s.CanRow(id),"Everyone rows");
            s.Toggle("A1");s.Toggle("A2");Require(!s.Toggle("M")&&s.Aboard.Count==2,"Two seats");s.Reset();
            Trip(s,new[]{"M","A1"});Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("Clan C"),"Mediator aboard cannot protect departure bank");Require(s.Undo()&&s.Crossings==0&&s.DeliveredCount==0,"Undo unsafe crossing");
            string[][] route={new[]{"A1","A2"},new[]{"A1"},new[]{"A1","C1"},new[]{"A1"},new[]{"A1","C2"},new[]{"C1"},new[]{"B1","M"},new[]{"A1"},new[]{"A1","B2"},new[]{"A1"},new[]{"A1","C1"}};
            s.Reset();foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Independent route safe");}Require(s.Phase==PuzzlePhase.Completed&&s.DeliveredCount==7&&s.Crossings==11,"All seven arrive in eleven");
            s.Reset();Require(!s.CanUndo&&s.DeliveredCount==0&&s.Aboard.Count==0,"Reset");
            Require(CrossingRecords.Stars(11,11)==3&&CrossingRecords.Stars(13,11)==2&&CrossingRecords.Stars(14,11)==1,"Stars");
            foreach(var pair in new[]{("FiveCouples",11),("Elementals",5),("GuardedTreasure",9),("ThreeCouplesAgain",17)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Prior rules regression "+pair.Item1);
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level32")!=null,"Thumbnail");Require(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/FiveCouples.asset").nextLevelScene=="Level32_ThreeWayFeud","Progression link");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/three-way-feud-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/three-way-feud-verification/gameplay.png");foreach(var id in new[]{"A1","A2"}){game.TapPerson(id);game.Tick(1);}Require(game.CanGo&&game.Session.Aboard.Count==2,"Two passengers board");for(int i=0;i<2;i++)Require(Array.Find(game.people,p=>p.id=="A"+(i+1)).transform.parent==game.boat.PersonSeat(i),"Dedicated seat "+i);game.hud.Refresh();}
                if(step==3){capture.Save("work/three-way-feud-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<15&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==11,"Live eleven-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/three-way-feud-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/three-way-feud-verification/result.txt","PASS: all 128 bank subsets match independent feud oracle; 11-trip optimum; everyone can row; two seats; Mediator in transit cannot protect bank; undo/reset; previous-rule regressions; live hint-guided completion and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/three-way-feud-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

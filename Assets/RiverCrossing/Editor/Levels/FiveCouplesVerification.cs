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
    public static class FiveCouplesVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level32","RiverCrossing.Progress.Level32.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Five Couples")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/five-couples-verification");File.WriteAllText("work/five-couples-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/five-couples-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level31_FiveCouples");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/FiveCouples.asset");var s=d.CreateSession();
            Require(d.people.Length==10&&d.capacity==3&&d.jealousCouples,"Five couples, three seats");
            Require(CrossingHints.Minimum(d)==11,"Independent BFS agrees on 11-trip minimum");
            Require(!s.CanGo&&!s.BeginTrip(),"No empty crossing");
            foreach(var person in d.people){Require(s.CanRow(person.id),"Everyone can row");var partner=Array.Find(d.people,p=>p.id==person.spouseId);Require(partner!=null&&partner.spouseId==person.id,"Reciprocal partners");}
            s.Toggle("W1");s.Toggle("W2");s.Toggle("W3");Require(!s.Toggle("W4")&&s.Aboard.Count==3,"Capacity enforced");Require(s.BeginTrip()&&s.FinishTrip()&&s.Phase==PuzzlePhase.Ready,"Wives-only bank is safe");
            s.Reset();Trip(s,new[]{"H1"});Require(s.Phase==PuzzlePhase.Failed,"Unsupervised wife on departure bank fails");Require(s.Undo()&&s.Crossings==0&&s.DeliveredCount==0,"Undo restores failure");
            s.Reset();Trip(s,new[]{"H1","W1"});Trip(s,new[]{"H1"});Trip(s,new[]{"H2","W2"});Require(s.Phase==PuzzlePhase.Failed,"Wrong husband on arrival bank fails");Require(s.Undo()&&s.Crossings==2&&s.DeliveredCount==1,"Undo arrival failure");
            s.Reset();string[][] route={new[]{"H1","W1"},new[]{"H1"},new[]{"W2","W3","W4"},new[]{"W1"},new[]{"H2","H3","H4"},new[]{"H2","W2"},new[]{"H1","H2","H5"},new[]{"W3"},new[]{"W1","W2"},new[]{"W1"},new[]{"W1","W3","W5"}};
            foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Independent optimal route stays safe");}
            Require(s.Phase==PuzzlePhase.Completed&&s.DeliveredCount==10&&s.Crossings==11,"All five couples delivered");
            s.Reset();Require(s.Phase==PuzzlePhase.Ready&&!s.CanUndo&&s.DeliveredCount==0,"Restart clears progress");
            Require(CrossingRecords.Stars(11,11)==3&&CrossingRecords.Stars(13,11)==2&&CrossingRecords.Stars(14,11)==1,"Star thresholds");
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level31")!=null,"Thumbnail");
            Require(AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/UltimateTorch.asset").nextLevelScene=="Level31_FiveCouples","Level 30 next link");
            var entry=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset").Find(31);Require(entry.minimumScore==11&&!entry.scoreInMinutes,"Catalog scoring");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/five-couples-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/five-couples-verification/gameplay.png");foreach(var id in new[]{"W1","W2","W3"}){game.TapPerson(id);game.Tick(1);}Require(game.CanGo&&game.Session.Aboard.Count==3,"Three passengers board");for(int i=0;i<3;i++)Require(Array.Find(game.people,p=>p.id=="W"+(i+1)).transform.parent==game.boat.PersonSeat(i),"Dedicated seat "+i);game.hud.Refresh();}
                if(step==3){capture.Save("work/five-couples-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<15&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==11,"Live eleven-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/five-couples-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/five-couples-verification/result.txt","PASS: 11-trip optimum; five reciprocal couples; all can row; empty and capacity restrictions; wives-only bank; departure and arrival jealousy failures; undo/reset; three dedicated seats; catalog and progression; live hint-guided completion and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/five-couples-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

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
    public static class WeightBridgeVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static BridgeController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level36","RiverCrossing.Progress.Level36.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Weight-Sensitive Bridge")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/weight-bridge-verification");File.WriteAllText("work/weight-bridge-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/weight-bridge-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level35_WeightBridge");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/WeightBridge.asset");var s=d.CreateSession();Require(s.WeightMode&&s.WeightCapacityKg==140,"Weight mode");Require(CrossingHints.Minimum(d)==9,"Nine-crossing optimum");Require(!s.Begin(),"Empty bridge rejected");
            for(int a=0;a<5;a++)for(int b=a+1;b<5;b++){s.Reset();Require(s.Toggle(a),"Individual fits");Require(s.Toggle(b)==(s.Weights[a]+s.Weights[b]<=140),"Pair weight boundary");}
            s.Reset();s.Toggle(0);s.Toggle(1);Require(s.SelectedWeight==140&&s.CanGo&&!s.Toggle(4),"Exact 140 kg and two-person limit");Require(s.Begin()&&s.Finish()&&s.TorchBank==1,"Lantern travels");Require(!s.Toggle(2),"Cannot depart bank without lantern");Require(s.Undo()&&s.TorchBank==0&&s.RightMask==0&&s.SelectedWeight==0,"Undo lantern and crew");
            s.Reset();for(int i=0;i<40;i++)Trip(s,1);Require(s.Phase==PuzzlePhase.Ready&&s.Crossings==40,"No battery/time limit");
            s.Reset();foreach(int crew in new[]{3,1,8,2,3,1,17,2,6})Trip(s,crew);Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==9&&s.RightMask==31,"Independent optimal route");
            s.Reset();Require(!s.CanUndo&&s.RightMask==0&&s.TorchBank==0,"Reset");Require(CrossingRecords.Key(d).EndsWith(".BestCrossings"),"Crossing record key");
            foreach(string name in new[]{"BridgeAndTorch","TorchReturns"}){var old=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/"+name+".asset");var legacy=old.CreateSession();Require(!legacy.WeightMode&&CrossingRecords.Key(old).EndsWith(".BestMinutes"),"Legacy timed scoring");while(legacy.Phase==PuzzlePhase.Ready){var plan=BridgeSession.Plan(legacy.RightMask,legacy.TorchBank,legacy.Times);Trip(legacy,plan.crew);}Require(legacy.Phase==PuzzlePhase.Completed,"Legacy bridge completes");}
            Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/UltimateTorch.asset"))==17,"Dual-torch regression");
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level35")!=null,"Thumbnail");Require(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/OneWayRaft.asset").nextLevelScene=="Level35_WeightBridge","Progression");var entry=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset").Find(35);Require(entry.minimumScore==9&&!entry.scoreInMinutes,"Catalog scoring");
        }
        static void Trip(BridgeSession s,int crew){for(int i=0;i<s.Times.Length;i++)if((crew&(1<<i))!=0)Require(s.Toggle(i),"Select traveler");Require(s.Begin()&&s.Finish(),"Crossing executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<BridgeController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/weight-bridge-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/weight-bridge-verification/gameplay.png");game.TapPerson(0);game.Tick(1);game.TapPerson(1);game.Tick(1);game.PrimaryAction();game.Tick(1);game.hud.Refresh();}
                if(step==3){capture.Save("work/weight-bridge-verification/crossing.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<14&&game.Phase==PuzzlePhase.Ready;n++){var advice=game.Hint();Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(Array.IndexOf(game.Session.Ids,id));game.Tick(1);}Require(game.CanGo&&game.Session.SelectedWeight<=140,"Legal hinted crew");game.PrimaryAction();game.Tick(5);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==9,"Live nine-crossing completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/weight-bridge-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");Require(PlayerPrefs.GetInt("RiverCrossing.Progress.Level36.BestCrossings")==9,"Crossing record persisted");File.WriteAllText("work/weight-bridge-verification/result.txt","PASS: nine-crossing optimum; all weight pairs; exact 140 kg; two-person and lantern-bank limits; no timer after 40 crossings; undo/reset; legacy bridge scoring and solution regressions; live hint-guided victory and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/weight-bridge-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

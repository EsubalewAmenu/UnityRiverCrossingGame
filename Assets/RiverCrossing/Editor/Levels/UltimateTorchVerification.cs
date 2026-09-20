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
    public static class UltimateTorchVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static BridgeController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level31","RiverCrossing.Progress.Level31.BestMinutes"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Ultimate Torch")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/ultimate-torch-verification");File.WriteAllText("work/ultimate-torch-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/ultimate-torch-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level30_UltimateTorch");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/UltimateTorch.asset");var s=d.CreateSession();
            Require(CrossingHints.Minimum(d)==17,"17-minute optimum");Require(s.Dual.Bank(0)==0&&s.Dual.Bank(1)==1,"Opposite banks");
            Require(!s.Begin()&&!s.SelectTorch(1),"Empty crossing and remote torch rejected");
            s.Toggle(0);s.Toggle(1);Require(!s.Toggle(2),"Two-person capacity");s.Reset();
            Trip(s,3,0,false);Require(s.Dual.First==10&&s.Dual.Second==19,"Only lit torch drains");
            Trip(s,1,1,false);Require(s.Dual.First==10&&s.Dual.Second==18&&s.Dual.Locations==1,"Independent location and battery");
            Require(s.Undo()&&s.RightMask==3&&s.Dual.Locations==3&&s.Dual.First==10&&s.Dual.Second==19,"Undo both torches");
            s.Reset();Trip(s,3,0,false);Trip(s,1,1,false);Trip(s,12,1,false);Trip(s,2,0,false);Trip(s,3,0,false);
            Require(s.Phase==PuzzlePhase.Completed&&s.UsedMinutes==17&&s.Dual.Locations==3,"Known complete route");
            s.Reset();Trip(s,3,0,false);Trip(s,1,0,true);Require(s.Dual.Locations==0&&s.Dual.Second==19,"Unlit spare moves without drain");
            s.Reset();Trip(s,8,0,false);s.Toggle(3);Require(!s.CanGo&&!s.Begin(),"Insufficient selected battery rejected");Require(s.SelectTorch(1)&&s.CanGo,"Alternative torch enables crossing");
            s.Reset();Trip(s,3,0,false);Trip(s,2,0,false);s.Toggle(2);Require(s.CanGo,"Seven fits eight");s.Reset();
            var exact=new BridgeSession(new[]{12},31,true);Trip(exact,1,0,false);Require(exact.Phase==PuzzlePhase.Completed&&exact.Dual.First==0,"Exact-zero arrival succeeds");
            var depleted=new BridgeSession(new[]{12,1},31,true);Trip(depleted,1,0,false);Require(!depleted.SelectTorch(0)&&depleted.Dual.Lit==1,"Empty torch cannot light; available spare selected");
            s.Reset();Trip(s,3,0,false);Trip(s,1,0,true);Trip(s,12,1,false);Trip(s,2,1,false);Trip(s,3,1,false);Require(s.RightMask==15&&s.Phase==PuzzlePhase.Ready,"Everyone across still requires both torches");
            Require(s.Dual.Plan(s.RightMask,s.TorchBank,s.Times).crew!=0,"Hint recovers forgotten torch");
            Require(AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset").Find(30).minimumScore==17,"Catalog star target");
            s.Reset();Require(s.Dual.First==12&&s.Dual.Second==19&&!s.CanUndo,"Reset batteries and history");
            foreach(var spec in new[]{("BridgeAndTorch",17),("TorchReturns",29)}){var old=AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/"+spec.Item1+".asset");Require(old!=null,"Legacy definition exists");Require(!old.dualTorches,"Legacy mode");var legacy=old.CreateSession();while(legacy.Phase==PuzzlePhase.Ready){var route=BridgeSession.Plan(legacy.RightMask,legacy.TorchBank,legacy.Times);for(int i=0;i<legacy.Times.Length;i++)if((route.crew&(1<<i))!=0)legacy.Toggle(i);Require(legacy.Begin()&&legacy.Finish(),"Legacy crossing");}Require(legacy.Phase==PuzzlePhase.Completed,"Legacy bridge completes");}
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level30")!=null,"Thumbnail");
        }
        static void Trip(BridgeSession s,int crew,int lit,bool both){Require(s.SelectTorch(lit),"Select torch");if(s.Dual.CarryBoth!=both)s.ToggleCarryBoth();for(int i=0;i<s.Times.Length;i++)if((crew&(1<<i))!=0)Require(s.Toggle(i),"Select person");Require(s.Begin()&&s.Finish(),"Crossing executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<BridgeController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/ultimate-torch-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/ultimate-torch-verification/gameplay.png");game.TapPerson(0);game.Tick(1);game.TapPerson(1);game.Tick(1);game.PrimaryAction();game.Tick(1);game.hud.Refresh();}
                if(step==3){capture.Save("work/ultimate-torch-verification/crossing.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<12&&game.Phase==PuzzlePhase.Ready;n++){var route=game.Session.Dual.Plan(game.Session.RightMask,game.Session.TorchBank,game.Session.Times);Require(route.crew!=0&&game.Hint().crew!=null,"Live hint exists");game.Session.SelectTorch(route.lit);if(game.Session.Dual.CarryBoth!=route.both)game.Session.ToggleCarryBoth();for(int i=0;i<4;i++)if((route.crew&(1<<i))!=0){game.TapPerson(i);game.Tick(1);}game.PrimaryAction();game.Tick(10);}Require(game.Phase==PuzzlePhase.Completed&&game.Session.UsedMinutes==17,"Live 17-minute completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/ultimate-torch-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/ultimate-torch-verification/result.txt","PASS: 17-minute optimum; separate torch batteries and locations; spare transport; exact-zero arrival; capacity, empty and battery restrictions; undo/reset; legacy bridge completion; live hint-guided victory and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/ultimate-torch-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

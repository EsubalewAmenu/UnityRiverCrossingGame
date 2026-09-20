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
    public static class MagneticVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level40","RiverCrossing.Progress.Level40.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Magnetic Personalities")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/magnetic-verification");File.WriteAllText("work/magnetic-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/magnetic-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level39_MagneticPersonalities");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/MagneticPersonalities.asset");var s=d.CreateSession();Require(s.Magnetic&&CrossingHints.Minimum(d)==5&&MagneticRules.Hint(s).remaining==7,"Optimum five crossings / seven credits");
            for(int bank=0;bank<2;bank++)for(int mask=0;mask<16;mask++){var crew=new System.Collections.Generic.List<string>();for(int i=0;i<4;i++)if((mask&(1<<i))!=0)crew.Add(MagneticRules.Ids[i]);int count=BridgeSession.Count(mask);bool pair=count==2&&(mask&3)!=0&&(mask&12)!=0;int expected=pair?1:count==1&&bank==1?2:0;Require(MagneticRules.Cost((RiverBank)bank,crew)==expected,"All crew/direction combinations");}
            Require(!s.BeginTrip(),"Empty forbidden");s.Toggle("P1");Require(!s.CanGo,"Solo outbound forbidden");s.Toggle("P2");Require(!s.CanGo,"Matching polarities forbidden");s.Reset();
            Trip(s,new[]{"P1","N1"});Require(s.CreditsUsed==1,"Pair cost");Trip(s,new[]{"P1"});Require(s.CreditsUsed==3,"Solo return cost");Require(s.Undo()&&s.CreditsUsed==1&&s.Crossings==1,"Undo restores double cost");s.Reset();
            Trip(s,new[]{"P1","N1"});Trip(s,new[]{"P1","N1"});Require(MagneticRules.Hint(s).crew==null,"Hint detects insufficient credits");Trip(s,new[]{"P1","N1"});Trip(s,new[]{"P1","N1"});Trip(s,new[]{"P1","N1"});Trip(s,new[]{"P1"});Require(s.Phase==PuzzlePhase.Failed&&s.CreditsUsed==7,"Budget failure");Require(s.Undo()&&s.CreditsUsed==5,"Undo failure");s.Reset();Require(s.CreditsUsed==0&&!s.CanUndo,"Reset");
            foreach(var crew in new[]{new[]{"P1","N1"},new[]{"P1"},new[]{"P1","N2"},new[]{"N1"},new[]{"P2","N1"}})Trip(s,crew);Require(s.Phase==PuzzlePhase.Completed&&s.CreditsUsed==7&&s.Crossings==5,"Exact-budget win");
            Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<TwoBoatsDefinition>("Assets/RiverCrossing/Levels/TwoBoats.asset"))==8,"Level38 regression");Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/HungryCrew.asset"))==7,"Level37 regression");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/magnetic-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/magnetic-verification/gameplay.png");game.TapPerson("P1");game.Tick(1);Require(!game.CanGo,"Live solo outbound blocked");game.TapPerson("N1");game.Tick(1);Require(game.CanGo,"Live opposite pair");game.hud.Refresh();}
                if(step==3){capture.Save("work/magnetic-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<10&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}bool solo=advice.crew.Length==1;game.PrimaryAction();game.Tick(1);game.Tick(4);if(solo){Require(game.Animation==FerryAnimation.Rowing,"Solo return takes longer");game.Tick(4);}game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==5&&game.Session.CreditsUsed==7,"Live exact-budget victory");game.hud.Refresh();}
                if(step==4){capture.Save("work/magnetic-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/magnetic-verification/result.txt","PASS: all crew/direction combinations; weighted optimum; budget failure and exact-budget victory; undo/reset credits; hints detect insufficient budget; slower solo return; live five-crossing/seven-credit victory; three stars; prior-level regressions.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/magnetic-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

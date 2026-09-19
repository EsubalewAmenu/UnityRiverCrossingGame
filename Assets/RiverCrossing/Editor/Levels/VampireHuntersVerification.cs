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
    public static class VampireHuntersVerification
    {
        static bool background; static int step; static double due; static AsyncOperation loading;
        static PopulationCrossingController game; static UIDocument ui; static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level25","RiverCrossing.Progress.Level25.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        [MenuItem("River Crossing/Levels/Verify Vampire Hunters")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            Directory.CreateDirectory("work/vampire-hunters-verification");File.WriteAllText("work/vampire-hunters-verification/result.txt","RUNNING");
            VerifySessions();background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level24_VampireHunters");step=0;due=0;EditorApplication.update+=Tick;
        }
        static void VerifySessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/VampireHunters.asset");
            Require(d.maxTrips==0&&CrossingHints.Minimum(d)==15,"Minimum 15");
            var s=d.CreateSession();Require(!s.BeginTrip(),"Empty boat blocked");s.Toggle("V1");s.Toggle("V2");Require(!s.BeginTrip(),"Ordinary vampires cannot row");
            s.Reset();s.Toggle("Relic");s.Toggle("MV");Require(s.HasRower&&!s.CanGo&&s.CrewRestriction!=null&&!s.BeginTrip(),"Master cannot escort relic");s.Toggle("MV");s.Toggle("H1");Require(s.CanGo&&s.Aboard[0]=="H1","Hunter escorts cargo boarded first");Require(!s.Toggle("H2"),"Relic occupies seat");s.Reset();
            string[][] route={new[]{"H1","V1"},new[]{"H1"},new[]{"MV","V2"},new[]{"MV"},new[]{"H1","H2"},new[]{"H1","V1"},new[]{"H1","MV"},new[]{"H1","V2"},new[]{"H1","H3"},new[]{"MV"},new[]{"MV","V1"},new[]{"H1"},new[]{"H1","Relic"},new[]{"H1"},new[]{"H1","V2"}};
            foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Safe route: cargo is neutral");}
            Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==15,"Fifteen-trip victory includes relic");
            s.Reset();Trip(s,new[]{"H1"});Require(s.Phase==PuzzlePhase.Failed,"Outnumbered Hunters fail");Require(s.Undo()&&s.Crossings==0,"Undo recovers");s.Reset();Require(!s.CanUndo,"Reset clears history");
            foreach(var pair in new[]{("MasterAndApprentices",13),("TwoRafts",5),("TimedMission",11)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Prior level solver regression "+pair.Item1);

        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(EditorApplication.timeSinceStartup<due)return;
            try
            {
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();ui=game.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,ui,1560,720);}
                if(step==1){Require(AdService.Instance.BannerPixels>0,"Rules retain banner");capture.Save("work/vampire-hunters-verification/rules.png");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){game.TapPerson("Relic");game.Tick(1);game.TapPerson("MV");game.Tick(1);Require(!game.CanGo,"Live relic/Master combination rejected");game.TapPerson("MV");game.Tick(1);game.TapPerson("H1");game.Tick(1);Require(game.CanGo&&Array.Find(game.people,p=>p.id=="Relic").transform.parent==game.boat.companionSeat,"Cargo-first boarding assigns Hunter oars");game.Restart();game.SetPaused(false);game.hud.Refresh();capture.Save("work/vampire-hunters-verification/header.png");var root=ui.rootVisualElement;var heading=root.Q(className:"level-heading").worldBound;Require(heading.xMin>=root.Q<Button>("home-level").worldBound.xMax,"Header clears Home");Require(heading.xMax<=root.Q(className:"utilities").worldBound.xMin,"Header clears tools");AdService.Instance.SimulateUnavailable=true;for(int n=0;n<30&&game.Phase!=PuzzlePhase.Completed;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Solution available");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}game.hud.Refresh();Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==15,"Completed on trip 15");}
                if(step==3){var root=ui.rootVisualElement;var card=root.Q("puzzle-complete");Require(AdService.Instance.BannerPixels>0,"Completion retains banner");Require(card.worldBound.yMin>=root.Q(className:"tutorial-overlay").worldBound.yMin,"Card below banner");var buttons=card.Q(className:"completion-actions").Query<Button>().ToList();Require(Mathf.Abs(buttons[0].worldBound.y-buttons[1].worldBound.y)<2,"Two columns");Require(card.worldBound.yMax<=root.worldBound.yMax,"Completion fits screen");capture.Save("work/vampire-hunters-verification/completion.png");File.WriteAllText("work/vampire-hunters-verification/result.txt","PASS: 15-trip optimum; cargo neutral; relic requires Hunter; MV/V1/V2 rowing rules; capacity; unsafe bank; undo/reset; prior-level solver regression; hint-guided victory; landscape UI.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/vampire-hunters-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Cleanup(){EditorApplication.update-=Tick;Application.runInBackground=background;capture?.Dispose();AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

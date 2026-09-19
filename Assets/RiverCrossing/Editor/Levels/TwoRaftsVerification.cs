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
    public static class TwoRaftsVerification
    {
        static bool background; static int step; static double due; static AsyncOperation loading;
        static PopulationCrossingController game; static UIDocument ui; static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level24","RiverCrossing.Progress.Level24.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        [MenuItem("River Crossing/Levels/Verify Two Rafts")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            Directory.CreateDirectory("work/two-rafts-verification");File.WriteAllText("work/two-rafts-verification/result.txt","RUNNING");
            VerifySessions();background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level23_TwoRafts");step=0;due=0;EditorApplication.update+=Tick;
        }
        static void VerifySessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TwoRafts.asset");
            Require(d.maxTrips==0&&d.noBankRestrictions&&CrossingHints.Minimum(d)==5,"Minimum five, no bank restrictions");
            var s=d.CreateSession();Require(!s.BeginTrip(),"Empty transport rejected");foreach(var id in new[]{"A","B","C","D"})Require(s.CanRow(id),"Everyone can row");
            s.Toggle("A");s.Toggle("B");Require(!s.Toggle("C"),"One seat per raft, total two");s.Toggle("A");s.Toggle("B");Require(s.Crossings==0,"Staging does not cross");
            string[][] route={new[]{"A","B"},new[]{"A"},new[]{"A","C"},new[]{"A"},new[]{"A","D"}};
            foreach(var crew in route)Trip(s,crew);Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==5,"Five-trip victory");
            s.Reset();Trip(s,new[]{"B"});Require(s.DeliveredCount==1&&s.BoatBank==RiverBank.Right&&!s.Toggle("A"),"Solo crossing moves transport; far-bank boarding rejected");Require(s.Undo()&&s.Crossings==0&&s.BoatBank==RiverBank.Left,"Undo restores transport");s.Reset();Require(!s.CanUndo,"Reset clears history");

        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(EditorApplication.timeSinceStartup<due)return;
            try
            {
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();ui=game.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,ui,1560,720);}
                if(step==1){Require(AdService.Instance.BannerPixels>0,"Rules retain banner");capture.Save("work/two-rafts-verification/rules.png");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){
                    var first=game.boat.seat.parent;var second=game.boat.companionSeat.parent;Require(first!=second&&first.parent==second.parent,"Separate linked raft seats");
                    game.TapPerson("A");game.Tick(1);game.TapPerson("B");game.Tick(1);Require(Array.Find(game.people,p=>p.id=="A").transform.parent==game.boat.seat&&Array.Find(game.people,p=>p.id=="B").transform.parent==game.boat.companionSeat,"One passenger on each raft");
                    var offset=second.position-first.position;game.PrimaryAction();game.Tick(1);game.Tick(1);Require(Vector3.Distance(second.position-first.position,offset)<.01f,"Rafts move together");game.Tick(4);game.Tick(1);game.Undo();game.Tick(0);game.hud.Refresh();
                    capture.Save("work/two-rafts-verification/header.png");var root=ui.rootVisualElement;var heading=root.Q(className:"level-heading").worldBound;Require(heading.xMin>=root.Q<Button>("home-level").worldBound.xMax,"Header clears Home");Require(heading.xMax<=root.Q(className:"utilities").worldBound.xMin,"Header clears tools");AdService.Instance.SimulateUnavailable=true;for(int n=0;n<30&&game.Phase!=PuzzlePhase.Completed;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Solution available");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}game.hud.Refresh();Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==5,"Completed on trip five");}
                if(step==3){var root=ui.rootVisualElement;var card=root.Q("puzzle-complete");Require(AdService.Instance.BannerPixels>0,"Completion retains banner");Require(card.worldBound.yMin>=root.Q(className:"tutorial-overlay").worldBound.yMin,"Card below banner");var buttons=card.Q(className:"completion-actions").Query<Button>().ToList();Require(Mathf.Abs(buttons[0].worldBound.y-buttons[1].worldBound.y)<2,"Two columns");Require(card.worldBound.yMax<=root.worldBound.yMax,"Completion fits screen");capture.Save("work/two-rafts-verification/completion.png");File.WriteAllText("work/two-rafts-verification/result.txt","PASS: minimum five; everyone rows; capacity two; empty rejected; staging; solo crossing; undo/reset; separate raft seats and linked motion; hint-guided completion; landscape UI.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/two-rafts-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        static void Cleanup(){EditorApplication.update-=Tick;Application.runInBackground=background;capture?.Dispose();AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

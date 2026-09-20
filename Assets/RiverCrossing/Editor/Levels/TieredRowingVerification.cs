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
    public static class TieredRowingVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level37","RiverCrossing.Progress.Level37.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Tiered Rowing")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/tiered-rowing-verification");File.WriteAllText("work/tiered-rowing-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/tiered-rowing-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level36_TieredRowing");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/TieredRowing.asset");var s=d.CreateSession();Require(d.HasTieredRowing&&s.PassengerCount==5&&s.Capacity==3,"Tiered configuration");Require(CrossingHints.Minimum(d)==5,"Five-trip optimum");Require(!s.BeginTrip(),"No empty crossing");
            s.Toggle("N1");s.Toggle("N2");Require(!s.CanGo,"Novices cannot row");s.Toggle("A1");Require(!s.CanGo&&!s.Toggle("Master"),"Adept cannot row three; capacity enforced");s.Toggle("N2");Require(s.CanGo&&s.Aboard[0]=="A1","Unloading chooses correct rower");s.Reset();
            s.Toggle("Master");s.Toggle("A1");Require(s.Aboard[0]=="A1"&&s.Tiered.MasterTrips==0&&!s.Tiered.PermitUsed,"Pair saves stamina before GO");s.Toggle("N1");Require(s.Aboard[0]=="Master"&&s.CanGo,"Master rows three");s.Toggle("N1");Require(s.Aboard[0]=="A1","Pair rower restored after unload");s.Reset();
            Trip(s,new[]{"A1"});Require(s.Tiered.PermitUsed&&s.Tiered.MasterTrips==0,"Solo permit consumed");s.Toggle("A1");Require(!s.CanGo,"Permit cannot be reused");s.Toggle("A1");Require(s.Undo()&&!s.Tiered.PermitUsed,"Undo permit");
            Trip(s,new[]{"Master"});Trip(s,new[]{"Master"});Require(s.Tiered.MasterTrips==2,"Master exhausted after two");s.Toggle("Master");Require(!s.CanGo,"Third Master trip rejected");s.Toggle("A2");Require(s.CanGo&&s.Aboard[0]=="A2","Exhausted Master rides");s.Reset();
            string[][] route={new[]{"Master","A1"},new[]{"Master"},new[]{"A2","N1"},new[]{"A1"},new[]{"Master","A1","N2"}};foreach(var crew in route)Trip(s,crew);Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==5&&s.Tiered.MasterTrips==2&&s.Tiered.PermitUsed,"Verified optimal route");s.Reset();Require(!s.CanUndo&&!s.Tiered.PermitUsed&&s.Tiered.MasterTrips==0,"Reset resources");
            // Direct resource-state checks prove the permit is shared by both Adepts.
            var state=new TieredRowingState(d.tieredRowing);state.Arrive(new[]{"A1"});Require(state.Rower(new[]{"A2"})==null&&state.Rower(new[]{"A2","N1"})=="A2","Shared solo permit; pair rowing stays available");
            foreach(var pair in new[]{("UnstableIsotope",7),("ThreeWayFeud",11),("OneWayRaft",9),("FiveCouples",11)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Prior rules regression");Require(Resources.Load<Texture2D>("LevelThumbnails/Level36")!=null,"Thumbnail");Require(AssetDatabase.LoadAssetAtPath<BridgeDefinition>("Assets/RiverCrossing/Levels/WeightBridge.asset").nextLevelScene=="Level36_TieredRowing","Progression");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/tiered-rowing-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/tiered-rowing-verification/gameplay.png");foreach(var id in new[]{"Master","A1"}){game.TapPerson(id);game.Tick(1);}Require(game.CanGo&&game.Session.Aboard.Count==2,"Two passengers board");Require(Array.Find(game.people,p=>p.id=="Master").transform.parent==game.boat.PersonSeat(1),"Master passenger seat");game.hud.Refresh();}
                if(step==3){capture.Save("work/tiered-rowing-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<15&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==5,"Live five-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/tiered-rowing-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/tiered-rowing-verification/result.txt","PASS: five-trip optimum; novice and capacity restrictions; automatic rower changes on boarding/unloading; two Master trips; shared one-use solo permit; exhausted Master passenger; undo/reset; prior-level regressions; live hint-guided victory and three stars.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/tiered-rowing-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

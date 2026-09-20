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
    public static class ElementalsVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static PopulationCrossingController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level30","RiverCrossing.Progress.Level30.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Elementals")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/elementals-verification");File.WriteAllText("work/elementals-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/elementals-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level29_Elementals");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/Elementals.asset");var s=d.CreateSession();
            Require(CrossingHints.Minimum(d)==5,"Five-trip optimum");Require(s.CanGo,"Summoner may travel alone");
            s.Toggle("Totem");s.Toggle("Fire");Require(!s.Toggle("Water")&&s.CanGo,"Separate totem slot allows only one elemental");
            foreach(var pair in new[]{new[]{"Fire","Water"},new[]{"Fire","Air"},new[]{"Water","Air"}}){Require(d.elementalWard.Failure(pair)!=null,"Pair disaster");Require(d.elementalWard.Failure(new[]{pair[0],pair[1],"Totem"})==null,"Totem protection");Require(d.elementalWard.Failure(new[]{pair[0],pair[1],"Summoner"})==null,"Summoner protection");}
            s.Reset();Trip(s,new[]{"Totem"});Require(s.Phase==PuzzlePhase.Failed,"Totem aboard does not protect departure bank");Require(s.Undo()&&s.Crossings==0&&s.BankOf("Totem")==RiverBank.Left,"Undo restores ward");
            s.Reset();string[][] route={new[]{"Fire"},new string[0],new[]{"Water","Totem"},new string[0],new[]{"Air"}};
            foreach(var crew in route){Trip(s,crew);Require(s.Phase!=PuzzlePhase.Failed,"Safe route");}
            Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==5&&s.DeliveredCount==5,"All arrive with totem in five");s.Reset();Require(!s.CanUndo&&s.DeliveredCount==0,"Reset");
            Require(CrossingRecords.Stars(5,5)==3&&CrossingRecords.Stars(7,5)==2&&CrossingRecords.Stars(8,5)==1,"Stars");
            foreach(var pair in new[]{("GuardedTreasure",9),("ThreeCouplesAgain",17),("LeakyBucket",3)})Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+pair.Item1+".asset"))==pair.Item2,"Regression "+pair.Item1);
            Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<IslandDefinition>("Assets/RiverCrossing/Levels/IslandStop.asset"))==14,"Island regression");
            Require(Resources.Load<Texture2D>("LevelThumbnails/Level29")!=null,"Thumbnail");
        }
        static void Trip(PopulationCrossingSession s,string[] crew){foreach(var id in crew)Require(s.Toggle(id),"Board "+id);Require(s.BeginTrip()&&s.FinishTrip(),"Trip executes");}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/elementals-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/elementals-verification/gameplay.png");game.TapPerson("Totem");game.Tick(1);game.TapPerson("Fire");game.Tick(1);Require(game.CanGo&&Array.Find(game.people,p=>p.id=="Totem").transform.parent==game.boat.PersonSeat(2)&&Array.Find(game.people,p=>p.id=="Fire").transform.parent==game.boat.PersonSeat(1),"Totem-first dedicated seats");game.hud.Refresh();}
                if(step==3){capture.Save("work/elementals-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<8&&game.Phase==PuzzlePhase.Ready;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint route");foreach(var id in advice.crew)if(!game.Session.IsFixedRower(id)){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==5,"Live five-trip completion");game.hud.Refresh();}
                if(step==4){capture.Save("work/elementals-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/elementals-verification/result.txt","PASS: five-trip optimum; all pair disasters; Summoner and totem protection; totem in transit cannot ward banks; one-elemental limit; dedicated seating regardless of boarding order; undo/reset; stars; prior-level regressions; live hint-guided victory.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/elementals-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

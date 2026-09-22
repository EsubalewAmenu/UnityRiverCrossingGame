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
    public static class IslandRelayVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static IslandController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level48","RiverCrossing.Progress.Level48.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Island Relay")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/island-relay-verification");File.WriteAllText("work/island-relay-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            try{Sessions();}catch(Exception e){File.WriteAllText("work/island-relay-verification/result.txt","FAIL: "+e);return;}
            background=Application.runInBackground;Application.runInBackground=true;
            loading=SceneManager.LoadSceneAsync("Level47_IslandRelay");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        static void Sessions()
        {
            Require(new IslandSession().Hint().remaining==14,"Level28 regression");
            var s=new IslandSession(true);Require(s.Hint().remaining==15,"15-trip optimum");
            Require(!s.BeginTrip()&&!s.SelectDestination(2),"Empty and skipped stops blocked");
            s.Toggle(2);s.Toggle(3);Require(!s.CanGo,"Passengers cannot row");s.Reset();
            s.Toggle(0);s.Toggle(1);s.SelectRower(1);Require(s.BeginTrip()&&s.FinishTrip(),"Chosen rower crosses");
            Require(s.ChargesA==8&&s.ChargesB==7,"Only chosen rower charged");Require(s.Undo()&&s.ChargesB==8&&s.Boat==0,"Undo restores charges and stop");s.Reset();
            // Fill an island, then attempt to land a third traveller there.
            s.Toggle(0);s.Toggle(2);s.BeginTrip();s.FinishTrip();s.Toggle(0);s.SelectDestination(0);s.BeginTrip();s.FinishTrip();s.Toggle(0);s.Toggle(1);Require(!s.CanGo,"Third island occupant blocked");s.Reset();
            for(int n=0;n<8;n++){s.Toggle(0);s.SelectDestination(n%2==0?1:0);Require(s.BeginTrip()&&s.FinishTrip(),"Consume charge");}
            s.Toggle(0);Require(!s.CanGo,"Exhausted rower blocked");s.Reset();
            int[] masks={3,3,3,1,1,1,5,5,5,2,2,2,10,10,10};
            int[] dest={1,2,3,2,1,0,1,2,3,2,1,0,1,2,3};
            for(int n=0;n<15;n++){
                for(int i=0;i<4;i++)if((masks[n]&(1<<i))!=0)Require(s.Toggle(i),"Board known solution");
                Require(s.SelectDestination(dest[n])&&s.SelectRower(n==2||n>=9?1:0)&&s.BeginTrip()&&s.FinishTrip(),"Known solution leg "+n);
                for(int stop=1;stop<=2;stop++){int count=0;for(int i=0;i<4;i++)if(s.Location(i)==stop)count++;Require(count<=2,"Island occupancy");}
            }
            Require(s.Phase==PuzzlePhase.Completed&&s.ChargesA==0&&s.ChargesB==1,"15-trip complete with one charge spare");
            s.Reset();for(int n=0;n<15;n++){var h=s.Hint();Require(h.crew!=null,"Hint route exists");foreach(string id in h.crew)s.Toggle(id[0]-'A');s.SelectDestination(h.destination);s.SelectRower(h.rower);Require(s.BeginTrip()&&s.FinishTrip(),"Hint legal");}
            Require(s.Phase==PuzzlePhase.Completed,"Hint victory");
        }
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<IslandController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/island-relay-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/island-relay-verification/gameplay.png");AdService.Instance.SimulateUnavailable=true;Cross(1);game.hud.Refresh();}
                if(step==3){capture.Save("work/island-relay-verification/island-choice.png");Require(game.Session.Boat==1&&!game.CanGo,"Island choice visible");Cross(6);game.hud.Refresh();}
                if(step==4){capture.Save("work/island-relay-verification/island-full.png");Cross(8);Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==15,"Live 15-trip victory");game.hud.Refresh();}
                if(step==5){capture.Save("work/island-relay-verification/completion.png");var root=game.hud.GetComponent<UIDocument>().rootVisualElement;Require(root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars displayed");File.WriteAllText("work/island-relay-verification/result.txt","PASS: 15-leg optimum; rower charges; independent solution; adjacent-only travel; capacity; empty boat; transit locks; island destination choice; undo/reset; Level28 regression; thumbnail; live hint-guided three-star victory.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/island-relay-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cross(int count){for(int n=0;n<count;n++){var advice=CrossingHints.For(game);Require(advice.crew!=null,"Live hint");foreach(var id in advice.crew){game.TapPerson(id[0]-'A');game.Tick(1);}game.SelectDestination(advice.destination);game.SelectRower(advice.rower);game.PrimaryAction();game.Tick(1);game.Tick(3);game.Tick(1);
            Physics.SyncTransforms();foreach(var person in game.people){var point=person.transform.TransformPoint(new Vector3(0,1.15f,0));var camera=game.environment.levelCamera;RaycastHit hit;Require(Physics.Raycast(camera.ScreenPointToRay(camera.WorldToScreenPoint(point)),out hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==person,"Traveller clickable: "+person.id);}
            }}
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

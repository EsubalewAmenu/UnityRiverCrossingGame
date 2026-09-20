using System;
using System.Collections.Generic;
using System.IO;
using RiverCrossing.Ads;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class TwoBoatsVerification
    {
        static int step;static double due,deadline;static bool background;static AsyncOperation loading;
        static TwoBoatsController game;static LevelRenderCapture capture;
        static readonly string[] keys={"RiverCrossing.Progress.Level39","RiverCrossing.Progress.Level39.BestCrossings"};
        static readonly int[] saved=new int[2];static readonly bool[] existed=new bool[2];
        static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Two Boats")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory("work/two-boats-verification");File.WriteAllText("work/two-boats-verification/result.txt","RUNNING");
            for(int i=0;i<keys.Length;i++){existed[i]=PlayerPrefs.HasKey(keys[i]);saved[i]=PlayerPrefs.GetInt(keys[i]);}
            background=Application.runInBackground;
            try{Sessions();}catch(Exception e){File.WriteAllText("work/two-boats-verification/result.txt","FAIL: "+e);return;}
            Application.runInBackground=true;loading=SceneManager.LoadSceneAsync("Level38_TwoBoats");step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;EditorApplication.update+=Tick;
        }
        // Independent oracle: fixed approved weights and skills, with a separate state graph.
        static bool Valid(int state,int vessel,int crew)
        {
            if(crew==0)return false;int people=state>>2,boats=state&3,count=0,weight=0;int[] weights={90,70,50,30};
            for(int i=0;i<4;i++)if((crew&(1<<i))!=0){count++;weight+=weights[i];if(((people>>i)&1)!=((boats>>vessel)&1))return false;}
            return vessel==0?count<=2&&weight<=100&&(crew&3)!=0:count==1&&weight<=70&&(crew&14)!=0;
        }
        static int Next(int state,int vessel,int crew)=>state^(crew<<2)^(1<<vessel);
        static int Distance(int start)
        {
            var queue=new Queue<(int,int)>();var seen=new HashSet<int>{start};queue.Enqueue((start,0));
            while(queue.Count>0){var n=queue.Dequeue();if(n.Item1==63)return n.Item2;for(int b=0;b<2;b++)for(int c=1;c<16;c++)if(Valid(n.Item1,b,c)){int next=Next(n.Item1,b,c);if(seen.Add(next))queue.Enqueue((next,n.Item2+1));}}return -1;
        }
        static void Trip(TwoBoatsSession s,int boat,int crew){Require(s.SelectBoat(boat),"Select boat");for(int i=0;i<4;i++)if((crew&(1<<i))!=0)Require(s.Toggle(i),"Board "+i);Require(s.BeginTrip()&&s.FinishTrip(),"Trip");}
        static void Sessions()
        {
            var d=AssetDatabase.LoadAssetAtPath<TwoBoatsDefinition>("Assets/RiverCrossing/Levels/TwoBoats.asset");var s=new TwoBoatsSession(d);
            Require(CrossingHints.Minimum(d)==8&&Distance(0)==8,"Independent eight-trip optimum");
            Require(!s.BeginTrip(),"Empty boat rejected");s.Toggle(0);Require(!s.Toggle(3)&&!s.SelectBoat(1),"Overweight and switching while loaded rejected");s.Reset();s.SelectBoat(1);Require(!s.Toggle(0),"A cannot use small boat");s.Toggle(2);Require(!s.Toggle(3),"Small boat one seat");s.Reset();s.Toggle(2);Require(!s.CanGo,"C cannot row large boat");s.Reset();s.Toggle(3);s.Toggle(1);Require(s.CanGo&&s.Aboard[0]==1,"B rows even if D boards first");s.Reset();
            var queue=new Queue<(int state,List<(int,int)> path)>();var seen=new HashSet<int>{0};queue.Enqueue((0,new List<(int,int)>()));int checkedStates=0;
            while(queue.Count>0)
            {
                var node=queue.Dequeue();var live=new TwoBoatsSession(d);foreach(var move in node.path)Trip(live,move.Item1,move.Item2);
                var hint=live.Hint();Require(hint.remaining==Distance(node.state),"Shortest hint for state "+node.state);checkedStates++;
                if(node.state==63)continue;
                for(int b=0;b<2;b++)for(int crew=1;crew<16;crew++)
                {
                    live.SelectBoat(b);bool boarded=true;for(int i=0;i<4;i++)if((crew&(1<<i))!=0)boarded&=live.Toggle(i);
                    Require((boarded&&live.CanGo)==Valid(node.state,b,crew),"Transition oracle "+node.state+"/"+b+"/"+crew);
                    foreach(int i in new List<int>(live.Aboard))live.Toggle(i);
                    if(!Valid(node.state,b,crew))continue;int next=Next(node.state,b,crew);if(!seen.Add(next))continue;var path=new List<(int,int)>(node.path){(b,crew)};queue.Enqueue((next,path));
                }
            }
            Require(checkedStates>10,"Reachable state coverage");Trip(s,0,1);Trip(s,1,2);Require(s.BoatLocation(0)==1&&s.BoatLocation(1)==1,"Independent boats");Require(s.Undo()&&s.BoatLocation(0)==1&&s.BoatLocation(1)==0&&s.Location(1)==0&&s.Selected==1&&s.Crossings==1,"Undo restores both boats and selection");s.Reset();Require(s.BoatsDelivered==0&&s.Delivered==0&&!s.CanUndo,"Restart clears both boats");
            Require(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/HungryCrew.asset"))==7,"Level 37 regression");Require(Resources.Load<Texture2D>("LevelThumbnails/Level38")!=null,"Thumbnail");
        }
        static void Sail(int vessel,params int[] crew)
        {
            game.SelectBoat(vessel);foreach(int i in crew){game.TapPerson(i);game.Tick(1);}Require(game.CanGo,"Live valid crew");var other=game.boats[1-vessel].transform.position;game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);Require((game.boats[1-vessel].transform.position-other).sqrMagnitude<.0001f,"Other boat stays moored");
        }
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timeout");if(EditorApplication.timeSinceStartup<due)return;
                if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<TwoBoatsController>();if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);}
                if(step==1){capture.Save("work/two-boats-verification/rules.png");Require(AdService.Instance.BannerPixels>0,"Rules retain banner");game.SetPaused(false);game.hud.Refresh();}
                if(step==2){capture.Save("work/two-boats-verification/gameplay.png");Sail(0,0);game.SelectBoat(1);game.TapPerson(1);game.Tick(1);Require(game.people[1].transform.parent==game.boats[1].PersonSeat(0),"Small boat seating");game.hud.Refresh();}
                if(step==3){capture.Save("work/two-boats-verification/split-boats.png");game.Undo();Require(game.Session.BoatsDelivered==0&&game.DeliveredCount==0&&game.Session.Aboard.Count==0,"Live undo with staged crew");for(int i=0;i<2;i++)Require((game.boats[i].transform.position-game.Mooring(i,0)).sqrMagnitude<.0001f,"Undo boat transform");game.Restart();game.SetPaused(false);game.TapPerson(3);game.Tick(1);game.TapPerson(1);game.Tick(1);Require(game.people[1].transform.parent==game.boats[0].PersonSeat(0),"Navigator at oars after passenger-first boarding");typeof(TwoBoatsController).GetMethod("HandleHit",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(game,new object[]{game.people[3].GetComponentInChildren<Collider>()});game.Tick(1);Require(game.Session.Aboard.Count==1&&game.Session.Aboard[0]==1,"Click seated passenger unloads instead of selecting parent boat");game.TapPerson(3);game.Tick(1);game.hud.Refresh();}
                if(step==4){capture.Save("work/two-boats-verification/loaded.png");game.Restart();game.SetPaused(false);AdService.Instance.SimulateUnavailable=true;for(int n=0;n<12&&game.Phase==PuzzlePhase.Ready;n++){var hint=CrossingHints.For(game);Require(hint.crew!=null,"Live hint");Sail(hint.boatIndex,Array.ConvertAll(hint.crew,id=>id[0]-'A'));}Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==8&&game.Session.BoatsDelivered==2,"Live eight-trip win with both boats");game.hud.Refresh();}
                if(step==5){capture.Save("work/two-boats-verification/completion.png");Require(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars");File.WriteAllText("work/two-boats-verification/result.txt","PASS: independent transition and shortest-path checks across every reachable state; capacity, weight, skills, boat switching, undo/reset; stationary other boat; passenger-first rower seating; live eight-trip hint-guided victory; both boats delivered; three stars; Level 37 regression.");Cleanup();return;}
                step++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText("work/two-boats-verification/result.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=false;for(int i=0;i<keys.Length;i++){if(existed[i])PlayerPrefs.SetInt(keys[i],saved[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

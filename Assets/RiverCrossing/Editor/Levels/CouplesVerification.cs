using System;
using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class CouplesVerification
    {
        private static PopulationCrossingController game;
        private static UIDocument ui;
        private static LevelRenderCapture capture;
        private static readonly Queue<Action> steps=new Queue<Action>();
        private static bool background,had;
        private static int saved,lastFrame;
        private static double due;
        private const string Folder="work/couples-verification/";
        public static List<string[]> FindSolution(PopulationLevelDefinition definition)
        {
            var queue=new Queue<List<string[]>>(); queue.Enqueue(new List<string[]>()); var seen=new HashSet<int>();
            while(queue.Count>0)
            {
                var path=queue.Dequeue(); var s=definition.CreateSession(); foreach(var trip in path) Trip(s,trip);
                if(s.Phase==PuzzlePhase.Failed) continue;
                if(s.Phase==PuzzlePhase.Completed) return path;
                int key=s.BoatBank==RiverBank.Right?64:0; var choices=new List<string>();
                for(int i=0;i<definition.people.Length;i++)
                {
                    var id=definition.people[i].id; if(s.BankOf(id)==RiverBank.Right) key|=1<<i;
                    if(s.BankOf(id)==s.BoatBank) choices.Add(id);
                }
                if(!seen.Add(key)) continue;
                for(int i=0;i<choices.Count;i++)
                {
                    queue.Enqueue(new List<string[]>(path){new[]{choices[i]}});
                    for(int j=i+1;j<choices.Count;j++) queue.Enqueue(new List<string[]>(path){new[]{choices[i],choices[j]}});
                }
            }
            throw new Exception("No safe solution exists.");
        }
        private static void Trip(PopulationCrossingSession s,string[] crew)
        { foreach(string id in crew) Require(s.Toggle(id),"Model passenger boards: "+id); Require(s.BeginTrip()&&s.FinishTrip(),"Trip accepted"); }
        private static void VerifyModel(PopulationLevelDefinition definition)
        {
            var s=definition.CreateSession(); Require(!s.BeginTrip()&&!s.Toggle("missing")&&!s.Undo(),"Empty departure, unknown ID and empty undo rejected");
            s.Toggle("W1"); s.Toggle("W2"); Require(!s.Toggle("H1")&&s.Aboard.Count==2,"Two-person maximum");
            Require(s.Toggle("W1")&&s.Aboard.Count==1&&s.Toggle("W1"),"Either passenger can unload");
            Require(s.BeginTrip()&&!s.Toggle("H1")&&!s.BeginTrip()&&!s.Undo(),"Mid-trip inputs rejected");
            s.FinishTrip(); Require(s.Phase==PuzzlePhase.Ready&&!s.Toggle("H1"),"Only wives on destination is safe; opposite-bank loading rejected");
            Require(s.Undo()&&s.Crossings==0&&s.BoatBank==RiverBank.Left&&s.Aboard.Count==0,"Undo restores banks and clears boat");
            Trip(s,new[]{"H1"}); Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.StartsWith("Left"),"Departure bank safety enforced");
            s.Reset();
            Trip(s,new[]{"H1","W2"}); Require(s.Phase==PuzzlePhase.Failed,"Mismatched couple is unsafe");
            s.Reset(); Trip(s,new[]{"H1","W1"}); Require(s.Phase==PuzzlePhase.Ready,"Matching couple is safe");
            s.Reset();
            foreach(var trip in new[]{new[]{"H1","W1"},new[]{"H1"},new[]{"H1","W2"}}) Trip(s,trip);
            Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.StartsWith("Right"),"Arrival bank spouse safety enforced");
            var solution=FindSolution(definition); Require(solution.Count==11,"BFS proves minimum 11 crossings");
            s.Reset(); foreach(var trip in solution) Trip(s,trip);
            Require(s.Phase==PuzzlePhase.Completed&&s.DeliveredCount==6&&!s.BeginTrip()&&!s.Toggle("W1"),"All six arrive and completion is terminal");
            File.WriteAllLines(Folder+"solution.txt",solution.ConvertAll(trip=>string.Join(" + ",trip)));
        }
        [MenuItem("River Crossing/Levels/Verify Jealous Husbands")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying) return;
            game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>(); ui=game.hud.GetComponent<UIDocument>();
            Directory.CreateDirectory(Folder); background=Application.runInBackground; Application.runInBackground=true;
            had=PlayerPrefs.HasKey(game.definition.CompletionKey); saved=PlayerPrefs.GetInt(game.definition.CompletionKey);
            try
            {
                VerifyModel(game.Puzzle); game.enabled=false; game.Restart(); game.hud.Refresh();
                VerifyRuntime(); game.Restart(); game.hud.Refresh(); capture=new LevelRenderCapture(game,ui);
                steps.Enqueue(()=>{ Save("01-ready"); Submit("rules-button"); Require(game.Paused,"Rules pause"); });
                steps.Enqueue(()=>{ Save("02-rules"); Submit("resume-level"); Submit("help-button"); });
                steps.Enqueue(()=>{ Save("03-help"); Submit("resume-level"); Board("W1"); Board("W2"); });
                steps.Enqueue(()=>{ Save("04-two-aboard"); Submit("crossing-action"); game.Tick(1); game.Tick(1.65f); });
                steps.Enqueue(()=>{ Save("05-crossing"); game.Tick(4); game.Tick(1); game.hud.Refresh(); });
                steps.Enqueue(()=>{ Save("06-safe-bank"); Submit("undo-crossing"); Board("H1"); Submit("crossing-action"); Finish(); });
                steps.Enqueue(()=>{ Save("07-unsafe-bank"); Submit("failure-undo"); foreach(var trip in FindSolution(game.Puzzle)) RuntimeTrip(trip); });
                steps.Enqueue(()=>{ Save("08-complete"); game.Restart(); game.hud.Refresh(); capture.Dispose(); capture=new LevelRenderCapture(game,ui,1920,1080); });
                steps.Enqueue(()=>{ Save("09-landscape-hd"); File.WriteAllText(Folder+"result.txt","PASS: capacity two; no empty boat; either spouse rows; spouse-specific bank safety; wife-only bank safe; invalid inputs; wait for GO; unload and reseat; pause; undo; restart; all actor click targets; hand/oar alignment; saved completion; shared Rules/Help/GO/Undo UI. BFS minimum: 11 crossings. Landscape player and runtime settings verified.\n"); Cleanup(); });
                lastFrame=Time.frameCount; due=EditorApplication.timeSinceStartup+3; EditorApplication.update+=Update;
                File.WriteAllText(Folder+"result.txt","RUNNING: model and runtime passed; reviewing UI captures.\n");
            }
            catch(Exception e) { Fail(e); }
        }
        private static void Board(string id) { game.TapPerson(id); game.Tick(game.definition.boardingDuration+.1f); game.hud.Refresh(); }
        private static void Finish() { game.Tick(1); game.Tick(game.definition.crossingDuration+.1f); game.Tick(game.definition.disembarkingDuration+.1f); game.hud.Refresh(); }
        private static void RuntimeTrip(string[] crew) { foreach(string id in crew) Board(id); Require(game.CanGo,"Ready to GO"); game.PrimaryAction(); Finish(); }
        private static void VerifyRuntime()
        {
            Require(!PlayerSettings.allowedAutorotateToPortrait&&!PlayerSettings.allowedAutorotateToPortraitUpsideDown&&PlayerSettings.allowedAutorotateToLandscapeLeft&&PlayerSettings.allowedAutorotateToLandscapeRight,"Landscape Player Settings");
            Require(!Screen.autorotateToPortrait&&!Screen.autorotateToPortraitUpsideDown,"Landscape runtime orientation");
            CheckPeople(); game.PrimaryAction(); Require(game.Phase==PuzzlePhase.Ready&&!game.CanGo,"Empty GO disabled");
            Board("W1"); game.Tick(60); Require(game.Phase==PuzzlePhase.Ready&&game.Session.Crossings==0,"Boarding waits indefinitely");
            Board("W2"); Board("H1"); Require(game.Session.Aboard.Count==2&&!game.Session.IsAboard("H1"),"Third person cannot board");
            Board("W1"); Require(game.Session.Aboard.Count==1&&game.people[4].transform.parent==game.boat.seat,"Remaining passenger becomes rower");
            Board("W1"); CheckPeople(); game.PrimaryAction(); game.Tick(1); game.Tick(1);
            var position=game.boat.transform.position; game.SetPaused(true); game.Tick(20); Require(position==game.boat.transform.position,"Pause freezes crossing"); game.SetPaused(false);
            var rower=game.people[4].Character;
            Require(Vector3.Distance(rower.leftArm.Find("Hand").position,game.boat.farOar.TransformPoint(0,0,-.15f))<.04f,"Scaled rower hands align with oars");
            game.Restart(); Require(game.Session.Aboard.Count==0&&game.boat.transform.position==game.leftMooring.position,"Mid-trip restart");
            foreach(var trip in FindSolution(game.Puzzle)) RuntimeTrip(trip);
            Require(game.Phase==PuzzlePhase.Completed&&game.Session.Crossings==11&&PlayerPrefs.GetInt(game.definition.CompletionKey)==1,"Full runtime solution persists completion");
            CheckPeople();
        }
        private static void CheckPeople()
        {
            Physics.SyncTransforms();
            foreach(var person in game.people)
            {
                var target=person.transform.TransformPoint(0,1.15f,0); var ray=game.levelCamera.ScreenPointToRay(game.levelCamera.WorldToScreenPoint(target));
                Require(Physics.Raycast(ray,out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==person,"Clickable person "+person.id+"; hit "+hit.collider?.name);
            }
        }
        private static void Update()
        {
            EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(!EditorApplication.isPlaying) { Cleanup(); return; }
            if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<due) return;
            try { lastFrame=Time.frameCount; steps.Dequeue()(); if(game!=null) game.hud.Refresh(); due=EditorApplication.timeSinceStartup+.7; }
            catch(Exception e) { Fail(e); }
        }
        private static void Submit(string name)
        {
            var button=ui.rootVisualElement.Q<Button>(name); Require(button!=null&&button.enabledInHierarchy,"UI action: "+name);
            using(var evt=NavigationSubmitEvent.GetPooled()) { evt.target=button; button.SendEvent(evt); } game.hud.Refresh();
        }
        private static void Save(string name)=>capture.Save(Folder+name+".png");
        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException(message); }
        private static void Fail(Exception e) { File.WriteAllText(Folder+"result.txt","FAIL: "+e); Debug.LogException(e); Cleanup(); }
        private static void Cleanup()
        {
            EditorApplication.update-=Update; steps.Clear(); capture?.Dispose(); capture=null; Application.runInBackground=background;
            if(game!=null) { if(had) PlayerPrefs.SetInt(game.definition.CompletionKey,saved); else PlayerPrefs.DeleteKey(game.definition.CompletionKey); PlayerPrefs.Save(); game.Restart(); game.enabled=true; }
        }
    }
}

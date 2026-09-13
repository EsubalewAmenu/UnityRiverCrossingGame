using System;
using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    public static class OriginalPuzzleVerification
    {
        private static readonly string[] Solution={"sheep",null,"wolf","sheep","cabbage",null,"sheep"};
        private static readonly Queue<Action> steps=new Queue<Action>();
        private static RiverPuzzleController game;
        private static UIDocument ui;
        private static LevelRenderCapture capture;
        private static string folder;
        private static bool recording,running,hadCompletion,oldBackground;
        private static int originalCompletion,frame,solutionIndex,idleFrames,lastFrame,finishFrames;
        private static double nextTime;

        [MenuItem("River Crossing/Levels/Capture Current Crossing (Play Mode)")]
        public static void CaptureCurrent()
        {
            var level=UnityEngine.Object.FindFirstObjectByType<CrossingLevelController>();
            var document=UnityEngine.Object.FindFirstObjectByType<UIDocument>();
            var shot=new LevelRenderCapture(level,document);
            double due=EditorApplication.timeSinceStartup+2;
            void Poll()
            {
                EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
                if(EditorApplication.timeSinceStartup<due) return;
                Directory.CreateDirectory("work"); shot.Save("work/current-crossing.png"); shot.Dispose(); EditorApplication.update-=Poll;
            }
            EditorApplication.update+=Poll;
        }

        [MenuItem("River Crossing/Levels/Verify and Record The Original (Play Mode)")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying||running) return;
            game=UnityEngine.Object.FindFirstObjectByType<RiverPuzzleController>();
            if(game==null) throw new InvalidOperationException("Open The Original in Play mode.");
            folder=Path.GetFullPath("work/level02-verification"); Directory.CreateDirectory(folder); Directory.CreateDirectory(Path.Combine(folder,"frames"));
            hadCompletion=PlayerPrefs.HasKey(game.definition.CompletionKey); originalCompletion=PlayerPrefs.GetInt(game.definition.CompletionKey);
            oldBackground=Application.runInBackground; Application.runInBackground=true;
            try
            {
                VerifyModel(game.Puzzle); VerifyRuntime();
                ui=game.hud.GetComponent<UIDocument>(); capture=new LevelRenderCapture(game,ui);
                game.enabled=false; game.Restart(); game.hud.Refresh();
                steps.Enqueue(()=>{ Save("01-start"); Submit("passenger-sheep"); });
                steps.Enqueue(()=>{ Save("02-sheep-selected"); Submit("crossing-action"); game.Tick(game.definition.boardingDuration+.01f); game.Tick(game.definition.crossingDuration*.5f); });
                steps.Enqueue(()=>{ Save("03-crossing"); game.Tick(game.definition.crossingDuration); game.Tick(game.definition.disembarkingDuration+.01f); });
                steps.Enqueue(()=>{ Save("04-sheep-right-bank"); Submit("undo-crossing"); Submit("passenger-cabbage"); Submit("crossing-action"); FinishAnimation(); });
                steps.Enqueue(()=>{ Require(game.Session.Phase==PuzzlePhase.Failed,"Failure UI scenario"); Save("05-unsafe-bank"); Submit("failure-undo"); });
                steps.Enqueue(()=>{ Require(game.Session.Phase==PuzzlePhase.Ready,"Undo recovered failure"); Save("06-undo"); game.Restart(); recording=true; frame=solutionIndex=idleFrames=finishFrames=0; });
                lastFrame=Time.frameCount; nextTime=EditorApplication.timeSinceStartup+3; running=true;
                EditorApplication.update+=Update;
                File.WriteAllText(Path.Combine(folder,"result.txt"),"RUNNING: model/BFS/runtime checks passed. Capturing UI and solution.\n");
            }
            catch(Exception e) { Fail(e); }
        }
        private static void VerifyModel(RiverPuzzleDefinition definition)
        {
            var s=definition.CreateSession();
            Require(!s.Select("missing"),"Unknown passenger rejected");
            s.Select("wolf"); s.Select("sheep"); Require(s.SelectedItem=="sheep"&&s.CargoCapacity==1,"Single cargo slot replaces selection");
            Require(s.BeginTrip()&&!s.BeginTrip()&&!s.Select("wolf")&&!s.Undo(),"Mid-trip inputs rejected");
            s.FinishTrip(); Require(s.Phase==PuzzlePhase.Ready&&s.BankOf("sheep")==RiverBank.Right,"Sheep first is safe");
            Require(!s.Select("wolf"),"Cannot load item from opposite bank");
            Require(s.Undo()&&s.FarmerBank==RiverBank.Left&&s.Crossings==0,"Undo restores bank and counter");
            s.Select("wolf"); s.BeginTrip(); s.FinishTrip();
            Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("sheep eats the cabbage"),"Sheep/cabbage left unattended fails");
            s.Reset(); s.Select("cabbage"); s.BeginTrip(); s.FinishTrip();
            Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("wolf eats the sheep"),"Wolf/sheep left unattended fails");
            s.Reset();
            for(int i=0;i<3;i++) Trip(s,Solution[i]);
            Require(s.Phase==PuzzlePhase.Ready&&s.FarmerBank==RiverBank.Right,"Farmer protects wolf and sheep on his bank");
            Trip(s,null); Require(s.Phase==PuzzlePhase.Failed&&s.FailureReason.Contains("Right bank"),"Unattended right bank also fails");
            s.Reset(); foreach(string id in Solution) Trip(s,id);
            Require(s.Phase==PuzzlePhase.Completed&&s.Crossings==7&&s.DeliveredCount==3&&s.FarmerBank==RiverBank.Right,"Seven-crossing solution wins");
            Require(!s.BeginTrip()&&!s.Select(null)&&!s.Undo(),"Completed puzzle stays complete");
            VerifyShortestSolution(definition);
        }
        private static void VerifyShortestSolution(RiverPuzzleDefinition definition)
        {
            var queue=new Queue<List<string>>(); queue.Enqueue(new List<string>());
            var visited=new HashSet<int>(); int shortest=-1;
            string[] options={null,"wolf","sheep","cabbage"};
            while(queue.Count>0)
            {
                var path=queue.Dequeue(); var state=definition.CreateSession(); foreach(string id in path) Trip(state,id);
                if(state.Phase==PuzzlePhase.Failed) continue;
                if(state.Phase==PuzzlePhase.Completed) { shortest=path.Count; break; }
                int key=state.FarmerBank==RiverBank.Right?8:0;
                for(int i=0;i<definition.passengers.Length;i++) if(state.BankOf(definition.passengers[i].id)==RiverBank.Right) key|=1<<i;
                if(!visited.Add(key)) continue;
                foreach(string choice in options)
                    if(choice==null||state.CanSelect(choice)) { var next=new List<string>(path){choice}; queue.Enqueue(next); }
            }
            Require(shortest==7,"Breadth-first search confirms no shorter solution");
        }
        private static void Trip(RiverPuzzleSession session,string id)
        { Require(session.Select(id)&&session.BeginTrip()&&session.FinishTrip(),"Trip must be accepted"); }
        private static void VerifyRuntime()
        {
            game.enabled=false; game.Restart(); game.SelectPassenger("sheep"); game.PrimaryAction(); game.PrimaryAction();
            game.Tick(game.definition.boardingDuration+.01f);
            Require(game.passengers[1].transform.parent==game.boat.cargoSeat&&game.traveller.transform.parent==game.boat.seat,"Farmer and single item occupy separate seats");
            game.Tick(1); Vector3 position=game.boat.transform.position;
            game.SetPaused(true); game.Tick(20); game.SelectPassenger("wolf");
            Require(game.boat.transform.position==position&&game.Session.TravellingItem=="sheep","Pause freezes movement and cargo");
            game.SetPaused(false); game.Restart();
            Require(game.boat.transform.position==game.leftMooring.position&&game.passengers[1].transform.parent==null,"Mid-trip restart restores actors");
            foreach(string id in Solution) { game.SelectPassenger(id); game.PrimaryAction(); FinishAnimation(); }
            Require(game.Session.Phase==PuzzlePhase.Completed&&PlayerPrefs.GetInt(game.definition.CompletionKey)==1,"Runtime completion saved");
            game.Restart(); Physics.SyncTransforms();
            foreach(var actor in game.passengers)
            {
                var screen=game.levelCamera.WorldToScreenPoint(actor.transform.position+Vector3.up*.65f);
                Require(Physics.Raycast(game.levelCamera.ScreenPointToRay(screen),out var hit,200)&&hit.collider.GetComponentInParent<CrossingPassenger>()==actor,"Passenger has a reachable click target: "+actor.id+"; hit "+(hit.collider!=null?hit.collider.name:"nothing"));
            }
        }
        private static void FinishAnimation()
        {
            game.Tick(game.definition.boardingDuration+.01f); game.Tick(game.definition.crossingDuration+.01f); game.Tick(game.definition.disembarkingDuration+.01f);
        }
        private static void Update()
        {
            EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(!EditorApplication.isPlaying||game==null) { Cleanup(); return; }
            if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<nextTime) return;
            lastFrame=Time.frameCount;
            try
            {
                if(!recording)
                {
                    steps.Dequeue()(); game.hud.Refresh(); nextTime=EditorApplication.timeSinceStartup+.45f; return;
                }
                capture.Save(Path.Combine(folder,"frames",frame.ToString("D4")+".png")); frame++;
                Require(frame<1000,"Recorded solution must finish");
                if(game.Session.Phase==PuzzlePhase.Ready)
                {
                    if(++idleFrames>=10&&solutionIndex<Solution.Length)
                    {
                        string id=Solution[solutionIndex++]; Submit("passenger-"+(id??"none")); Submit("crossing-action"); idleFrames=0;
                    }
                }
                if(game.Session.Phase==PuzzlePhase.Completed)
                {
                    if(++finishFrames>=25)
                    {
                        Save("07-complete");
                        File.WriteAllText(Path.Combine(folder,"result.txt"),"PASS: one-item capacity, opposite-bank selection, both predation rules, both banks, farmer protection, undo, invalid/repeated inputs, pause, restart, actor click targets, saved completion and UI solution. BFS minimum: 7 crossings.\nRecorded "+frame+" frames at 15 fps.\n");
                        File.WriteAllText(Path.Combine(folder,"frame-count.txt"),frame.ToString());
                        Debug.Log("THE ORIGINAL VERIFICATION PASSED."); Cleanup(); return;
                    }
                }
                game.Tick(1f/15); game.hud.Refresh();
            }
            catch(Exception e) { Fail(e); }
        }
        private static void Submit(string name)
        {
            var button=ui.rootVisualElement.Q<Button>(name); Require(button!=null&&button.enabledInHierarchy,"UI action available: "+name);
            using(var evt=NavigationSubmitEvent.GetPooled()) { evt.target=button; button.SendEvent(evt); }
            game.hud.Refresh();
        }
        private static void Save(string name) => capture.Save(Path.Combine(folder,name+".png"));
        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException(message); }
        private static void Fail(Exception error)
        { Debug.LogException(error); if(folder!=null) File.WriteAllText(Path.Combine(folder,"result.txt"),"FAIL: "+error); Cleanup(); }
        private static void Cleanup()
        {
            EditorApplication.update-=Update; capture?.Dispose(); capture=null; steps.Clear(); running=recording=false;
            Application.runInBackground=oldBackground;
            if(game!=null)
            {
                if(hadCompletion) PlayerPrefs.SetInt(game.definition.CompletionKey,originalCompletion); else PlayerPrefs.DeleteKey(game.definition.CompletionKey);
                PlayerPrefs.Save(); game.Restart(); game.enabled=true;
            }
        }
    }
}

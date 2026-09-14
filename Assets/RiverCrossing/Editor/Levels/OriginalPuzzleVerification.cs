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

        [MenuItem("River Crossing/Levels/Capture Current Crossing (Play Mode)")]

        public static void CaptureCurrent()

        {

            var level=UnityEngine.Object.FindFirstObjectByType<CrossingLevelController>();

            var document=UnityEngine.Object.FindFirstObjectByType<UIDocument>();

            var shot=new LevelRenderCapture(level,document);

            bool background=Application.runInBackground; Application.runInBackground=true;

            double due=EditorApplication.timeSinceStartup+2;

            void Poll()

            {

                EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();

                if(EditorApplication.timeSinceStartup<due) return;

                Directory.CreateDirectory("work"); shot.Save("work/current-crossing.png"); shot.Dispose(); Application.runInBackground=background; EditorApplication.update-=Poll;

            }

            EditorApplication.update+=Poll;

        }



        [MenuItem("River Crossing/Levels/Verify The Original (Play Mode)")]
        public static void Run() => PolishedFlowVerification.Run();
        internal static void VerifyModel(RiverPuzzleDefinition definition)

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

        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException(message); }
    }
}

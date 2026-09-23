using System;
using System.IO;
using RiverCrossing.Ads;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class LyingGuardsVerification
    {
        const string Folder="work/lying-guards-verification/";
        static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
        [MenuItem("River Crossing/Levels/Verify Lying Guards Models")]
        public static void Models()
        {
            Directory.CreateDirectory(Folder);
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/LyingGuards.asset");
            for(int setup=0;setup<4;setup++)foreach(string id in new[]{"A","B"})for(int question=0;question<3;question++)
            {
                var state=new LyingGuardsState(setup);var s=d.CreateSession();
                Check(state.DeducedLever==-1,"No hidden answer leaked");Check(state.Ask(s,id,question),"Ask on bank");
                bool safe=(setup&1)==0,truthA=(setup&2)==0,truth=id=="A"?truthA:!truthA;
                bool expected=question==0?(truth?safe:!safe):question==1?true:!safe;
                Check(state.Answer==expected,"Truth table setup "+setup+" guard "+id+" question "+question);
                Check(state.DeducedLever==(question==2?(safe?0:1):-1),"Deduction only when justified");
                Check(!state.Ask(s,id,question),"Single question");
            }
            var session=d.CreateSession();Check(!session.CanGo,"Lever required");Check(!session.AskGuard("X",0)&&!session.AskGuard("A",3),"Invalid questions rejected");
            session.Toggle("A");Check(!session.AskGuard("A",2),"Guard aboard cannot answer");Check(!session.Toggle("B"),"Capacity You plus one");session.Toggle("A");
            Check(session.AskGuard("A",2),"Valid question");string record=session.Guards.Record;int lever=session.Guards.DeducedLever;
            session.SelectLever(1-lever);session.Toggle("A");Check(session.BeginTrip()&&!session.AskGuard("B",0)&&!session.SelectLever(lever),"Transit locks");session.FinishTrip();
            Check(session.Phase==PuzzlePhase.Failed&&session.Crossings==1&&session.DeliveredCount==0,"Wrong lever sinks without delivery");Check(session.Undo()&&session.Guards.Record==record&&session.Guards.DeducedLever==lever&&!session.AskGuard("B",2),"Undo retains all knowledge and question use");
            foreach(string passenger in new[]{"A","","B"}){if(passenger!="")session.Toggle(passenger);session.SelectLever(lever);Check(session.BeginTrip()&&session.FinishTrip(),"Safe lever route");}
            Check(session.Phase==PuzzlePhase.Completed&&session.Crossings==3&&session.DeliveredCount==3,"Three-trip finish");session.Reset();Check(!session.Guards.Asked&&session.Guards.Selected==-1&&!session.CanUndo,"Fresh reset");
            // After taking A across and returning alone, A is on the other bank and cannot answer.
            var route=d.CreateSession();route.AskGuard("B",2);int safeLever=route.Guards.DeducedLever;route.SelectLever(safeLever);route.Toggle("A");route.BeginTrip();route.FinishTrip();route.BeginTrip();route.FinishTrip();
            var freshQuestion=new LyingGuardsState(0);Check(!freshQuestion.Ask(route,"A",2)&&freshQuestion.Ask(route,"B",2),"Same-bank restriction");
            ShiftingGoalVerification.Models();Check(CrossingHints.Minimum(d)==3,"Star threshold");
            File.WriteAllText(Folder+"models.txt","PASS: all 24 question/guard/setup combinations; no hidden information in deductions; one question; same-bank and aboard restrictions; capacity; transit locks; sinking; undo preserves answer/assignment; reset; three-trip finish; Level48 regressions.");
        }
        static PopulationCrossingController game;static LevelRenderCapture capture;static int stage,lever;static double due;
        static bool background,ads;static string[] keys;static int[] values;static bool[] exists;
        static VisualElement Root=>game.hud.GetComponent<UIDocument>().rootVisualElement;
        static void Click(string name){var b=Root.Q<Button>(name);Check(b!=null&&b.enabledInHierarchy,"Clickable UI "+name);b.Focus();using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=b;b.SendEvent(evt);}}
        [MenuItem("River Crossing/Levels/Verify Lying Guards Runtime")]
        public static void Runtime()
        {
            if(!EditorApplication.isPlaying)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();Check(game.Puzzle.lyingGuards,"Level49 open");
            keys=new[]{game.definition.CompletionKey,CrossingRecords.Key(game.definition)};exists=Array.ConvertAll(keys,PlayerPrefs.HasKey);values=Array.ConvertAll(keys,k=>PlayerPrefs.GetInt(k));
            background=Application.runInBackground;Application.runInBackground=true;ads=AdService.Instance.SimulateUnavailable;AdService.Instance.SimulateUnavailable=true;game.enabled=false;
            capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>(),1560,720);stage=0;due=EditorApplication.timeSinceStartup+3;File.WriteAllText(Folder+"runtime.txt","RUNNING");EditorApplication.update+=Tick;
        }
        static void Cross(){game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);game.hud.Refresh();}
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();if(EditorApplication.timeSinceStartup<due)return;
            try
            {
                if(stage==0){Check(game.Paused,"Opening rules");capture.Save(Folder+"rules.png");game.ReplayNormally();game.hud.Refresh();Click("ask-guard");}
                if(stage==1){capture.Save(Folder+"questions.png");Click("guard-question-2");Check(game.Session.Guards.Asked,"UI asks question");lever=game.Session.Guards.DeducedLever;}
                if(stage==2){capture.Save(Folder+"answer.png");Click("close-questions");game.hud.Refresh();Check(!game.Paused,"Question closes");Physics.SyncTransforms();foreach(var p in game.people){if(p.id=="You")continue;var v=game.levelCamera.WorldToViewportPoint(p.transform.TransformPoint(0,1.15f,0));Check(v.x>0&&v.x<1&&v.y>0&&v.y<1,"Visible guard");Check(Physics.Raycast(game.levelCamera.ViewportPointToRay(v),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==p,"Clickable guard");}}
                if(stage==3){capture.Save(Folder+"gameplay.png");game.TapPerson("A");game.Tick(1);game.hud.Refresh();Click(lever==0?"right-lever":"left-lever");Cross();Check(game.Phase==PuzzlePhase.Failed,"Wrong lever failure");}
                if(stage==4){capture.Save(Folder+"sunk.png");game.Undo();game.hud.Refresh();Check(game.Session.Guards.Asked&&game.Crossings==0,"Runtime undo retains answer");for(int n=0;n<3;n++){var h=CrossingHints.For(game);Check(h.crew!=null,"Public-knowledge hint");foreach(string id in h.crew)if(id!="You"){game.TapPerson(id);game.Tick(1);}game.hud.Refresh();Click(lever==0?"left-lever":"right-lever");Cross();}Check(game.Phase==PuzzlePhase.Completed&&game.Crossings==3,"Live three-trip finish");}
                if(stage==5){capture.Save(Folder+"completion.png");Check(Root.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars");File.WriteAllText(Folder+"runtime.txt","PASS: opening rules, question and answer UI, guard hit targets, lever buttons, sinking, undo, answer retained, public-knowledge hints, three-trip three-star finish.");Cleanup();return;}
                stage++;due=EditorApplication.timeSinceStartup+2;
            }
            catch(Exception e){File.WriteAllText(Folder+"runtime.txt","FAIL: "+e);Cleanup();}
        }
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();Application.runInBackground=background;AdService.Instance.SimulateUnavailable=ads;for(int i=0;i<keys.Length;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();if(game!=null)game.enabled=true;}
    }
}

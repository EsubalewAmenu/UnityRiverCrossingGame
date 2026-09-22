using System;
using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using RiverCrossing.Ads;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class PickyBoatVerification
    {
        static void Check(bool value,string message){if(!value)throw new Exception(message);}
        static void Trip(PopulationCrossingSession s,params string[] crew){foreach(var id in crew)Check(s.Toggle(id),"Board "+id);Check(s.BeginTrip()&&s.FinishTrip(),"Trip resolves");}
        [MenuItem("River Crossing/Levels/Verify Picky Boat Models")]
        public static void Models()
        {
            var d=AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/PickyBoat.asset");Check(d!=null,"Definition created");
            for(int mask=0;mask<32;mask++)
            {
                var s=d.CreateSession();var crew=new List<string>();for(int i=0;i<5;i++)if((mask&(1<<i))!=0)crew.Add(d.people[i].id);
                Check((IncompatibleCrewRule.Restriction(d.incompatibleCrew,crew)!=null)==((mask&3)==3),"All crew conflicts");
                if(crew.Count>3)continue;foreach(var id in crew)Check(s.Toggle(id),"Staging allowed");
                Check(s.CanGo==(crew.Count>0&&(mask&3)!=3),"GO agrees with crew restriction");
                if(!s.CanGo)Check(!s.BeginTrip()&&s.Crossings==0&&s.Phase==PuzzlePhase.Ready,"Invalid GO consumes no trip");
            }
            var session=d.CreateSession();session.Toggle("A");session.Toggle("B");session.Toggle("C");Check(!session.Toggle("D")&&!session.CanGo,"Capacity and incompatible triple");session.Toggle("B");Check(session.CanGo,"Unloading conflict enables GO");session.Reset();
            Trip(session,"C","D","E");Check(session.Phase==PuzzlePhase.Ready,"A and B may share unattended bank");Check(session.Undo()&&session.DeliveredCount==0&&session.Crossings==0,"Undo restores banks");
            Trip(session,"A","C","D");Trip(session,"C");Check(!session.Toggle("A"),"Opposite bank unavailable");Trip(session,"B","C","E");Check(session.Phase==PuzzlePhase.Completed&&session.Crossings==3,"Three crossing solution");
            Check(CrossingHints.Minimum(d)==3,"Hint optimum");Check(CrossingRecords.Stars(3,3)==3&&CrossingRecords.Stars(5,3)==2&&CrossingRecords.Stars(7,3)==1,"Scoring");
            session.Reset();Check(session.DeliveredCount==0&&!session.CanUndo&&!session.CanGo,"Reset");
            foreach(var item in new[]{("MadKingsCourt",7),("HungryCrew",7),("FiveCouples",11)})Check(CrossingHints.Minimum(AssetDatabase.LoadAssetAtPath<PopulationLevelDefinition>("Assets/RiverCrossing/Levels/"+item.Item1+".asset"))==item.Item2,"Previous population hint regression");
            Directory.CreateDirectory("work/picky-boat-verification");File.WriteAllText("work/picky-boat-verification/models.txt","PASS: every crew subset, A/B pair and triple block, capacity three, reversible boarding, safe shared banks, empty/cross-bank selection, undo/reset, three-trip optimum, stars, existing-level solver regressions.");
        }
        public static void Runtime()
        {
            var g=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();Check(g!=null&&g.Puzzle.levelNumber==44,"Level 44 active");
            var keys=new[]{g.definition.CompletionKey,CrossingRecords.Key(g.definition)};var exists=Array.ConvertAll(keys,PlayerPrefs.HasKey);var values=Array.ConvertAll(keys,k=>PlayerPrefs.GetInt(k));bool unavailable=AdService.Instance.SimulateUnavailable;
            try
            {
                Check(g.Paused,"Opening rules");g.ReplayNormally();Physics.SyncTransforms();
                foreach(var p in g.people){var v=g.levelCamera.WorldToViewportPoint(p.transform.TransformPoint(0,1.15f,0));Check(v.x>.03f&&v.x<.97f&&v.y>.03f&&v.y<.97f,"Visible actor "+p.id);Check(Physics.Raycast(g.levelCamera.ViewportPointToRay(v),out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==p,"Clickable actor "+p.id);}
                foreach(var id in new[]{"A","B","C"}){g.TapPerson(id);g.Tick(1);}Check(!g.CanGo&&g.Crossings==0,"Conflict blocks GO without loss");g.PrimaryAction();Check(g.Crossings==0,"Blocked GO inert");g.TapPerson("B");g.Tick(1);Check(g.CanGo,"Unload clears conflict");g.Restart();g.SetPaused(false);
                AdService.Instance.SimulateUnavailable=true;
                for(int n=0;n<9&&g.Phase==PuzzlePhase.Ready;n++){var hint=CrossingHints.For(g);Check(hint.crew!=null,"Hint exists");Check(IncompatibleCrewRule.Restriction(g.Puzzle.incompatibleCrew,hint.crew)==null,"Hint obeys pair");foreach(var id in hint.crew){g.TapPerson(id);g.Tick(1);}Check(g.CanGo,"Hint GO enabled");g.PrimaryAction();g.Tick(1);g.Tick(4);g.Tick(1);}
                g.hud.Refresh();Check(g.Phase==PuzzlePhase.Completed&&g.Crossings==3,"Live three-trip victory");Check(g.hud.GetComponent<UIDocument>().rootVisualElement.Q<Label>("completion-stars").text==CrossingRecords.StarText(3),"Three stars");
                File.WriteAllText("work/picky-boat-verification/runtime.txt","PASS: opening rules, visible/clickable actors, conflict staging and recovery, three-passenger boat, live hint-guided three-trip completion and stars.");
            }
            finally{AdService.Instance.SimulateUnavailable=unavailable;for(int i=0;i<keys.Length;i++){if(exists[i])PlayerPrefs.SetInt(keys[i],values[i]);else PlayerPrefs.DeleteKey(keys[i]);}PlayerPrefs.Save();}
        }
    }
}

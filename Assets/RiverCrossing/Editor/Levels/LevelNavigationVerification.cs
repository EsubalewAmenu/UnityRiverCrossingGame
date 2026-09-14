using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    public static class LevelNavigationVerification
    {
        private static int step;
        private static readonly System.Collections.Generic.Dictionary<string,int> scores=new System.Collections.Generic.Dictionary<string,int>();
        private static readonly System.Collections.Generic.HashSet<string> missingScores=new System.Collections.Generic.HashSet<string>();
        private static void RestoreScores(){foreach(var p in scores)PlayerPrefs.SetInt(p.Key,p.Value);foreach(var key in missingScores)PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
        private static double deadline;
        private static bool oldBackground;
        [MenuItem("River Crossing/Levels/Verify Home and Play Navigation (Play Mode)")]
        public static void Run()
        {
            if (!EditorApplication.isPlaying) return;
            scores.Clear();missingScores.Clear();for(int i=1;i<=5;i++){string key="RiverCrossing.Progress.Level"+i+".BestCrossings";if(PlayerPrefs.HasKey(key))scores[key]=PlayerPrefs.GetInt(key);else missingScores.Add(key);}
            oldBackground=Application.runInBackground; Application.runInBackground=true;
            var game=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>();
            if(game==null) throw new InvalidOperationException("Start from Level 0 in Play mode.");
            game.SetPaused(false); game.hud.Refresh();
            Physics.SyncTransforms();
            CheckTarget(game.levelCamera,game.traveller.transform.position+Vector3.up,typeof(CrossingCharacter));
            CheckTarget(game.levelCamera,game.boat.transform.position+Vector3.up*.3f,typeof(CrossingBoat));
            Submit(game.hud.GetComponent<UIDocument>().rootVisualElement,"home-level");
            step=0; deadline=EditorApplication.timeSinceStartup+120;
            EditorApplication.update-=Tick; EditorApplication.update+=Tick;
        }
        private static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(!EditorApplication.isPlaying) { EditorApplication.update-=Tick; return; }
                if(EditorApplication.timeSinceStartup>deadline) throw new TimeoutException("Menu/level navigation timed out at step "+step);
                if(step==0)
                {
                    var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>(); if(menu==null) return;
                    var root=menu.GetComponent<UIDocument>().rootVisualElement;
                    if(root.Q<Button>("play-button")==null) return;
                    Submit(root,"play-button");
                    if(root.Q("levels-dialog")==null) throw new InvalidOperationException("Play did not open levels.");
                    Submit(root,"level-0"); step=1;
                }
                else if(step==1)
                {
                    var game=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>(); if(game==null) return;
                    if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("crossing-action")==null) return;
                    game.SetPaused(false); game.hud.Refresh();
                    if(game.Session.Phase!=CrossingPhase.AwaitingBoarding) throw new InvalidOperationException("Level did not start fresh.");
                    bool had=PlayerPrefs.HasKey(game.definition.CompletionKey); int saved=PlayerPrefs.GetInt(game.definition.CompletionKey);
                    game.TapTraveller(); game.Tick(game.definition.boardingDuration+.1f);
                    game.PrimaryAction(); game.Tick(game.definition.crossingDuration+.1f);
                    game.PrimaryAction(); game.Tick(game.definition.disembarkingDuration+.1f); game.hud.Refresh();
                    if(had) PlayerPrefs.SetInt(game.definition.CompletionKey,saved); else PlayerPrefs.DeleteKey(game.definition.CompletionKey); PlayerPrefs.Save();
                    Submit(game.hud.GetComponent<UIDocument>().rootVisualElement,"next-level"); step=2;
                }
                else if(step==2||step==4)
                {
                    var puzzle=UnityEngine.Object.FindFirstObjectByType<RiverPuzzleController>(); if(puzzle==null) return;
                    var root=puzzle.hud.GetComponent<UIDocument>().rootVisualElement;
                    if(root.Q<Button>("crossing-action")==null) return;
                    puzzle.SetPaused(false); puzzle.hud.Refresh();
                    if(puzzle.Session.Crossings!=0||puzzle.Session.Phase!=PuzzlePhase.Ready) throw new InvalidOperationException("Puzzle must start fresh.");
                    if(step==2) { Submit(root,"home-level"); step=3; return; }
                    bool had=PlayerPrefs.HasKey(puzzle.definition.CompletionKey); int saved=PlayerPrefs.GetInt(puzzle.definition.CompletionKey);
                    try
                    {
                        foreach(string item in new string[]{"sheep",null,"wolf","sheep","cabbage",null,"sheep"})
                        {
                            puzzle.TapFarmer(); puzzle.Tick(puzzle.definition.boardingDuration+.1f);
                            if(item!=null) { puzzle.SelectPassenger(item); puzzle.Tick(puzzle.definition.boardingDuration+.1f); }
                            puzzle.PrimaryAction(); puzzle.Tick(1); puzzle.Tick(puzzle.definition.crossingDuration+.1f); puzzle.Tick(puzzle.definition.disembarkingDuration+.1f);
                        }
                        if(puzzle.Phase!=PuzzlePhase.Completed) throw new InvalidOperationException("Original solution failed.");
                        puzzle.hud.Refresh(); Submit(root,"next-level"); step=5;
                    }
                    finally { if(had) PlayerPrefs.SetInt(puzzle.definition.CompletionKey,saved); else PlayerPrefs.DeleteKey(puzzle.definition.CompletionKey); PlayerPrefs.Save(); }
                }
                else if(step==3)
                {
                    var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>(); if(menu==null) return;
                    var root=menu.GetComponent<UIDocument>().rootVisualElement; if(root.Q<Button>("play-button")==null) return;
                    Submit(root,"play-button"); Submit(root,"level-1"); step=4;
                }
                else if(step==5||step==7)
                {
                    var ferry=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>(); if(ferry==null) return;
                    var root=ferry.hud.GetComponent<UIDocument>().rootVisualElement; if(root.Q<Button>("crossing-action")==null) return;
                    ferry.SetPaused(false); ferry.hud.Refresh();
                    if(ferry.Crossings!=0||ferry.Phase!=PuzzlePhase.Ready||ferry.PassengerCount!=6) throw new InvalidOperationException("Level 2 did not start fresh.");
                    if(step==5) { Submit(root,"home-level"); step=6; return; }
                    bool had=PlayerPrefs.HasKey(ferry.definition.CompletionKey); int saved=PlayerPrefs.GetInt(ferry.definition.CompletionKey);
                    try
                    {
                        foreach(var crew in MissionariesVerification.FindSolution(ferry.Puzzle))
                        {
                            foreach(string id in crew) { ferry.TapPerson(id); ferry.Tick(ferry.definition.boardingDuration+.1f); }
                            ferry.PrimaryAction(); ferry.Tick(1); ferry.Tick(ferry.definition.crossingDuration+.1f); ferry.Tick(ferry.definition.disembarkingDuration+.1f);
                        }
                        ferry.hud.Refresh(); Submit(root,"next-level"); step=8;
                    }
                    finally { if(had) PlayerPrefs.SetInt(ferry.definition.CompletionKey,saved); else PlayerPrefs.DeleteKey(ferry.definition.CompletionKey); PlayerPrefs.Save(); }
                }
                else if(step==6)
                {
                    var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>(); if(menu==null) return;
                    var root=menu.GetComponent<UIDocument>().rootVisualElement; if(root.Q<Button>("play-button")==null) return;
                    Submit(root,"play-button"); Submit(root,"level-2"); step=7;
                }
                else if(step==8||step==10)
                {
                    var ferry=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>(); if(ferry==null||ferry.definition.levelNumber!=3) return;
                    var root=ferry.hud.GetComponent<UIDocument>().rootVisualElement; if(root.Q<Button>("crossing-action")==null) return;
                    ferry.SetPaused(false); ferry.hud.Refresh();
                    if(ferry.Crossings!=0||ferry.Phase!=PuzzlePhase.Ready||!ferry.Puzzle.jealousCouples) throw new InvalidOperationException("Couples must start fresh.");
                    if(step==8) { Submit(root,"home-level"); step=9; return; }
                    bool had=PlayerPrefs.HasKey(ferry.definition.CompletionKey);int previous=PlayerPrefs.GetInt(ferry.definition.CompletionKey);
                    try
                    {
                        for(int i=0;ferry.Phase!=PuzzlePhase.Completed&&i<20;i++)
                        {
                            foreach(string id in CrossingHints.For(ferry).crew){ferry.TapPerson(id);ferry.Tick(ferry.definition.boardingDuration+.1f);}
                            ferry.PrimaryAction();ferry.Tick(1);ferry.Tick(ferry.definition.crossingDuration+.1f);ferry.Tick(ferry.definition.disembarkingDuration+.1f);
                        }
                        ferry.hud.Refresh();Submit(root,"next-level");step=11;
                    }
                    finally{if(had)PlayerPrefs.SetInt(ferry.definition.CompletionKey,previous);else PlayerPrefs.DeleteKey(ferry.definition.CompletionKey);PlayerPrefs.Save();}
                }
                else if(step==9)
                {
                    var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>(); if(menu==null) return;
                    var root=menu.GetComponent<UIDocument>().rootVisualElement; if(root.Q<Button>("play-button")==null) return;
                    Submit(root,"play-button"); Submit(root,"level-3"); step=10;
                }
                else if(step==11||step==13)
                {
                    var family=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(family==null||family.definition.levelNumber!=4)return;
                    var root=family.hud.GetComponent<UIDocument>().rootVisualElement;if(root.Q<Button>("resume-level")==null)return;
                    if(!family.Paused||family.Crossings!=0||family.Session.AboardWeightKg!=0||family.Puzzle.weightCapacityKg!=80)throw new InvalidOperationException("Family starts paused with empty 80 kg boat");
                    Submit(root,"resume-level");family.hud.Refresh();
                    if(step==11){Submit(root,"home-level");step=12;return;}
                    Directory.CreateDirectory("work/family-verification");File.WriteAllText("work/family-verification/navigation.txt","PASS: Home/menu and Next Level navigation through levels 0–4; Family opens with instructions, zero crossings and an empty 80 kg boat.\n");
                    RestoreScores();Application.runInBackground=oldBackground;EditorApplication.update-=Tick;
                }
                else if(step==12)
                {
                    var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>();if(menu==null)return;var root=menu.GetComponent<UIDocument>().rootVisualElement;if(root.Q<Button>("play-button")==null)return;
                    Submit(root,"play-button");Submit(root,"level-4");step=13;
                }
            }
            catch(Exception e) { RestoreScores();Debug.LogException(e); Application.runInBackground=oldBackground; EditorApplication.update-=Tick; }
        }
        private static void CheckTarget(Camera camera,Vector3 target,Type type)
        {
            var screen=camera.WorldToScreenPoint(target);
            if(!Physics.Raycast(camera.ScreenPointToRay(screen),out var hit,200)||hit.collider.GetComponentInParent(type)==null)
                throw new InvalidOperationException("World interaction target is not reachable: "+type.Name);
        }
        private static void Submit(VisualElement root,string name)
        {
            var button=root.Q<Button>(name);
            if(button==null||!button.enabledInHierarchy) throw new InvalidOperationException("Missing navigation button: "+name);
            using(var evt=NavigationSubmitEvent.GetPooled()) { evt.target=button; button.SendEvent(evt); }
        }
    }
}

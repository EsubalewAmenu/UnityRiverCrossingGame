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
        private static double deadline;
        private static bool oldBackground;
        [MenuItem("River Crossing/Levels/Verify Home and Play Navigation (Play Mode)")]
        public static void Run()
        {
            if (!EditorApplication.isPlaying) return;
            oldBackground=Application.runInBackground; Application.runInBackground=true;
            var game=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>();
            if(game==null) throw new InvalidOperationException("Start from Level 1 in Play mode.");
            Physics.SyncTransforms();
            CheckTarget(game.levelCamera,game.traveller.transform.position+Vector3.up,typeof(CrossingCharacter));
            CheckTarget(game.levelCamera,game.boat.transform.position+Vector3.up*.3f,typeof(CrossingBoat));
            Submit(game.hud.GetComponent<UIDocument>().rootVisualElement,"home-level");
            step=0; deadline=EditorApplication.timeSinceStartup+40;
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
                    Submit(root,"level-1"); step=1;
                }
                else if(step==1)
                {
                    var game=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>(); if(game==null) return;
                    if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("crossing-action")==null) return;
                    if(game.Session.Phase!=CrossingPhase.AwaitingBoarding) throw new InvalidOperationException("Level did not start fresh.");
                    bool had=PlayerPrefs.HasKey(game.definition.CompletionKey); int saved=PlayerPrefs.GetInt(game.definition.CompletionKey);
                    game.PrimaryAction(); game.Tick(game.definition.boardingDuration+.1f);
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
                    if(puzzle.Session.Crossings!=0||puzzle.Session.Phase!=PuzzlePhase.Ready) throw new InvalidOperationException("Puzzle must start fresh.");
                    if(step==2) { Submit(root,"home-level"); step=3; return; }
                    Directory.CreateDirectory("work/level02-verification");
                    File.WriteAllText("work/level02-verification/navigation.txt","PASS: intro actor raycasts; Home → landing → Level 1; intro completion → Next Level → Level 2; Level 2 Home → landing → Level 2; fresh level state.\n");
                    Debug.Log("LEVEL NAVIGATION VERIFICATION PASSED.");
                    Application.runInBackground=oldBackground;
                    EditorApplication.update-=Tick;
                }
                else if(step==3)
                {
                    var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>(); if(menu==null) return;
                    var root=menu.GetComponent<UIDocument>().rootVisualElement; if(root.Q<Button>("play-button")==null) return;
                    Submit(root,"play-button"); Submit(root,"level-2"); step=4;
                }
            }
            catch(Exception e) { Debug.LogException(e); Application.runInBackground=oldBackground; EditorApplication.update-=Tick; }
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

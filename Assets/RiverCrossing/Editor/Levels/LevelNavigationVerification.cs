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
        [MenuItem("River Crossing/Levels/Verify Home and Play Navigation (Play Mode)")]
        public static void Run()
        {
            if (!EditorApplication.isPlaying) return;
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
            try
            {
                if(!EditorApplication.isPlaying) { EditorApplication.update-=Tick; return; }
                if(EditorApplication.timeSinceStartup>deadline) throw new TimeoutException("Menu/level navigation timed out.");
                if(step==0)
                {
                    var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>(); if(menu==null) return;
                    var root=menu.GetComponent<UIDocument>().rootVisualElement;
                    if(root.Q<Button>("play-button")==null) return;
                    Submit(root,"play-button");
                    if(root.Q("levels-dialog")==null) throw new InvalidOperationException("Play did not open levels.");
                    Submit(root,"level-1"); step=1;
                }
                else
                {
                    var game=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>(); if(game==null) return;
                    if(game.hud.GetComponent<UIDocument>().rootVisualElement.Q<Button>("crossing-action")==null) return;
                    if(game.Session.Phase!=CrossingPhase.AwaitingBoarding) throw new InvalidOperationException("Level did not start fresh.");
                    Directory.CreateDirectory("work/level01-verification");
                    File.WriteAllText("work/level01-verification/navigation.txt","PASS: traveller/boat raycast targets, Level 1 Home → landing Play → Level 1, and fresh tutorial state.\n");
                    Debug.Log("LEVEL NAVIGATION VERIFICATION PASSED.");
                    EditorApplication.update-=Tick;
                }
            }
            catch(Exception e) { Debug.LogException(e); EditorApplication.update-=Tick; }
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

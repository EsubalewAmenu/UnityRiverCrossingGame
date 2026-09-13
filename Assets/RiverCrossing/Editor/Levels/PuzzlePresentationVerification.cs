using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    public static class PuzzlePresentationVerification
    {
        private static RiverPuzzleController game;
        private static UIDocument ui;
        private static LevelRenderCapture capture;
        private static int step;
        private static double due;
        private static bool oldBackground;
        [MenuItem("River Crossing/Levels/Verify Puzzle Presentation (Play Mode)")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying) return;
            game=UnityEngine.Object.FindFirstObjectByType<RiverPuzzleController>();
            ui=game.hud.GetComponent<UIDocument>(); oldBackground=Application.runInBackground; Application.runInBackground=true;
            try
            {
                game.Restart(); game.traveller.transform.position=game.rightLanding.position;
                foreach(var actor in game.passengers) actor.PlaceOn(RiverBank.Right);
                Physics.SyncTransforms();
                foreach(var actor in game.passengers)
                {
                    var point=game.levelCamera.WorldToScreenPoint(actor.transform.position+Vector3.up*.65f);
                    Require(Physics.Raycast(game.levelCamera.ScreenPointToRay(point),out var hit,200)&&hit.collider.GetComponentInParent<CrossingPassenger>()==actor,"Right bank click target: "+actor.id+" hit "+hit.collider?.name);
                }
                game.Restart(); capture=new LevelRenderCapture(game,ui); Submit("rules-button");
                Require(game.Paused,"Rules pause the game");
                step=0; due=EditorApplication.timeSinceStartup+2; EditorApplication.update+=Update;
            }
            catch(Exception e) { Fail(e); }
        }
        private static void Update()
        {
            EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(!EditorApplication.isPlaying) { Cleanup(); return; }
            if(EditorApplication.timeSinceStartup<due) return;
            try
            {
                if(step==0)
                {
                    Bounds("puzzle-paused"); capture.Save("work/level02-verification/08-rules.png"); Submit("resume-level");
                    Require(!game.Paused,"Rules resume the game"); capture.Dispose(); capture=new LevelRenderCapture(game,ui,720,1280);
                }
                else if(step==1)
                {
                    foreach(string name in new[]{"passenger-none","passenger-wolf","passenger-sheep","passenger-cabbage","crossing-action","home-level","rules-button"}) Bounds(name);
                    capture.Save("work/level02-verification/09-portrait.png"); Submit("rules-button");
                }
                else
                {
                    Bounds("puzzle-paused"); capture.Save("work/level02-verification/10-portrait-rules.png");
                    File.WriteAllText("work/level02-verification/presentation.txt","PASS: right-bank actor click targets, Rules pause/resume, landscape rules panel, portrait action and modal bounds.\n");
                    Cleanup(); return;
                }
                step++; due=EditorApplication.timeSinceStartup+1;
            }
            catch(Exception e) { Fail(e); }
        }
        private static void Bounds(string name)
        {
            var element=ui.rootVisualElement.Q(name); var rect=element.worldBound; var root=ui.rootVisualElement.worldBound;
            Require(rect.width>0&&rect.height>0&&rect.xMin>=root.xMin-1&&rect.yMin>=root.yMin-1&&rect.xMax<=root.xMax+1&&rect.yMax<=root.yMax+1,"Visible bounds: "+name);
        }
        private static void Submit(string name)
        {
            var button=ui.rootVisualElement.Q<Button>(name);
            using(var evt=NavigationSubmitEvent.GetPooled()) { evt.target=button; button.SendEvent(evt); } game.hud.Refresh();
        }
        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException(message); }
        private static void Fail(Exception e) { File.WriteAllText("work/level02-verification/presentation.txt","FAIL: "+e); Debug.LogException(e); Cleanup(); }
        private static void Cleanup()
        {
            EditorApplication.update-=Update; capture?.Dispose(); capture=null;
            Application.runInBackground=oldBackground; if(game!=null) game.Restart();
        }
    }
}

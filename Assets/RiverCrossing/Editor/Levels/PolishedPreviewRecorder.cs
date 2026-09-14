using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class PolishedPreviewRecorder
    {
        private static RiverPuzzleController game;
        private static LevelRenderCapture capture;
        private static int frame,lastFrame;
        private static bool background;
        private static double due;
        [MenuItem("River Crossing/Polish/Record Boarding and Return")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying) return;
            game=UnityEngine.Object.FindFirstObjectByType<RiverPuzzleController>();
            game.enabled=false; game.Restart(); background=Application.runInBackground; Application.runInBackground=true;
            capture=new LevelRenderCapture(game,game.hud.GetComponent<UIDocument>());
            Directory.CreateDirectory("work/polish-preview/frames"); frame=0; lastFrame=Time.frameCount; due=EditorApplication.timeSinceStartup+3;
            EditorApplication.update+=Tick;
        }
        private static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            if(!EditorApplication.isPlaying) { Cleanup(); return; }
            if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<due) return;
            lastFrame=Time.frameCount;
            try
            {
                capture.Save("work/polish-preview/frames/"+frame.ToString("D4")+".png");
                if(frame==0) capture.Save("Documentation/PolishedPreview.png");
                if(frame==15) game.TapFarmer();
                if(frame==50) game.SelectPassenger("sheep");
                if(frame==85) game.PrimaryAction();
                if(frame==175) game.TapFarmer();
                if(frame==210) game.PrimaryAction();
                if(frame==245) capture.Save("Documentation/ReturnCrossing.png");
                game.Tick(1f/15); game.hud.Refresh();
                if(++frame>=315)
                {
                    if(game.Session.Crossings!=2||game.Session.Phase!=PuzzlePhase.Ready) throw new Exception("Preview must finish two safe crossings.");
                    File.WriteAllText("work/polish-preview/result.txt","PASS: 315 frames / 15 fps; farmer boards and waits, sheep boards and waits, GO outbound, farmer returns with rotated boat.\n"); Cleanup();
                }
            }
            catch(Exception e) { File.WriteAllText("work/polish-preview/result.txt","FAIL: "+e); Debug.LogException(e); Cleanup(); }
        }
        private static void Cleanup()
        {
            EditorApplication.update-=Tick; capture?.Dispose(); capture=null; Application.runInBackground=background;
            if(game!=null) { game.Restart(); game.enabled=true; }
        }
    }
}

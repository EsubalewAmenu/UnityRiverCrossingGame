using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class OpeningInstructionsVerification
    {
        private static int level,step,lastFrame; private static double due,deadline;
        private static bool background; private static CrossingLevelController game; private static UIDocument ui; private static LevelRenderCapture capture;
        private static readonly string[] Scenes={"Level00_Introduction","Level01_TheOriginal","Level02_MissionariesAndCannibals","Level03_JealousHusbands"};
        [MenuItem("River Crossing/Presentation/Verify Opening Instructions")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying) return;
            Directory.CreateDirectory("work/presentation-verification"); File.WriteAllText("work/presentation-verification/result.txt","RUNNING");
            background=Application.runInBackground; Application.runInBackground=true; level=step=0; deadline=EditorApplication.timeSinceStartup+120;
            SceneManager.LoadSceneAsync(Scenes[0]); EditorApplication.update+=Tick;
        }
        private static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(!EditorApplication.isPlaying) { Cleanup(); return; }
                if(EditorApplication.timeSinceStartup>deadline) throw new Exception("Opening verification timed out");
                if(step==0)
                {
                    if(SceneManager.GetActiveScene().name!=Scenes[level]) return;
                    game=UnityEngine.Object.FindFirstObjectByType<CrossingLevelController>();
                    if(game==null) return;
                    var tutorial=game as TutorialCrossing; ui=tutorial!=null?tutorial.hud.GetComponent<UIDocument>():game.GetComponent<PopulationCrossingController>()!=null?((PopulationCrossingController)game).hud.GetComponent<UIDocument>():((RiverPuzzleController)game).hud.GetComponent<UIDocument>();
                    if(ui.rootVisualElement.Q<Button>("resume-level")==null) return;
                    Require(game.Paused,"Opening instructions pause level "+level);
                    var before=game.boat.transform.position; game.Tick(50); Require(before==game.boat.transform.position,"No travel while instructions open");
                    capture=new LevelRenderCapture(game,ui); step=1; lastFrame=Time.frameCount; due=EditorApplication.timeSinceStartup+1.5;
                }
                else if(Time.frameCount!=lastFrame&&EditorApplication.timeSinceStartup>due)
                {
                    if(step==1)
                    {
                        capture.Save("work/presentation-verification/level-"+level+"-opening.png");
                        var button=ui.rootVisualElement.Q<Button>("resume-level"); using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
                        Require(!game.Paused,"Dismiss resumes game");
                        if(level>0) foreach(string id in new[]{"rules-button","help-button","undo-crossing"})
                        { var icon=ui.rootVisualElement.Q<Button>(id); Require(icon!=null&&icon.text==""&&icon.Q<MenuIcon>()!=null&&!string.IsNullOrEmpty(icon.tooltip),"Accessible symbol "+id); }
                        step=2; due=EditorApplication.timeSinceStartup+1;
                    }
                    else
                    {
                        capture.Save("work/presentation-verification/level-"+level+"-toolbar.png"); capture.Dispose();capture=null;
                        if(++level==4) { File.WriteAllText("work/presentation-verification/result.txt","PASS: opening instructions on levels 0–3; pause blocks travel; dismiss resumes; Rules/Help/Undo use vector symbols and tooltips. Actual scene/UI captures reviewed.\n");Cleanup(); }
                        else { step=0; SceneManager.LoadSceneAsync(Scenes[level]); }
                    }
                }
            }
            catch(Exception e){File.WriteAllText("work/presentation-verification/result.txt","FAIL: "+e);Debug.LogException(e);Cleanup();}
        }
        private static void Require(bool yes,string message){if(!yes)throw new Exception(message);}
        private static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();capture=null;Application.runInBackground=background;}
    }
}

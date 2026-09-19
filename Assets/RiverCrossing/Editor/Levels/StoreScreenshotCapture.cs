using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
 public static class StoreScreenshotCapture
 {
  static readonly string[] scenes={"Level01_TheOriginal","Level05_BridgeAndTorch","Level23_TwoRafts","Level24_VampireHunters"};
  static int index,step;static double due,deadline;static bool background;static AsyncOperation loading;static CrossingLevelController game;static LevelRenderCapture capture;
  [MenuItem("River Crossing/Release/Capture Store Screenshots")]
  public static void Run(){if(!EditorApplication.isPlaying)return;Directory.CreateDirectory("Documentation/StoreListing");File.WriteAllText("work/release/screenshots.txt","RUNNING");background=Application.runInBackground;Application.runInBackground=true;index=step=0;deadline=EditorApplication.timeSinceStartup+180;loading=SceneManager.LoadSceneAsync(scenes[index]);EditorApplication.update+=Tick;}
  static void Tick(){EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();try{if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Screenshot timeout");if(EditorApplication.timeSinceStartup<due)return;if(step==0){if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<CrossingLevelController>();UIDocument ui=null;foreach(var candidate in UnityEngine.Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))if(candidate.rootVisualElement.Q<Button>("resume-level")!=null){ui=candidate;break;}if(ui==null||ui.rootVisualElement.Q<Button>("resume-level")==null)return;game.SetPaused(false);game.enabled=false;capture=new LevelRenderCapture(game,ui,1920,1080);step=1;due=EditorApplication.timeSinceStartup+3;return;}capture.Save("Documentation/StoreListing/Gameplay-"+(index+1)+".png");capture.Dispose();capture=null;game.enabled=true;if(++index==scenes.Length){File.WriteAllText("work/release/screenshots.txt","PASS: four 1920x1080 gameplay captures");Cleanup();return;}loading=SceneManager.LoadSceneAsync(scenes[index]);step=0;}catch(Exception e){File.WriteAllText("work/release/screenshots.txt","FAIL: "+e.Message);Cleanup();}}
  static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();capture=null;Application.runInBackground=background;if(game!=null)game.enabled=true;}
 }
}

using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
 public static class HeavyFamilyNavigationVerification
 {
  static int step;static double deadline;static bool background;
  [MenuItem("River Crossing/Levels/Verify Heavy Family Navigation")]
  public static void Run(){if(!EditorApplication.isPlaying)return;step=0;background=Application.runInBackground;Application.runInBackground=true;deadline=EditorApplication.timeSinceStartup+60;SceneManager.LoadSceneAsync("Level19_ScientistsAndSlime");EditorApplication.update+=Tick;}
  static void Submit(VisualElement root,string name){var button=root.Q<Button>(name);if(button==null||!button.enabledInHierarchy)throw new Exception("Missing button "+name);using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}}
  static void Tick()
  {
   EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
   try{
    if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Navigation timeout");
    if(step==0){var family=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(family==null||SceneManager.GetActiveScene().name!="Level19_ScientistsAndSlime")return;if(!family.HasNextLevel)throw new Exception("Previous level next scene missing");family.GoToNextLevel();step++;}
    else if(step==1||step==3){var game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game==null||SceneManager.GetActiveScene().name!="Level20_HeavyFamily")return;var root=game.hud.GetComponent<UIDocument>().rootVisualElement;if(root.Q<Button>("resume-level")==null)return;if(!game.Paused||game.Crossings!=0||game.DeliveredCount!=0)throw new Exception("Level 20 must open fresh with rules");if(step==3){End(null);return;}Submit(root,"resume-level");game.hud.Refresh();Submit(root,"home-level");step++;}
    else {var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>();if(menu==null)return;var root=menu.GetComponent<UIDocument>().rootVisualElement;if(root.Q<Button>("play-button")==null)return;Submit(root,"play-button");if(root.Q("level-20").Q(className:"level-thumbnail").resolvedStyle.backgroundImage.texture==null)throw new Exception("Level thumbnail missing");Submit(root,"level-20");step++;}
   }catch(Exception e){End(e);}
  }
  static void End(Exception e){EditorApplication.update-=Tick;Application.runInBackground=background;File.WriteAllText("work/heavy-family-verification/navigation.txt",e==null?"PASS: Scientists and Slime links to Heavy Family; Home returns to landing; gallery has Level 20 thumbnail and opens a fresh level with automatic rules.":"FAIL: "+e);}
 }
}


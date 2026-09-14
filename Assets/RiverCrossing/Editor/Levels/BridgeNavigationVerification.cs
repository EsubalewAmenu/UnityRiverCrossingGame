using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
 public static class BridgeNavigationVerification
 {
  static int step;static double deadline;static bool background;
  [MenuItem("River Crossing/Levels/Verify Bridge Navigation")]
  public static void Run(){if(!EditorApplication.isPlaying)return;step=0;background=Application.runInBackground;Application.runInBackground=true;deadline=EditorApplication.timeSinceStartup+60;SceneManager.LoadSceneAsync("Level04_FamilyTrip");EditorApplication.update+=Tick;}
  static void Submit(VisualElement root,string name){var button=root.Q<Button>(name);if(button==null||!button.enabledInHierarchy)throw new Exception("Missing button "+name);using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}}
  static void Tick()
  {
   EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
   try{
    if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Navigation timeout");
    if(step==0){var family=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(family==null||SceneManager.GetActiveScene().name!="Level04_FamilyTrip")return;if(!family.HasNextLevel)throw new Exception("Family next scene missing");family.GoToNextLevel();step++;}
    else if(step==1||step==3){var game=UnityEngine.Object.FindFirstObjectByType<BridgeController>();if(game==null)return;var root=game.hud.GetComponent<UIDocument>().rootVisualElement;if(root.Q<Button>("resume-level")==null)return;if(!game.Paused||game.Session.UsedMinutes!=0||game.Session.RightMask!=0)throw new Exception("Bridge must open fresh with rules");if(step==3){End(null);return;}Submit(root,"resume-level");game.hud.Refresh();Submit(root,"home-level");step++;}
    else {var menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>();if(menu==null)return;var root=menu.GetComponent<UIDocument>().rootVisualElement;if(root.Q<Button>("play-button")==null)return;Submit(root,"play-button");if(root.Q("level-5").Q(className:"level-thumbnail").resolvedStyle.backgroundImage.texture==null)throw new Exception("Bridge thumbnail missing");Submit(root,"level-5");step++;}
   }catch(Exception e){End(e);}
  }
  static void End(Exception e){EditorApplication.update-=Tick;Application.runInBackground=background;File.WriteAllText("work/bridge-verification/navigation.txt",e==null?"PASS: Family Trip links to Bridge and Torch; Home returns to landing; gallery has bridge thumbnail and opens a fresh level with automatic rules.":"FAIL: "+e);}
 }
}


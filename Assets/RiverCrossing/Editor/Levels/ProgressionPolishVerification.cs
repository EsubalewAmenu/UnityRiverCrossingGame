using System;
using System.Collections.Generic;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    public static class ProgressionPolishVerification
    {
        static readonly Dictionary<string,int> saved=new Dictionary<string,int>();
        static readonly HashSet<string> missing=new HashSet<string>();
        static AsyncOperation loading;static int step,frame;static double due,deadline;static bool background;
        static LandingPage menu;static UIDocument ui;static PopulationCrossingController game;
        static LevelRenderCapture capture;static RenderTexture galleryTexture,oldPanel;
        const string Folder="work/progression-polish/";
        [MenuItem("River Crossing/Polish/Verify Progression and Popups")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;
            Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"result.txt","RUNNING");saved.Clear();missing.Clear();
            for(int i=0;i<50;i++)foreach(string suffix in new[]{"",".BestCrossings",".BestMinutes"}){string key=CrossingRecords.CompletionKey(i)+suffix;if(PlayerPrefs.HasKey(key))saved[key]=PlayerPrefs.GetInt(key);else missing.Add(key);PlayerPrefs.DeleteKey(key);}
            background=Application.runInBackground;Application.runInBackground=true;step=0;frame=-1;due=0;deadline=EditorApplication.timeSinceStartup+180;
            loading=SceneManager.LoadSceneAsync("LandingPage");EditorApplication.update+=Tick;
        }
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(!EditorApplication.isPlaying)throw new Exception("Play stopped during verification");
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Verification timed out at "+step);
                if(Time.frameCount==frame||EditorApplication.timeSinceStartup<due)return;frame=Time.frameCount;
                if(step==0)
                {
                    if(!loading.isDone)return;menu=UnityEngine.Object.FindFirstObjectByType<LandingPage>();if(menu==null)return;ui=menu.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("play-button")==null)return;
                    oldPanel=ui.panelSettings.targetTexture;galleryTexture=new RenderTexture(1280,720,24);galleryTexture.Create();ui.panelSettings.targetTexture=galleryTexture;
                    menu.OpenLevels();
                }
                else if(step==1)
                {
                    Require(ui.rootVisualElement.Q<Button>("level-0").enabledInHierarchy,"Introduction unlocked on a fresh profile");
                    for(int i=1;i<50;i++){var tile=ui.rootVisualElement.Q<Button>("level-"+i);Require(!tile.enabledInHierarchy&&tile.Q("level-lock")!=null,"Locked icon and disabled level "+i);}
                    menu.OpenLevel(2);Require(SceneManager.GetActiveScene().name=="LandingPage","Direct locked-level action rejected");SaveGallery("fresh-profile");
                    for(int i=0;i<19;i++)PlayerPrefs.SetInt(CrossingRecords.CompletionKey(i),1);
                    PlayerPrefs.SetInt(CrossingRecords.CompletionKey(18)+".BestCrossings",11);menu.OpenLevels();
                }
                else if(step==2)
                {
                    var gallery=ui.rootVisualElement.Q<ScrollView>("level-gallery");var latest=ui.rootVisualElement.Q<Button>("level-19");
                    Require(latest.enabledInHierarchy&&!ui.rootVisualElement.Q<Button>("level-20").enabledInHierarchy,"Only previous completion unlocks next level");
                    Require(gallery.scrollOffset.x>0&&gallery.contentViewport.worldBound.Overlaps(latest.worldBound),"Gallery automatically reaches last unlocked level");
                    Require(ui.rootVisualElement.Q("level-18").Q<Label>(className:"card-stars").text=="★★☆","Saved best migrates to two stars");
                    Require(CrossingRecords.Stars(7,7)==3&&CrossingRecords.Stars(9,7)==2&&CrossingRecords.Stars(10,7)==1,"Star boundaries");
                    Require(CrossingRecords.Stars(15,15)==3&&CrossingRecords.Stars(17,15)==2&&CrossingRecords.Stars(18,15)==1,"Bridge minute boundaries");
                    SaveGallery("last-unlocked");RestorePanel();
                    for(int i=0;i<50;i++)foreach(string suffix in new[]{"",".BestCrossings",".BestMinutes"})PlayerPrefs.DeleteKey(CrossingRecords.CompletionKey(i)+suffix);
                    SceneManager.LoadSceneAsync("Level02_MissionariesAndCannibals");
                }
                else if(step==3)
                {
                    game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game==null||SceneManager.GetActiveScene().name!="Level02_MissionariesAndCannibals")return;
                    ui=game.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;
                    game.enabled=false;Require(game.Paused,"Opening rules pause play");capture=new LevelRenderCapture(game,ui);
                }
                else if(step==4)
                {
                    capture.Save(Folder+"rules.png");Pointer(ui.rootVisualElement.Q("puzzle-paused"));Require(!game.Paused&&game.Crossings==0&&game.Session.Aboard.Count==0,"Tap inside rules closes without boarding");
                    Submit("rules-button");Pointer(ui.rootVisualElement.Q(className:"tutorial-overlay"));Require(!game.Paused,"Tap outside reopened rules closes");
                    Submit("help-button");var card=ui.rootVisualElement.Q("puzzle-paused");Require(card.Query<Button>().ToList().Count==1&&card.Q<Button>().text=="OK","Help has only OK");
                    Require(card.Q<Label>("crossing-suggestion").text==CrossingHints.For(game).move,"Help immediately shows current safe crossing");
                    Pointer(card);Require(game.Paused,"Inside help does not dismiss");
                }
                else if(step==5)
                {
                    capture.Save(Folder+"immediate-help.png");Pointer(ui.rootVisualElement.Q(className:"tutorial-overlay"));Require(!game.Paused,"Outside help dismisses");
                    Submit("help-button");Submit("resume-level");Require(!game.Paused,"OK dismisses help");Solve(0);
                }
                else if(step==6){capture.Save(Folder+"three-stars.png");CheckStars(3);Solve(1);}
                else if(step==7){capture.Save(Folder+"two-stars.png");CheckStars(2);Solve(2);}
                else if(step==8)
                {
                    capture.Save(Folder+"one-star.png");CheckStars(1);Require(CrossingRecords.Best(game.definition)==11,"Worse replays preserve best stars");Require(CrossingRecords.IsUnlocked(3),"Completion unlocks next level");
                    capture.Dispose();capture=null;SceneManager.LoadSceneAsync("Level00_Introduction");
                }
                else if(step==9)
                {
                    var intro=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>();if(intro==null)return;ui=intro.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;
                    Pointer(ui.rootVisualElement.Q("level-paused"));Require(!intro.Paused,"Intro rules dismiss by tapping anywhere");intro.enabled=false;intro.TapTraveller();intro.Tick(2);intro.PrimaryAction();intro.Tick(10);intro.Tick(2);intro.hud.Refresh();Require(ui.rootVisualElement.Q<Label>("completion-stars").text=="★★★","Intro awards three stars");
                    File.WriteAllText(Folder+"result.txt","PASS: fresh-profile locks and icons, direct-load guard, last-unlocked auto-scroll, saved-best star migration, 3/2/1 star boundaries and actual completions, bridge-minute scoring, best preservation, completion unlocking, automatic current-state hints, one OK button, outside-only help dismissal, anywhere rules dismissal, no boarding on dismiss, intro rules/stars. Original progress restored.\n");Cleanup();return;
                }
                step++;due=EditorApplication.timeSinceStartup+.8;
            }
            catch(Exception e){File.WriteAllText(Folder+"result.txt","FAIL at "+step+": "+e);Debug.LogException(e);Cleanup();}
        }
        static void Solve(int extraPairs)
        {
            game.ReplayNormally();for(int i=0;i<extraPairs;i++){Trip(new[]{"C1","C2"});Trip(new[]{"C1","C2"});}
            for(int i=0;i<20&&game.Phase!=PuzzlePhase.Completed;i++){var hint=CrossingHints.For(game);Require(hint.crew!=null,"Safe hint exists");Trip(hint.crew);}
            Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==11+extraPairs*2,"Expected completion score");game.hud.Refresh();
        }
        static void Trip(string[] crew){foreach(string id in crew){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);game.hud.Refresh();Require(game.Phase!=PuzzlePhase.Failed,"Safe crossing");}
        static void CheckStars(int n)=>Require(ui.rootVisualElement.Q<Label>("completion-stars").text==CrossingRecords.StarText(n),"Actual completion awards "+n+" stars");
        static void Submit(string name){var b=ui.rootVisualElement.Q<Button>(name);Require(b!=null&&b.enabledInHierarchy,"Button "+name);using(var e=NavigationSubmitEvent.GetPooled()){e.target=b;b.SendEvent(e);}game?.hud.Refresh();}
        static void Pointer(VisualElement target){Require(target!=null,"Pointer target");using(var e=PointerUpEvent.GetPooled()){e.target=target;target.SendEvent(e);}game?.hud.Refresh();}
        static void SaveGallery(string name){var old=RenderTexture.active;RenderTexture.active=galleryTexture;var image=new Texture2D(1280,720,TextureFormat.RGB24,false);image.ReadPixels(new Rect(0,0,1280,720),0,0);image.Apply();File.WriteAllBytes(Folder+name+".png",image.EncodeToPNG());RenderTexture.active=old;UnityEngine.Object.DestroyImmediate(image);}
        static void RestorePanel(){if(galleryTexture==null)return;ui.panelSettings.targetTexture=oldPanel;galleryTexture.Release();UnityEngine.Object.DestroyImmediate(galleryTexture);galleryTexture=null;}
        static void Require(bool yes,string message){if(!yes)throw new Exception(message);}
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();capture=null;RestorePanel();foreach(var pair in saved)PlayerPrefs.SetInt(pair.Key,pair.Value);foreach(string key in missing)PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();Application.runInBackground=background;if(game!=null)game.enabled=true;}
    }
}

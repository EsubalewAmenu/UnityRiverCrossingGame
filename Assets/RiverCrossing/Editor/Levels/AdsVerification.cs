using System;
using System.IO;
using RiverCrossing.Ads;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    public static class AdsVerification
    {
        static PopulationCrossingController game;static UIDocument ui;static LevelRenderCapture capture;
        static int step,oldCredits;static bool hadCredits,background;static double due,deadline;static AsyncOperation loading;
        const string Folder="work/ads-verification/";
        [MenuItem("River Crossing/Ads/Create Test Settings")]
        public static void Settings()
        {
            const string path="Assets/RiverCrossing/Resources/AdSettings.asset";
            if(AssetDatabase.LoadAssetAtPath<AdSettings>(path)==null)AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<AdSettings>(),path);
            AssetDatabase.SaveAssets();
        }
        [MenuItem("River Crossing/Ads/Verify Monetization")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;Directory.CreateDirectory(Folder);File.WriteAllText(Folder+"result.txt","RUNNING");
            hadCredits=PlayerPrefs.HasKey(AdService.UndoKey);oldCredits=PlayerPrefs.GetInt(AdService.UndoKey);PlayerPrefs.DeleteKey(AdService.UndoKey);
            background=Application.runInBackground;Application.runInBackground=true;step=0;due=0;deadline=EditorApplication.timeSinceStartup+120;
            loading=SceneManager.LoadSceneAsync("Level20_HeavyFamily");EditorApplication.update+=Tick;
        }
        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Timed out at "+step);
                if(EditorApplication.timeSinceStartup<due)return;
                var ads=AdService.Instance;
                switch(step)
                {
                    case 0:
                        if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game==null)return;ui=game.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;
                        game.enabled=false;Submit("resume-level");game.hud.Refresh();capture=new LevelRenderCapture(game,ui,1560,720);break;
                    case 1:
                        Require(ads.BannerPixels>0,"Gameplay banner reserved");Require(game.levelCamera.rect==new Rect(0,0,1,1),"Camera clears full framebuffer beside banner");capture.Save(Folder+"gameplay.png");
                        Require(ads.UndoCredits==0,"No free undo");Submit("help-button");Require(ui.rootVisualElement.Q("reward-offer")!=null&&ui.rootVisualElement.Q("crossing-suggestion")==null,"Hint requires opt-in");break;
                    case 2:
                        capture.Save(Folder+"hint-offer.png");ads.SimulateUnavailable=true;Submit("watch-reward");Require(!ads.Busy&&game.Crossings==0,"No-fill leaves game intact");ads.SimulateUnavailable=false;
                        Submit("watch-reward");Require(ads.Busy&&AudioListener.pause,"Full-screen pauses input/audio");ads.FinishEditorAd(false);Require(ui.rootVisualElement.Q("crossing-suggestion")==null,"Cancelled ad grants no hint");
                        Submit("watch-reward");ads.FinishEditorAd(true);Require(ui.rootVisualElement.Q("crossing-suggestion")!=null&&!ads.Busy,"Earned ad immediately reveals hint");Require(ads.Credits==2,"Hint consumes one of three shared credits");Require(ui.rootVisualElement.Q("puzzle-paused").Query<Button>().ToList().Count==1,"Hint has only OK");break;
                    case 3:
                        capture.Save(Folder+"earned-hint.png");Submit("resume-level");Submit("help-button");Require(ui.rootVisualElement.Q("crossing-suggestion")!=null,"Same crossing hint stays unlocked");Submit("resume-level");
                        Require(ads.Credits==2,"Reopening same hint is free");
                        Trip("Son","Daughter");Submit("help-button");Require(ads.Credits==1&&ui.rootVisualElement.Q("crossing-suggestion")!=null,"Next hint uses shared balance without another ad");Submit("resume-level");
                        Submit("undo-crossing");Require(ads.Credits==0&&game.Crossings==0,"Hint reward also pays for undo");
                        Trip("Son","Daughter");Submit("undo-crossing");Require(ui.rootVisualElement.Q("reward-offer")!=null&&game.Crossings==1,"Empty shared balance offers reward");break;
                    case 4:
                        capture.Save(Folder+"undo-offer.png");Submit("watch-reward");ads.FinishEditorAd(false);Require(ads.UndoCredits==0&&game.Crossings==1,"Cancellation does not undo");
                        Submit("watch-reward");ads.FinishEditorAd(true);Require(ads.UndoCredits==2&&game.Crossings==0,"Three granted, one spent on requested undo");ads.FinishEditorAd(true);Require(ads.UndoCredits==2,"Duplicate close cannot grant again");
                        Trip("Son","Daughter");Submit("undo-crossing");Require(ads.UndoCredits==1&&game.Crossings==0,"Credit undo needs no ad");game.ReplayNormally();Require(ads.UndoCredits==1,"Restart preserves remaining credit");
                        bool done=false;ads.ShowCompletion(0,()=>done=true);Require(done&&!ads.Busy,"No intro interstitial");done=false;ads.ShowCompletion(20,()=>done=true);Require(done&&!ads.Busy,"No back-to-back reward/interstitial");
                        capture.Dispose();capture=null;loading=SceneManager.LoadSceneAsync("Level02_MissionariesAndCannibals");break;
                    case 5:
                        if(!loading.isDone)return;game=UnityEngine.Object.FindFirstObjectByType<PopulationCrossingController>();if(game==null)return;ui=game.hud.GetComponent<UIDocument>();if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;game.enabled=false;Submit("resume-level");
                        Require(ads.UndoCredits==1,"Credits persist across scenes");Trip("M1");Require(game.Phase==PuzzlePhase.Failed,"Unsafe trip reaches failure");Submit("failure-undo");Require(game.Phase==PuzzlePhase.Ready&&ads.UndoCredits==0,"Failure undo spends credit");
                        Trip("M1");Submit("failure-undo");Require(ui.rootVisualElement.Q("reward-offer")!=null,"Failure cannot bypass reward");Submit("watch-reward");ads.FinishEditorAd(true);Require(game.Phase==PuzzlePhase.Ready&&ads.UndoCredits==2,"Rewarded failure recovery");
                        due=EditorApplication.timeSinceStartup+31;step++;return;
                    case 6:
                        ads.ShowCompletion(2,()=>{});Require(ads.Busy,"Completion eligible without 120-second timer");ads.FinishEditorAd(false);Require(!ads.Busy,"Interstitial closes");
                        ads.ShowCompletion(2,()=>{});Require(ads.Busy,"Every completion eligible, including replay");ads.FinishEditorAd(false);
                        ads.SimulateUnavailable=true;bool finished=false;ads.ShowCompletion(2,()=>finished=true);Require(finished&&!ads.Busy,"Unavailable interstitial never blocks");ads.SimulateUnavailable=false;
                        File.WriteAllText(Folder+"result.txt","PASS: banner reservation; no free undo; explicit opt-in; unavailable/cancelled ads give no reward; earned hint immediately shown; same-state hint reuse; three persistent shared hint/undo credits; hint-to-undo balance sharing; credit consumption; duplicate-close protection; failure undo cannot bypass ads; scene/restart persistence; full-screen audio/input block; Level 0 exclusion; no 120-second interstitial cap; rewarded-ad spacing; no-fill continuation. Editor simulator used; Android native delivery requires device testing. Original undo balance restored.\n");Cleanup();return;
                }
                step++;due=EditorApplication.timeSinceStartup+.9;
            }
            catch(Exception e){File.WriteAllText(Folder+"result.txt","FAIL: "+e);Debug.LogException(e);Cleanup();}
        }
        static void Trip(params string[] ids){foreach(string id in ids){game.TapPerson(id);game.Tick(1);}game.PrimaryAction();game.Tick(1);game.Tick(4);game.Tick(1);game.hud.Refresh();}
        static void Submit(string name){var b=ui.rootVisualElement.Q<Button>(name);Require(b!=null&&b.enabledInHierarchy,"Button "+name);using(var e=NavigationSubmitEvent.GetPooled()){e.target=b;b.SendEvent(e);}game.hud.Refresh();}
        static void Require(bool value,string message){if(!value)throw new Exception(message);}
        static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();capture=null;AdService.Instance.SimulateUnavailable=false;AdService.Instance.FinishEditorAd(false);if(hadCredits)PlayerPrefs.SetInt(AdService.UndoKey,oldCredits);else PlayerPrefs.DeleteKey(AdService.UndoKey);PlayerPrefs.Save();Application.runInBackground=background;if(game!=null){game.ReplayNormally();game.enabled=true;}}
    }
}

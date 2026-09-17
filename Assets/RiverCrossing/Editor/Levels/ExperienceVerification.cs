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
    public static class ExperienceVerification
    {
        private static readonly string[] scenes={"Level01_TheOriginal","Level02_MissionariesAndCannibals","Level03_JealousHusbands","Level04_FamilyTrip"};
        private static readonly Dictionary<string,int> saved=new Dictionary<string,int>(); private static readonly HashSet<string> missing=new HashSet<string>();
        private static int level,step,lastFrame;private static double due,deadline;private static bool background;
        private static CrossingLevelController controller;private static IPuzzleLevel game;private static PuzzleHud hud;private static UIDocument ui;private static LevelRenderCapture capture;
        [MenuItem("River Crossing/Polish/Verify Player Experience")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;Directory.CreateDirectory("work/experience-verification");
            File.WriteAllText("work/experience-verification/result.txt","RUNNING");saved.Clear();missing.Clear();
            for(int i=1;i<=5;i++)foreach(string suffix in new[]{"",".BestCrossings"}){string key="RiverCrossing.Progress.Level"+i+suffix;if(PlayerPrefs.HasKey(key))saved[key]=PlayerPrefs.GetInt(key);else missing.Add(key);}
            background=Application.runInBackground;Application.runInBackground=true;level=step=0;deadline=EditorApplication.timeSinceStartup+180;SceneManager.LoadSceneAsync(scenes[0]);EditorApplication.update+=Tick;
        }
        private static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(!EditorApplication.isPlaying){Cleanup();return;}if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Experience verification timed out");
                if(step==0)
                {
                    if(SceneManager.GetActiveScene().name!=scenes[level])return;
                    controller=UnityEngine.Object.FindFirstObjectByType<CrossingLevelController>();game=controller as IPuzzleLevel;if(game==null)return;
                    hud=controller is RiverPuzzleController original?original.hud:((PopulationCrossingController)controller).hud;ui=hud.GetComponent<UIDocument>();
                    if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;
                    PlayerPrefs.DeleteKey(CrossingRecords.Key(game.Definition));controller.enabled=false;controller.ReplayNormally();hud.Refresh();Require(controller.MinimumCrossings==new[]{7,11,11,9}[level],"Minimum crossing target");
                    if(level==3)
                    {
                        var family=(PopulationCrossingController)controller;VerifyWeight(family.Puzzle);
                        family.TapPerson("Dad");family.Tick(1);family.PrimaryAction();family.Tick(1);family.Tick(4);family.Tick(1);
                        var returnHint=CrossingHints.For(family);Require(returnHint.crew.Length==1&&returnHint.crew[0]=="Dad"&&returnHint.remaining==10,"Parent-first position has a safe return hint");
                        family.Undo();family.hud.Refresh();Physics.SyncTransforms();
                        foreach(var person in family.people)
                        {
                            var ray=family.levelCamera.ScreenPointToRay(family.levelCamera.WorldToScreenPoint(person.transform.TransformPoint(0,1.15f,0)));
                            Require(Physics.Raycast(ray,out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==person,"Family passenger is clickable: "+person.id);
                        }
                    }
                    capture=new LevelRenderCapture(controller,ui);step=1;due=EditorApplication.timeSinceStartup+1;lastFrame=Time.frameCount;return;
                }
                if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<due)return;lastFrame=Time.frameCount;
                if(step==1)
                {
                    Save("ready");Submit("help-button");Require(game.Paused,"Hints pause game");var advice=CrossingHints.For(game);Require(advice.crew!=null&&advice.remaining==controller.MinimumCrossings,"Hint from live initial state");
                    Require(ui.rootVisualElement.Q<Label>("crossing-suggestion")!=null,"Suggested crossing shown immediately");Require(game.Crossings==0&&game.DeliveredCount==0,"Hints do not change state");step=2;
                }
                else if(step==2)
                {
                    Save("hint");Submit("resume-level");Board(CrossingHints.For(game).crew);controller.Tick(.1f);hud.Refresh();
                    Require(game.CanGo,"Hint passengers fit and can row"); var staged=CrossingHints.For(game);Require(staged.remaining==controller.MinimumCrossings&&game.CanGo,"Hints preserve staged passengers");Require(SelectedRings()>0,"Selected passengers highlighted");step=3;
                }
                else if(step==3){Save("selected");controller.PrimaryAction();controller.Tick(1);controller.Tick(1);step=4;}
                else if(step==4)
                {
                    Save("wake");var position=controller.boat.transform.position;controller.SetPaused(true);controller.Tick(20);Require(position==controller.boat.transform.position,"Pause freezes effects and crossing");controller.SetPaused(false);
                    controller.Tick(5);controller.Tick(2);hud.Refresh();Require(game.Phase==PuzzlePhase.Ready,"Suggested first trip is safe");
                    game.Undo();hud.Refresh();Require(game.Crossings==0&&CrossingHints.For(game).remaining==controller.MinimumCrossings,"Hints adapt after Undo");
                    var feedback=controller.GetComponent<CrossingFeedback>();feedback.Tick(5,true,false,true);
                    foreach(var line in controller.GetComponentsInChildren<LineRenderer>())if(line.name=="Boat wake"||line.name=="River ripple")Require(!line.enabled,"Reduced motion hides water effects");
                    for(int limit=0;game.Phase!=PuzzlePhase.Completed&&limit<20;limit++)
                    {var hint=CrossingHints.For(game);Require(hint.crew!=null,"Safe continuation exists");int remaining=hint.remaining;Board(hint.crew);controller.PrimaryAction();Finish();Require(game.Phase!=PuzzlePhase.Failed,"Hint respects live rules");if(game.Phase!=PuzzlePhase.Completed)Require(CrossingHints.For(game).remaining==remaining-1,"Hint distance decreases");}
                    Require(game.Phase==PuzzlePhase.Completed&&game.Crossings==controller.MinimumCrossings,"Hint route solves optimally");
                    int best=CrossingRecords.Best(game.Definition);Require(best>0&&best<=game.Crossings,"Completion records personal best");Require(!CrossingRecords.Record(game.Definition,best+2)&&CrossingRecords.Best(game.Definition)==best,"Worse replay does not overwrite best");step=5;
                }
                else if(step==5){Save("completion");Submit("challenge-level");Require(controller.ChallengeMode&&game.Crossings==0&&!game.Paused,"Challenge starts a fresh run");step=6;}
                else if(step==6)
                {
                    for(int i=0;game.Phase!=PuzzlePhase.Completed&&i<20;i++){Board(CrossingHints.For(game).crew);Require(game.CanGo,"Challenge GO: level "+level+" phase "+game.Phase+" paused "+game.Paused+" animation "+(controller is PopulationCrossingController pc?pc.Animation.ToString():"original"));controller.PrimaryAction();Finish();}
                    Require(game.Phase==PuzzlePhase.Completed&&controller.ChallengeMode&&game.Crossings==controller.MinimumCrossings,"Minimum-move challenge completes");step=7;
                }
                else
                {
                    Save("challenge-complete");controller.ReplayNormally();Require(!controller.ChallengeMode,"Normal replay exits challenge");
                    capture.Dispose();capture=null;controller.enabled=true;
                    if(++level==4){File.WriteAllText("work/experience-verification/result.txt","PASS: contextual hints solve Original in 7 crossings both six-person puzzles in 11, and Family Trip in 9; reveal is optional and does not mutate state; staged passengers fit; selection rings; rowing/pause; personal-best persistence and worse-score rejection; optional challenge and normal replay. Completion preferences restored.\n");Cleanup();}
                    else {step=0;SceneManager.LoadSceneAsync(scenes[level]);}
                }
                due=EditorApplication.timeSinceStartup+.8;
            }
            catch(Exception e){File.WriteAllText("work/experience-verification/result.txt","FAIL level "+level+" step "+step+": "+e);Debug.LogException(e);Cleanup();}
        }
        private static void VerifyWeight(PopulationLevelDefinition definition)
        {
            var s=definition.CreateSession();Require(!s.BeginTrip(),"Empty boat cannot cross");
            Require(s.Toggle("Dad")&&s.AboardWeightKg==80,"Father fills weight capacity");
            Require(!s.Toggle("Mom")&&!s.Toggle("S1")&&s.Aboard.Count==1,"Reject 160 kg and 120 kg without changing load");
            Require(s.Toggle("Dad")&&s.AboardWeightKg==0,"Unloading releases weight");
            Require(s.Toggle("S1")&&s.Toggle("S2")&&s.AboardWeightKg==80,"Two sons fit exactly");
            Require(s.BeginTrip()&&s.FinishTrip()&&s.Phase==PuzzlePhase.Ready,"Both sons can row together");
            Require(s.AboardWeightKg==0&&s.Undo()&&s.BoatBank==RiverBank.Left&&s.Crossings==0,"Weight and banks restore with Undo");
            foreach(string id in new[]{"Dad","Mom","S1","S2"}){s.Reset();Require(s.Toggle(id)&&s.BeginTrip()&&s.FinishTrip()&&s.Phase==PuzzlePhase.Ready,"Anyone can row alone: "+id);}
        }
        private static int SelectedRings(){int n=0;foreach(var line in controller.GetComponentsInChildren<LineRenderer>())if(line.name=="Selected passenger"&&line.enabled)n++;return n;}
        private static void Board(string[] crew)
        {
            foreach(string id in crew){if(controller is RiverPuzzleController original){if(id=="farmer")original.TapFarmer();else original.SelectPassenger(id);}else ((PopulationCrossingController)controller).TapPerson(id);controller.Tick(controller.definition.boardingDuration+.1f);}hud.Refresh();
        }
        private static void Finish(){controller.Tick(1);controller.Tick(.2f);
            if(controller is PopulationCrossingController population)
            {
                var rower=Array.Find(population.people,p=>p.id==population.Session.Aboard[0]).Character;
                Require(Vector3.Distance(rower.leftArm.Find("Hand").position,controller.boat.farOar.TransformPoint(0,0,-.15f))<.045f,"Rower hand/oar alignment at every size");
            }
            controller.Tick(controller.definition.crossingDuration+.1f);controller.Tick(controller.definition.disembarkingDuration+.1f);hud.Refresh();}
        private static void Submit(string name){var button=ui.rootVisualElement.Q<Button>(name);Require(button!=null&&button.enabledInHierarchy,"Button "+name);using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}hud.Refresh();}
        private static void Save(string name)=>capture.Save("work/experience-verification/level-"+(level+1)+"-"+name+".png");
        private static void Require(bool yes,string message){if(!yes)throw new Exception(message);}
        [MenuItem("River Crossing/Polish/Verify Intro Experience")]
        public static void Intro()
        {
            var intro=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>();if(!EditorApplication.isPlaying||intro==null)return;
            string key=CrossingRecords.Key(intro.definition);bool had=PlayerPrefs.HasKey(key);int best=PlayerPrefs.GetInt(key);
            try{FirstCrossingVerification.VerifyRegression();Require(intro.GetComponent<CrossingFeedback>()!=null,"Shared feedback on intro");File.WriteAllText("work/experience-verification/intro.txt","PASS: introduction boarding, pause, completion and shared feedback. Personal best restored.\n");}
            finally{if(had)PlayerPrefs.SetInt(key,best);else PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
        }
        private static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();capture=null;foreach(var pair in saved)PlayerPrefs.SetInt(pair.Key,pair.Value);foreach(string key in missing)PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();Application.runInBackground=background;if(controller!=null){controller.ReplayNormally();controller.enabled=true;}}
    }
}

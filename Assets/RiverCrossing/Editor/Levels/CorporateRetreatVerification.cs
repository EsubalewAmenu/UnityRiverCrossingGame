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
    public static class CorporateRetreatVerification
    {
        private static readonly string[] scenes={"Level16_CorporateRetreat"};
        private static readonly Dictionary<string,int> saved=new Dictionary<string,int>(); private static readonly HashSet<string> missing=new HashSet<string>();
        private static AsyncOperation loading; private static int level,step,lastFrame;private static double due,deadline;private static bool background;
        private static CrossingLevelController controller;private static IPuzzleLevel game;private static PuzzleHud hud;private static UIDocument ui;private static LevelRenderCapture capture;
        [MenuItem("River Crossing/Polish/Verify Corporate Retreat")]
        public static void Run()
        {
            if(!EditorApplication.isPlaying)return;Directory.CreateDirectory("work/corporate-retreat-verification");
            File.WriteAllText("work/corporate-retreat-verification/result.txt","RUNNING");saved.Clear();missing.Clear();
            for(int i=1;i<=17;i++)foreach(string suffix in new[]{"",".BestCrossings"}){string key="RiverCrossing.Progress.Level"+i+suffix;if(PlayerPrefs.HasKey(key))saved[key]=PlayerPrefs.GetInt(key);else missing.Add(key);}
            background=Application.runInBackground;Application.runInBackground=true;level=step=0;deadline=EditorApplication.timeSinceStartup+180;loading=SceneManager.LoadSceneAsync(scenes[0]);EditorApplication.update+=Tick;
        }
        private static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if(!EditorApplication.isPlaying){Cleanup();return;}if(EditorApplication.timeSinceStartup>deadline)throw new Exception("Experience verification timed out");
                if(step==0)
                {
                    if(!loading.isDone||SceneManager.GetActiveScene().name!=scenes[level])return;
                    controller=UnityEngine.Object.FindFirstObjectByType<CrossingLevelController>();game=controller as IPuzzleLevel;if(game==null)return;
                    hud=controller is RiverPuzzleController original?original.hud:((PopulationCrossingController)controller).hud;ui=hud.GetComponent<UIDocument>();
                    if(ui.rootVisualElement.Q<Button>("resume-level")==null)return;
                    PlayerPrefs.DeleteKey(CrossingRecords.Key(game.Definition));controller.enabled=false;controller.ReplayNormally();hud.Refresh();Require(controller.MinimumCrossings==13,"Minimum crossing target");
                    if(level==0)
                    {
                        var family=(PopulationCrossingController)controller;VerifyPairs(family.Puzzle);
                        Physics.SyncTransforms();
                        foreach(var person in family.people)
                        {
                            var ray=family.levelCamera.ScreenPointToRay(family.levelCamera.WorldToScreenPoint(person.transform.TransformPoint(0,1.15f,0)));
                            Require(Physics.Raycast(ray,out var hit,200)&&hit.collider.GetComponentInParent<FerryPerson>()==person,"Passenger is clickable: "+person.id);
                        }
                    }
                    capture=new LevelRenderCapture(controller,ui);step=1;due=EditorApplication.timeSinceStartup+1;lastFrame=Time.frameCount;return;
                }
                if(Time.frameCount==lastFrame||EditorApplication.timeSinceStartup<due)return;lastFrame=Time.frameCount;
                if(step==1)
                {
                    Save("ready");VerifyRuntime();Submit("help-button");Require(game.Paused,"Hints pause game");var advice=CrossingHints.For(game);Require(advice.crew!=null&&advice.remaining==controller.MinimumCrossings,"Hint from live initial state");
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
                    for(int i=0;game.Phase!=PuzzlePhase.Completed&&i<20;i++){Board(CrossingHints.For(game).crew);controller.PrimaryAction();Finish();}
                    Require(game.Phase==PuzzlePhase.Completed&&controller.ChallengeMode&&game.Crossings==controller.MinimumCrossings,"Minimum-move challenge completes");step=7;
                }
                else
                {
                    Save("challenge-complete");controller.ReplayNormally();Require(!controller.ChallengeMode,"Normal replay exits challenge");
                    capture.Dispose();capture=null;controller.enabled=true;
                    if(++level==1){File.WriteAllText("work/corporate-retreat-verification/result.txt","PASS: Corporate Retreat; exhaustive reachable bank and rowing checks, no-manager exemption, junior-first boarding, corporate failure copy, empty/third-passenger rejection, 13-trip solution, click targets, hints, pause, oar alignment, undo, records and challenge. Completion preferences restored.\n");Cleanup();}
                    else {step=0;SceneManager.LoadSceneAsync(scenes[level]);}
                }
                due=EditorApplication.timeSinceStartup+.8;
            }
            catch(Exception e){File.WriteAllText("work/corporate-retreat-verification/result.txt","FAIL: "+e);Debug.LogException(e);Cleanup();}
        }
        private static void Trip(PopulationCrossingSession s,string[] crew){foreach(string id in crew)Require(s.Toggle(id),"Valid crew boarding");Require(s.BeginTrip()&&s.FinishTrip(),"Trip resolves");}
        private static bool Safe(int mask){int managers=0,developers=0;for(int i=0;i<6;i++)if((mask&(1<<i))!=0){if(i<3)managers++;else developers++;}return managers==0||managers>=developers;}
        private static void VerifyPairs(PopulationLevelDefinition d)
        {
            string[] ids={"M1","M2","M3","SD","JD1","JD2"};var q=new Queue<(int mask,int bank,List<string[]> path)>();q.Enqueue((0,0,new List<string[]>()));var seen=new HashSet<int>();int checkedTrips=0;
            while(q.Count>0){var node=q.Dequeue();if(!seen.Add(node.mask+64*node.bank)||node.mask==63)continue;int shore=node.bank==1?node.mask:63^node.mask;
                for(int crew=1;crew<64;crew++){int count=0;var names=new List<string>();for(int i=0;i<6;i++)if((crew&(1<<i))!=0){count++;names.Add(ids[i]);}if(count>2||(crew&shore)!=crew)continue;
                    var s=d.CreateSession();foreach(var previous in node.path)Trip(s,previous);foreach(string id in names)Require(s.Toggle(id),"Stage crew");bool canRow=(crew&15)!=0;Require(s.CanGo==canRow,"Independent rowing check");if(!canRow){Require(!s.BeginTrip(),"Juniors cannot row");continue;}Require(s.BeginTrip()&&s.FinishTrip(),"Crossing resolves");int next=node.mask^crew;bool safe=Safe(node.mask&~crew)&&Safe((63^node.mask)&~crew)&&Safe(next)&&Safe(63^next);Require((s.Phase!=PuzzlePhase.Failed)==safe,"Independent bank safety on every crossing");checkedTrips++;if(!safe)Require(s.FailureReason.Contains("unionize")&&!s.FailureReason.Contains("cannibals"),"Corporate failure copy");Require(s.Phase==PuzzlePhase.Completed||s.Undo(),"Undo all crossings");if(safe){var path=new List<string[]>(node.path){names.ToArray()};q.Enqueue((next,1-node.bank,path));}
                }
            }
            Require(checkedTrips>100,"Exhaustive reachable transitions");var session=d.CreateSession();Require(!session.BeginTrip(),"Empty rejected");session.Toggle("SD");session.Toggle("JD1");Require(!session.Toggle("JD2"),"Third rejected");foreach(string id in ids){session.Reset();session.Toggle(id);Require(session.CanGo==(id!="JD1"&&id!="JD2"),"Only four rowers");}
            session.Reset();foreach(var crew in new[]{new[]{"M1","JD1"},new[]{"M1"},new[]{"SD","JD2"},new[]{"SD"},new[]{"M1","M2"},new[]{"M1","JD1"},new[]{"M1","SD"},new[]{"M1","JD2"},new[]{"M1","M3"},new[]{"SD"},new[]{"SD","JD1"},new[]{"M1"},new[]{"M1","JD2"}})Trip(session,crew);Require(session.Phase==PuzzlePhase.Completed&&session.Crossings==13,"13-trip solution");
        }
        private static void VerifyRuntime()
        {
            var p=(PopulationCrossingController)controller;Board(new[]{"M1"});p.PrimaryAction();Finish();Require(p.Phase==PuzzlePhase.Failed&&p.FailureReason.Contains("unionize"),"Unsafe bank failure");p.Undo();p.ReplayNormally();Board(new[]{"JD1"});Require(!p.CanGo,"Junior waits for rower");Board(new[]{"SD"});Require(p.CanGo&&p.Session.Aboard[0]=="SD","Senior takes oars after junior boards");p.PrimaryAction();Finish();Require(p.Phase==PuzzlePhase.Ready,"Developer-only bank safe");p.Undo();p.ReplayNormally();p.Tick(0);p.hud.Refresh();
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
        private static void Save(string name)=>capture.Save("work/corporate-retreat-verification/level-"+(level+1)+"-"+name+".png");
        private static void Require(bool yes,string message){if(!yes)throw new Exception(message);}
        private static void Cleanup(){EditorApplication.update-=Tick;capture?.Dispose();capture=null;foreach(var pair in saved)PlayerPrefs.SetInt(pair.Key,pair.Value);foreach(string key in missing)PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();Application.runInBackground=background;if(controller!=null){controller.ReplayNormally();controller.enabled=true;}}
    }
}

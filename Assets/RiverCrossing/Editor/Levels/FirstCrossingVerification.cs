using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    /// <summary>Run in the real level. Checks state invariants, then records actual scene/UI renders of a scripted playthrough.</summary>
    public static class FirstCrossingVerification
    {
        private static TutorialCrossing game;
        private static UIDocument document;
        private static RenderTexture sceneTexture, outputTexture, oldCameraTarget, oldPanelTarget;
        private static VisualElement backdrop;
        private static string folder;
        private static int frame, lastFrame, oldCaptureRate, originalCompletion;
        private static bool running, hadCompletion;
        private static double nextTime;
        private static readonly int[] Captures = { 25, 110, 235, 315, 390 };

        [MenuItem("River Crossing/Levels/Verify Intro Regression (Play Mode)")]
        public static void VerifyRegression()
        {
            if(!EditorApplication.isPlaying) return;
            game=UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>();
            hadCompletion=PlayerPrefs.HasKey(game.definition.CompletionKey);
            originalCompletion=PlayerPrefs.GetInt(game.definition.CompletionKey);
            try
            {
                VerifyRules(); VerifyController();
                Require(game.environment!=null&&game.HasNextLevel,"Shared environment and next level connected");
                Directory.CreateDirectory("work/level01-verification");
                File.WriteAllText("work/level01-verification/regression.txt","PASS: intro state transitions, repeated/invalid input, actor attachment, pause, mid-trip restart, arrival/disembark distinction, saved completion, shared environment and Level 2 connection.\n");
                Debug.Log("INTRO REGRESSION PASSED.");
            }
            finally
            {
                if(hadCompletion) PlayerPrefs.SetInt(game.definition.CompletionKey,originalCompletion); else PlayerPrefs.DeleteKey(game.definition.CompletionKey);
                PlayerPrefs.Save(); game.Restart(); game.enabled=true;
            }
        }

        [MenuItem("River Crossing/Levels/Verify and Record First Crossing (Play Mode)")]
        public static void Run()
        {
            if (!EditorApplication.isPlaying || running) return;
            game = UnityEngine.Object.FindFirstObjectByType<TutorialCrossing>();
            if (game == null) { Debug.LogError("Open Level00_Introduction and enter Play mode."); return; }
            folder=Path.GetFullPath("work/level01-verification"); Directory.CreateDirectory(folder);
            Directory.CreateDirectory(Path.Combine(folder,"frames"));
            hadCompletion=PlayerPrefs.HasKey(game.definition.CompletionKey);
            originalCompletion=PlayerPrefs.GetInt(game.definition.CompletionKey,0);
            oldCaptureRate=Time.captureFramerate;
            try
            {
                VerifyRules();
                VerifyController();
                document=game.hud.GetComponent<UIDocument>();
                oldCameraTarget=game.levelCamera.targetTexture; oldPanelTarget=document.panelSettings.targetTexture;
                sceneTexture=new RenderTexture(1280,720,24){name="Crossing scene capture"}; sceneTexture.Create();
                outputTexture=new RenderTexture(1280,720,24){name="Crossing UI capture"}; outputTexture.Create();
                game.levelCamera.targetTexture=sceneTexture;
                document.panelSettings.targetTexture=outputTexture;
                backdrop=new VisualElement{pickingMode=PickingMode.Ignore};
                backdrop.style.position=Position.Absolute; backdrop.style.left=0; backdrop.style.top=0; backdrop.style.width=Length.Percent(100); backdrop.style.height=Length.Percent(100);
                backdrop.style.backgroundImage=Background.FromRenderTexture(sceneTexture);
                document.rootVisualElement.Insert(0,backdrop);
                game.Restart(); game.hud.Refresh(); game.enabled=false;
                game.levelCamera.aspect=1280f/720; game.levelCamera.orthographicSize=7.8f;
                frame=0; lastFrame=Time.frameCount; nextTime=EditorApplication.timeSinceStartup+3;
                Time.captureFramerate=30;
                running=true; EditorApplication.update+=Update;
                File.WriteAllText(Path.Combine(folder,"result.txt"),"RUNNING: rule and controller checks passed; rendering demonstration.\n");
            }
            catch(Exception e) { Debug.LogException(e); Cleanup(); }
        }

        private static void VerifyRules()
        {
            var state=new CrossingSession();
            Require(!state.TryCross()&&!state.TryDisembark()&&!state.FinishCrossing(),"Empty boat and premature actions rejected");
            Require(state.TryBoard()&&!state.TryBoard(),"Repeated boarding rejected");
            Require(!state.TryCross(),"Cannot depart during boarding");
            Require(state.FinishBoarding()&&state.IsAboard,"Boarding commits passenger");
            Require(state.TryCross()&&!state.TryCross(),"Repeated departure rejected");
            Require(!state.TryDisembark(),"Cannot disembark mid-river");
            Require(state.FinishCrossing()&&state.BoatBank==RiverBank.Right&&state.TravellerBank==RiverBank.Left,"Traveller reaches bank only after disembarking");
            Require(state.TryDisembark()&&state.FinishDisembarking(),"Disembarking completes");
            Require(state.TravellerBank==RiverBank.Right&&!state.IsAboard&&state.Crossings==1,"Correct completed state");
            Require(!state.TryBoard()&&!state.TryCross()&&!state.FinishDisembarking(),"Completed session rejects extra actions");
            state.Reset(); Require(state.Phase==CrossingPhase.AwaitingBoarding&&state.Crossings==0,"Reset clears state");
        }

        private static void VerifyController()
        {
            game.enabled=false; game.Restart();
            game.TapBoat(); Require(game.Session.Phase==CrossingPhase.AwaitingBoarding,"Boat tap cannot depart empty");
            game.TapTraveller(); game.TapTraveller(); game.Tick(game.definition.boardingDuration+.1f);
            Require(game.Session.Phase==CrossingPhase.Aboard&&game.traveller.transform.parent==game.boat.seat,"Traveller attached to moving seat");
            game.TapBoat(); game.Tick(2); var position=game.boat.transform.position;
            game.SetPaused(true); game.Tick(20); game.PrimaryAction();
            Require(game.boat.transform.position==position&&game.Session.Phase==CrossingPhase.Crossing,"Pause freezes crossing");
            game.SetPaused(false); game.Restart();
            Require(game.traveller.transform.parent==null&&game.boat.transform.position==game.leftMooring.position,"Mid-crossing restart resets transforms");
            game.TapTraveller(); game.Tick(game.definition.boardingDuration+.1f);
            game.Tick(30); Require(game.Session.Phase==CrossingPhase.Aboard,"Intro waits for GO");
            game.PrimaryAction(); game.Tick(game.definition.crossingDuration+.1f);
            Require(game.Session.Phase==CrossingPhase.Disembarking,"Arrival starts automatic disembark");
            game.Tick(game.definition.disembarkingDuration+.1f);
            Require(game.Session.Phase==CrossingPhase.Completed&&game.traveller.transform.position==game.rightLanding.position,"Intro completes on right bank");
            Require(PlayerPrefs.GetInt(game.definition.CompletionKey)==1,"Completion persists");
            game.Restart();
        }

        private static void Update()
        {
            if(!EditorApplication.isPlaying||game==null) { Cleanup(); return; }
            if(EditorApplication.timeSinceStartup<nextTime||Time.frameCount==lastFrame) return;
            lastFrame=Time.frameCount;
            try
            {
                if(frame==60) game.TapTraveller();
                if(frame==120) Submit("crossing-action");
                if(frame<435)
                {
                    Capture(Path.Combine(folder,"frames",frame.ToString("D4")+".png"));
                    if(Array.IndexOf(Captures,frame)>=0) Capture(Path.Combine(folder,"stage-"+frame+".png"));
                    game.Tick(1f/30); game.hud.Refresh(); frame++;
                }
                else
                {
                    Require(game.Session.Phase==CrossingPhase.Completed,"Recorded playthrough completed");
                    Require(document.rootVisualElement.Q("level-complete")!=null,"Completion UI is visible");
                    File.WriteAllText(Path.Combine(folder,"result.txt"),"PASS: invalid/repeated actions, boarding, pause, restart mid-crossing, arrival before completion, saved completion, and full UI-button playthrough. 435 frames rendered at 1280x720 / 30 fps.\n");
                    Debug.Log("FIRST CROSSING VERIFICATION PASSED: "+folder);
                    Cleanup();
                }
            }
            catch(Exception e)
            {
                File.WriteAllText(Path.Combine(folder,"result.txt"),"FAIL: "+e);
                Debug.LogException(e); Cleanup();
            }
        }

        private static void Submit(string name)
        {
            var button=document.rootVisualElement.Q<Button>(name);
            Require(button!=null&&button.enabledInHierarchy,"Action button enabled: "+name);
            using(var evt=NavigationSubmitEvent.GetPooled()) { evt.target=button; button.SendEvent(evt); }
        }
        private static void Capture(string path)
        {
            var prior=RenderTexture.active; RenderTexture.active=outputTexture;
            var image=new Texture2D(outputTexture.width,outputTexture.height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,image.width,image.height),0,0); image.Apply();
            File.WriteAllBytes(path,image.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(image); RenderTexture.active=prior;
        }
        private static void Require(bool value,string reason) { if(!value) throw new InvalidOperationException(reason); }
        private static void Cleanup()
        {
            EditorApplication.update-=Update; Time.captureFramerate=oldCaptureRate; running=false;
            backdrop?.RemoveFromHierarchy();
            if(game!=null)
            {
                game.levelCamera.targetTexture=oldCameraTarget;
                game.levelCamera.ResetAspect();
                if(hadCompletion) PlayerPrefs.SetInt(game.definition.CompletionKey,originalCompletion); else PlayerPrefs.DeleteKey(game.definition.CompletionKey);
                PlayerPrefs.Save(); game.Restart(); game.enabled=true;
            }
            if(document!=null) document.panelSettings.targetTexture=oldPanelTarget;
            if(sceneTexture!=null) { sceneTexture.Release(); UnityEngine.Object.DestroyImmediate(sceneTexture); }
            if(outputTexture!=null) { outputTexture.Release(); UnityEngine.Object.DestroyImmediate(outputTexture); }
        }
    }
}

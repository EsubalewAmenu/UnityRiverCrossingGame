using System;

using System.IO;

using System.Collections.Generic;

using RiverCrossing.Levels;

using UnityEditor;

using UnityEngine;

using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels

{

    public static class PolishedFlowVerification

    {

        private static RiverPuzzleController game;

        private static UIDocument ui;

        private static LevelRenderCapture capture;

        private static readonly Queue<Action> steps=new Queue<Action>();

        private static bool background,had;

        private static int saved,lastFrame;

        private static double due;

        private const string Folder="work/polish-verification/";

        [MenuItem("River Crossing/Polish/Verify Boarding and Capture")]

        public static void Run()

        {

            if(!EditorApplication.isPlaying) return;

            game=UnityEngine.Object.FindFirstObjectByType<RiverPuzzleController>(); ui=game.hud.GetComponent<UIDocument>();

            Directory.CreateDirectory(Folder); background=Application.runInBackground; Application.runInBackground=true;

            had=PlayerPrefs.HasKey(game.definition.CompletionKey); saved=PlayerPrefs.GetInt(game.definition.CompletionKey);

            try

            {

                game.enabled=false; game.Restart(); game.hud.Refresh();

                Require(ui.rootVisualElement.Q<Button>("crossing-action")!=null,"GO exists; root children="+ui.rootVisualElement.childCount);

                Require(ui.rootVisualElement.Q("passenger-choices")==null&&ui.rootVisualElement.Q(className:"instruction-card")==null&&ui.rootVisualElement.Q(className:"cargo-manifest")==null&&ui.rootVisualElement.Q(className:"input-caption")==null,"Old controls removed");

                OriginalPuzzleVerification.VerifyModel(game.Puzzle); VerifyLifeAndToolbar(); VerifyFlow();

                game.Restart(); game.hud.Refresh(); capture=new LevelRenderCapture(game,ui);

                steps.Enqueue(()=>{ Save("01-ready"); CheckToolbar(); Submit("help-button"); Require(game.Paused,"Help pauses the game"); });
                steps.Enqueue(()=>{ Save("08-help"); Submit("resume-level"); Require(!game.Paused,"Help resumes the game"); game.TapFarmer(); Settle(); });

                steps.Enqueue(()=>{ Save("02-farmer-waits"); game.SelectPassenger("sheep"); Settle(); });

                steps.Enqueue(()=>{ Save("03-ready-to-go"); Submit("crossing-action"); game.Tick(1); game.Tick(1.8f); });

                steps.Enqueue(()=>{ Save("04-outbound"); game.Tick(4); Settle(); game.TapFarmer(); Settle(); Submit("crossing-action"); game.Tick(1); game.Tick(1.8f); });

                steps.Enqueue(()=>{ Save("05-return"); game.Tick(4); Settle(); game.Restart(); Submit("rules-button"); });

                steps.Enqueue(()=>{ Save("06-rules"); Submit("resume-level"); capture.Dispose(); capture=new LevelRenderCapture(game,ui,1920,1080); });

                steps.Enqueue(()=>{ Save("07-landscape-hd"); CheckToolbar(); File.WriteAllText(Folder+"result.txt","PASS: farmer-first and item-first boarding wait indefinitely; GO requires farmer; cargo swap/unload; no predation before GO; 180-degree return turn; hands at oar grips in both directions; both hazards; undo; pause; restart; seven-trip solution; one GO control; no guidance labels; Help pause/resume; top-right Undo; idle motion, reduced-motion reset and pause; landscape toolbar bounds; Rules UI.\n"); Cleanup(); });

                lastFrame=Time.frameCount; due=EditorApplication.timeSinceStartup+3; EditorApplication.update+=Update;

                File.WriteAllText(Folder+"result.txt","RUNNING\n");

            }

            catch(Exception e) { Fail(e); }

        }

        private static void Settle() { game.Tick(game.definition.boardingDuration+.1f); game.hud.Refresh(); }

        private static void Trip(string item)

        {

            game.TapFarmer(); Settle(); if(item!=null) { game.SelectPassenger(item); Settle(); }

            if(item!=null) CheckTarget(System.Array.Find(game.passengers,p=>p.id==item));
            Require(game.CanGo,"Boarding allows GO"); game.PrimaryAction(); game.Tick(1); game.Tick(game.definition.crossingDuration+.1f); game.Tick(game.definition.disembarkingDuration+.1f); game.hud.Refresh();

        }

        private static void VerifyFlow()

        {

            Vector3 left=game.boat.transform.position; game.PrimaryAction(); Require(game.Session.Crossings==0&&!game.CanGo,"No farmer, no departure");

            game.TapFarmer(); Settle(); game.Tick(60);

            Require(game.FarmerAboard&&game.Session.Phase==PuzzlePhase.Ready&&game.boat.transform.position==left,"Farmer first waits safely");

            game.SelectPassenger("wolf"); Settle(); game.SelectPassenger("sheep"); Settle(); Settle();

            Require(game.Session.SelectedItem=="sheep"&&game.passengers[1].transform.parent==game.boat.cargoSeat,"Cargo replacement boards the new passenger");

            game.SelectPassenger("sheep"); Settle(); Require(game.Session.SelectedItem==null,"Cargo can step off");

            game.SelectPassenger("sheep"); Settle(); game.TapFarmer(); Settle(); game.PrimaryAction();

            Require(!game.CanGo&&game.Session.Phase==PuzzlePhase.Ready,"Farmer can step off without departure");

            game.Restart(); game.SelectPassenger("sheep"); Settle(); game.Tick(60);

            Require(!game.CanGo&&game.Session.Phase==PuzzlePhase.Ready,"Item-first waits for rower");

            game.TapFarmer(); Settle(); game.PrimaryAction(); game.Tick(1); game.Tick(1);

            CheckHands(); var frozen=game.boat.transform.position; game.SetPaused(true); game.Tick(100); Require(game.boat.transform.position==frozen,"Pause freezes movement"); game.SetPaused(false);

            game.Tick(4); Settle(); game.TapFarmer(); Settle(); game.PrimaryAction(); game.Tick(1); game.Tick(1);

            Require(Vector3.Dot(game.boat.transform.right,Vector3.left)>.99f,"Boat faces return direction"); CheckHands();

            game.Restart(); Require(!game.FarmerAboard&&game.traveller.transform.parent==null&&game.boat.transform.rotation==Quaternion.identity,"Restart resets turn and loading");

            foreach(var item in new[]{"wolf","cabbage"})

            { Trip(item); Require(game.Session.Phase==PuzzlePhase.Failed,"Unsafe bank fails only after GO"); game.Undo(); Require(game.Session.Phase==PuzzlePhase.Ready&&game.Session.Crossings==0,"Undo restores departure"); }

            foreach(string item in new string[]{"sheep",null,"wolf","sheep","cabbage",null,"sheep"}) Trip(item);

            Require(game.Session.Phase==PuzzlePhase.Completed&&game.Session.Crossings==7,"Seven crossing solution");

        }

        private static void CheckTarget(CrossingPassenger actor)
        {
            Physics.SyncTransforms();
            var point=actor.transform.TransformPoint(0,.65f,0);
            var ray=game.levelCamera.ScreenPointToRay(game.levelCamera.WorldToScreenPoint(point));
            Require(Physics.Raycast(ray,out var hit,200)&&hit.collider.GetComponentInParent<CrossingPassenger>()==actor,"Aboard passenger can be clicked: "+actor.id);
        }
        private static void VerifyLifeAndToolbar()
        {
            Require(!ui.rootVisualElement.Q<Button>("undo-crossing").enabledInHierarchy,"Undo disabled before a trip");
            var farmer=game.traveller.body.Find("Animated head");
            var wolf=game.passengers[0].transform.Find("Animated head");
            var sheep=game.passengers[1].transform.Find("Animated head");
            Require(farmer!=null&&wolf!=null&&sheep!=null,"All three actors have idle rigs");
            game.Tick(.4f); var f=farmer.localRotation; var w=wolf.localRotation; var s=sheep.localRotation;
            game.Tick(1.1f);
            Require(Quaternion.Angle(f,farmer.localRotation)>.1f&&Quaternion.Angle(w,wolf.localRotation)>.1f&&Quaternion.Angle(s,sheep.localRotation)>.1f,"All three actors animate on the bank");
            game.SetPaused(true); f=farmer.localRotation; w=wolf.localRotation; game.Tick(10);
            Require(f==farmer.localRotation&&w==wolf.localRotation,"Pause freezes idle motion"); game.SetPaused(false);
            game.traveller.Pose(false,false,false,5,true); foreach(var actor in game.passengers) actor.Animate(false,5,true);
            Require(farmer.localRotation==Quaternion.identity&&wolf.localRotation==Quaternion.identity,"Reduced motion restores neutral pose");
            game.Restart(); Trip("sheep"); game.hud.Refresh();
            Require(ui.rootVisualElement.Q<Button>("undo-crossing").enabledInHierarchy,"Top Undo enabled after crossing");
            Submit("undo-crossing"); Require(game.Session.Crossings==0&&game.Session.FarmerBank==RiverBank.Left,"Top Undo restores banks and trip count");
            game.Restart();
        }
        private static void CheckToolbar()
        {
            var bounds=ui.rootVisualElement.worldBound; Rect prior=default;
            foreach(string name in new[]{"rules-button","help-button","undo-crossing","pause-level"})
            {
                var box=ui.rootVisualElement.Q<Button>(name).worldBound;
                Require(box.width>0&&box.xMin>=bounds.xMin&&box.xMax<=bounds.xMax+1&&box.yMax<=bounds.yMax,"Toolbar bounds: "+name);
                Require(prior.width==0||prior.xMax<=box.xMin+1,"Toolbar buttons do not overlap"); prior=box;
            }
        }
        private static void CheckHands()

        {

            Require(Vector3.Distance(game.traveller.leftArm.Find("Hand").position,game.boat.farOar.TransformPoint(0,0,-.15f))<.04f,"Left hand follows grip");

            Require(Vector3.Distance(game.traveller.rightArm.Find("Hand").position,game.boat.nearOar.TransformPoint(0,0,.15f))<.04f,"Right hand follows grip");

        }

        private static void Update()

        {

            EditorApplication.QueuePlayerLoopUpdate(); UnityEditorInternal.InternalEditorUtility.RepaintAllViews();

            if(!EditorApplication.isPlaying) { Cleanup(); return; }

            if(EditorApplication.timeSinceStartup<due||Time.frameCount==lastFrame) return;

            try { lastFrame=Time.frameCount; steps.Dequeue()(); if(game!=null) game.hud.Refresh(); due=EditorApplication.timeSinceStartup+.7; }

            catch(Exception e) { Fail(e); }

        }

        private static void Submit(string name)

        {

            var button=ui.rootVisualElement.Q<Button>(name); Require(button!=null&&button.enabledInHierarchy,"Button ready: "+name);

            using(var evt=NavigationSubmitEvent.GetPooled()) { evt.target=button; button.SendEvent(evt); } game.hud.Refresh();

        }

        private static void Save(string name) => capture.Save(Folder+name+".png");

        private static void Require(bool value,string message) { if(!value) throw new InvalidOperationException(message); }

        private static void Fail(Exception e) { File.WriteAllText(Folder+"result.txt","FAIL: "+e); Debug.LogException(e); Cleanup(); }

        private static void Cleanup()

        {

            EditorApplication.update-=Update; steps.Clear(); capture?.Dispose(); capture=null; Application.runInBackground=background;

            if(game!=null) { if(had) PlayerPrefs.SetInt(game.definition.CompletionKey,saved); else PlayerPrefs.DeleteKey(game.definition.CompletionKey); PlayerPrefs.Save(); game.Restart(); game.enabled=true; }

        }

    }

}


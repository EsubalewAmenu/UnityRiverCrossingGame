using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor
{
    /// <summary>Render and interaction checks against the actual runtime UI, without a separate test scene.</summary>
    public static class LandingPageVerification
    {
        private static readonly Queue<Action> Steps = new Queue<Action>();
        private static LandingPage menu;
        private static UIDocument document;
        private static RenderTexture texture, previousTarget;
        private static double nextStep;
        private static string output;
        private static float originalMusic;
        private static bool originalMotion;
        private static string originalBoat;
        private static int lastFrame;

        [MenuItem("River Crossing/Verify Landing Page (Play Mode)")]
        public static void Run()
        {
            if (!EditorApplication.isPlaying) { Debug.LogError("Enter Play mode before running verification."); return; }
            if (Steps.Count > 0) return;
            menu = UnityEngine.Object.FindFirstObjectByType<LandingPage>();
            if (menu == null) throw new InvalidOperationException("Open the landing scene first.");
            document = menu.GetComponent<UIDocument>();
            previousTarget = document.panelSettings.targetTexture;
            output = Path.GetFullPath("work/verification");
            Directory.CreateDirectory(output);
            originalMusic = PlayerPrefs.GetFloat("RiverCrossing.Menu.Music", .5f);
            originalMotion = PlayerPrefs.GetInt("RiverCrossing.Menu.ReducedMotion", 0) == 1;
            originalBoat = PlayerPrefs.GetString("RiverCrossing.Menu.Boat", "Classic");
            SetSize(1280, 720);
            Steps.Enqueue(() => { Capture("01-home-1280x720"); Submit("play-button"); });
            Steps.Enqueue(() => { Require(document.rootVisualElement.Q("levels-dialog") != null, "Play opens level selection"); Require(document.rootVisualElement.Q<Button>("level-2").enabledInHierarchy, "The Original is available"); Require(!document.rootVisualElement.Q<Button>("level-3").enabledInHierarchy, "Future levels are locked"); Require(Application.CanStreamedLevelBeLoaded(menu.FirstLevelScene), "First crossing is configured in Build Settings"); CheckLevelBounds(); Capture("02-levels"); menu.CloseDialog(); Submit("settings-button"); });
            Steps.Enqueue(() =>
            {
                var root = document.rootVisualElement;
                root.Q<Slider>("music-slider").value = .23f;
                root.Q<Toggle>("motion-toggle").value = true;
                menu.CloseDialog(); menu.OpenSettings();
                Require(Mathf.Approximately(PlayerPrefs.GetFloat("RiverCrossing.Menu.Music"), .23f), "Music preference persisted");
                Require(root.Q<Toggle>("motion-toggle").value, "Reduced motion persisted");
            });
            Steps.Enqueue(() =>
            {
                Capture("04-settings");
                var root = document.rootVisualElement;
                root.Q<Slider>("music-slider").value = originalMusic;
                root.Q<Toggle>("motion-toggle").value = originalMotion;
                menu.CloseDialog(); Submit("help-button");
            });
            Steps.Enqueue(() => { Capture("05-help"); menu.CloseDialog(); Submit("boats-button"); });
            Steps.Enqueue(() => { Submit("boat-sunset"); });
            Steps.Enqueue(() => { Require(PlayerPrefs.GetString("RiverCrossing.Menu.Boat") == "Sunset", "Boat selection persisted"); Capture("06-boats"); Submit("boat-" + originalBoat.ToLowerInvariant()); });
            Steps.Enqueue(() => { menu.CloseDialog(); SetSize(1080, 1920); });
            Steps.Enqueue(() => { Capture("07-home-portrait"); CheckBounds("play-button"); CheckBounds("boats-button"); menu.OpenLevels(); });
            Steps.Enqueue(() => { Capture("08-levels-portrait"); CheckBounds("levels-dialog"); CheckLevelBounds(); menu.OpenBoats(); });
            Steps.Enqueue(() => { Capture("09-boats-portrait"); CheckBounds("boats-dialog"); menu.OpenSettings(); });
            Steps.Enqueue(() => { Capture("10-settings-portrait"); CheckBounds("settings-dialog"); menu.CloseDialog(); SetSize(2560, 1080); });
            Steps.Enqueue(() => { Capture("11-home-ultrawide"); CheckBounds("play-button"); SetSize(1920, 1080); });
            Steps.Enqueue(() => { Capture("12-home-1920x1080"); });
            nextStep = EditorApplication.timeSinceStartup + 5;
            lastFrame = Time.frameCount;
            EditorApplication.update += Tick;
            Debug.Log("Landing verification started.");
        }

        private static void Tick()
        {
            if (!EditorApplication.isPlaying || menu == null) { Cleanup(); return; }
            if (EditorApplication.timeSinceStartup < nextStep || Time.frameCount < lastFrame + 4) return;
            try
            {
                if (Steps.Count == 0)
                {
                    File.WriteAllText(Path.Combine(output, "result.txt"), "PASS: menu navigation, locked levels, first level wiring, settings persistence, boat selection, portrait bounds, ultrawide bounds, and 11 rendered captures.\n");
                    Debug.Log("LANDING VERIFICATION PASSED. Captures: " + output);
                    Cleanup(); return;
                }
                Steps.Dequeue()();
                lastFrame = Time.frameCount;
                nextStep = EditorApplication.timeSinceStartup + .7;
            }
            catch (Exception e)
            {
                File.WriteAllText(Path.Combine(output, "result.txt"), "FAIL: " + e);
                Debug.LogException(e);
                Cleanup();
            }
        }

        private static void Submit(string name)
        {
            var button = document.rootVisualElement.Q<Button>(name);
            Require(button != null && button.enabledInHierarchy, "Button available: " + name);
            using (var evt = NavigationSubmitEvent.GetPooled()) { evt.target = button; button.SendEvent(evt); }
        }

        private static void CheckBounds(string name)
        {
            var bounds = document.rootVisualElement.Q(name).worldBound;
            var viewport = document.rootVisualElement.worldBound;
            Require(bounds.xMin >= viewport.xMin - 1 && bounds.xMax <= viewport.xMax + 1 && bounds.yMin >= viewport.yMin - 1 && bounds.yMax <= viewport.yMax + 1, name + " fits viewport: " + bounds + " within " + viewport);
        }

        private static void CheckLevelBounds()
        {
            var bounds = document.rootVisualElement.Q("levels-dialog").worldBound;
            for (int i = 1; i <= 12; i++)
            {
                var tile = document.rootVisualElement.Q("level-" + i).worldBound;
                Require(bounds.Contains(tile.min) && bounds.Contains(tile.max), "Level " + i + " must fit its dialog");
            }
        }

        private static void SetSize(int width, int height)
        {
            document.panelSettings.targetTexture = null;
            if (texture != null) { texture.Release(); UnityEngine.Object.DestroyImmediate(texture); }
            texture = new RenderTexture(width, height, 24) { name = "Landing verification render" };
            texture.Create();
            document.panelSettings.targetTexture = texture;
        }

        private static void Capture(string name)
        {
            var previous = RenderTexture.active;
            RenderTexture.active = texture;
            var image = new Texture2D(texture.width, texture.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, texture.width, texture.height), 0, 0);
            image.Apply();
            var pixels = image.GetPixels32();
            bool varied = false;
            for (int i = 100; i < pixels.Length; i += 1000)
                if (!pixels[i].Equals(pixels[0])) { varied = true; break; }
            Require(varied, "Render must contain visible artwork: " + name);
            File.WriteAllBytes(Path.Combine(output, name + ".png"), image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
            RenderTexture.active = previous;
        }

        private static void Require(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }

        private static void Cleanup()
        {
            EditorApplication.update -= Tick;
            Steps.Clear();
            if (document != null) document.panelSettings.targetTexture = previousTarget;
            if (texture != null) { texture.Release(); UnityEngine.Object.DestroyImmediate(texture); }
        }
    }
}

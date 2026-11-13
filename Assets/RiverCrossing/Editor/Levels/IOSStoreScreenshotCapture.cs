using System;
using System.IO;
using RiverCrossing.Ads;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    // Captures the actual gameplay camera and HUD at Apple's landscape display sizes.
    public static class IOSStoreScreenshotCapture
    {
        const string Key = "RiverCrossing.IOSStoreCapture";
        const string Folder = "Documentation/StoreListing/iOS/";
        static readonly string[] Scenes = { "Level01_TheOriginal", "Level05_BridgeAndTorch", "Level24_VampireHunters" };
        static int device, index, step;
        static double due, deadline;
        static AsyncOperation loading;
        static CrossingLevelController game;
        static UIDocument document;
        static LevelRenderCapture capture;

        [InitializeOnLoadMethod]
        static void Register()
        {
            EditorApplication.playModeStateChanged += state => {
                if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool(Key, false))
                    EditorApplication.delayCall += Begin;
            };
            if (EditorApplication.isPlaying && SessionState.GetBool(Key, false)) EditorApplication.delayCall += Begin;
        }

        public static void Batch()
        {
            Directory.CreateDirectory(Folder);
            SessionState.SetBool(Key, true);
            EditorWindow.GetWindow(typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GameView")).Show();
            EditorSceneManager.OpenScene("Assets/Scenes/LandingPage.unity");
            EditorApplication.EnterPlaymode();
        }

        static void Begin()
        {
            if (EditorApplication.isCompiling) { EditorApplication.delayCall += Begin; return; }
            Application.runInBackground = true;
            AdService.Instance.SimulateUnavailable = true;
            device = index = step = 0;
            deadline = EditorApplication.timeSinceStartup + 180;
            loading = SceneManager.LoadSceneAsync(Scenes[index]);
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void Tick()
        {
            EditorApplication.QueuePlayerLoopUpdate();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
            try
            {
                if (EditorApplication.timeSinceStartup > deadline) throw new Exception("iOS screenshot capture timed out.");
                if (EditorApplication.timeSinceStartup < due) return;
                if (step == 0)
                {
                    if (!loading.isDone) return;
                    game = UnityEngine.Object.FindFirstObjectByType<CrossingLevelController>();
                    if (game == null) return;
                    document = null;
                    foreach (var ui in UnityEngine.Object.FindObjectsByType<UIDocument>(FindObjectsSortMode.None))
                        if (ui.rootVisualElement.Q<Button>("resume-level") != null) { document = ui; break; }
                    if (document == null) return;
                    game.SetPaused(false);
                    game.enabled = false;
                    AdService.Instance.SetBanner(false);
                    capture = new LevelRenderCapture(game, document, device == 0 ? 2622 : 2752, device == 0 ? 1206 : 2064);
                    step = 1;
                    due = EditorApplication.timeSinceStartup + 3;
                    return;
                }
                capture.Save(Folder + (device == 0 ? "iPhone-" : "iPad-") + (index + 1) + ".png");
                capture.Dispose(); capture = null;
                game.enabled = true;
                if (++index == Scenes.Length) { index = 0; device++; }
                if (device == 2)
                {
                    File.WriteAllText(Folder + "capture-result.txt", "PASS: six unedited gameplay renders; iPhone 2622x1206, iPad 2752x2064. No puzzle moves or progress changes.");
                    EditorApplication.update -= Tick;
                    SessionState.SetBool(Key, false);
                    EditorApplication.Exit(0);
                    return;
                }
                step = 0;
                loading = SceneManager.LoadSceneAsync(Scenes[index]);
            }
            catch (Exception error)
            {
                capture?.Dispose();
                EditorApplication.update -= Tick;
                SessionState.SetBool(Key, false);
                Debug.LogException(error);
                File.WriteAllText(Folder + "capture-result.txt", "FAIL: " + error.Message);
                EditorApplication.Exit(1);
            }
        }
    }
}

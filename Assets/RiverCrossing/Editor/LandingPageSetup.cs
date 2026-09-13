using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor
{
    public static class LandingPageSetup
    {
        private const string ScenePath = "Assets/Scenes/LandingPage.unity";

        [MenuItem("River Crossing/Open Landing Page")]
        public static void OpenLandingPage()
        {
            if (File.Exists(ScenePath))
            {
                EditorSceneManager.OpenScene(ScenePath);
                return;
            }
            CreateLandingPage();
        }

        [MenuItem("River Crossing/Create Landing Page")]
        public static void CreateLandingPage()
        {
            if (File.Exists(ScenePath)) { Debug.Log("Landing page already exists. Use River Crossing > Open Landing Page."); return; }
            var panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.name = "LandingPanelSettings";
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1280, 720);
            panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            panel.match = 1;
            // Default runtime controls need Unity's theme for slider and toggle internals.
            const string themePath = "Assets/RiverCrossing/Resources/LandingTheme.tss";
            File.WriteAllText(themePath, "@import url(\"unity-theme://default\");\n");
            AssetDatabase.ImportAsset(themePath);
            panel.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(themePath);
            AssetDatabase.CreateAsset(panel, "Assets/RiverCrossing/Resources/LandingPanelSettings.asset");
            var previous = SceneManager.GetActiveScene();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(scene);
            var cameraObject = new GameObject("Menu Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.18f, .54f, .66f);
            camera.orthographic = true;
            camera.cullingMask = 0;
            var menu = new GameObject("Landing Page", typeof(UIDocument));
            menu.GetComponent<UIDocument>().panelSettings = panel;
            var landing = menu.AddComponent<LandingPage>();
            var serialized = new SerializedObject(landing);
            serialized.FindProperty("music").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/RiverCrossing/Audio/RiverTheme.wav");
            serialized.FindProperty("ambience").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/RiverCrossing/Audio/RiverAmbience.wav");
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (previous.IsValid() && !previous.isDirty) EditorSceneManager.CloseScene(previous, true);
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
            foreach (var entry in EditorBuildSettings.scenes)
                if (entry.path != ScenePath) scenes.Add(entry);
            EditorBuildSettings.scenes = scenes.ToArray();
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = menu;
            Debug.Log("River Crossing landing page created. Press Play to explore the menu.");
        }
    }
}

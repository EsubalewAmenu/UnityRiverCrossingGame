using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
namespace RiverCrossing.Editor.Levels
{
    public static class LevelNumberingMigration
    {
        [MenuItem("River Crossing/Polish/Number Introduction Zero")]
        public static void Run()
        {
            if(EditorApplication.isPlaying) return;
            Move("Assets/Scenes/Level01_FirstCrossing.unity","Assets/Scenes/Level00_Introduction.unity");
            Move("Assets/Scenes/Level02_TheOriginal.unity","Assets/Scenes/Level01_TheOriginal.unity");
            var intro=AssetDatabase.LoadAssetAtPath<CrossingLevelDefinition>("Assets/RiverCrossing/Levels/Level01.asset");
            var puzzle=AssetDatabase.LoadAssetAtPath<RiverPuzzleDefinition>("Assets/RiverCrossing/Levels/Level02.asset");
            intro.levelNumber=0; intro.displayTitle="INTRODUCTION"; intro.completionId="Level1"; intro.nextLevelScene="Level01_TheOriginal";
            puzzle.levelNumber=1; puzzle.completionId="Level2";
            EditorUtility.SetDirty(intro); EditorUtility.SetDirty(puzzle);
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            catalog.levels=new[]{new LevelCatalogEntry{number=0,title="Introduction",sceneName="Level00_Introduction"},new LevelCatalogEntry{number=1,title="The Original",sceneName="Level01_TheOriginal"}};
            EditorUtility.SetDirty(catalog);
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/LandingPage.unity");
            var menu=Object.FindFirstObjectByType<LandingPage>(); var so=new SerializedObject(menu);
            so.FindProperty("firstLevelScene").stringValue="Level00_Introduction"; so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            var scenes=EditorBuildSettings.scenes;
            for(int i=0;i<scenes.Length;i++) scenes[i].path=scenes[i].path.Replace("Level01_FirstCrossing","Level00_Introduction").Replace("Level02_TheOriginal","Level01_TheOriginal");
            EditorBuildSettings.scenes=scenes; AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene("Assets/Scenes/Level01_TheOriginal.unity");
            Debug.Log("NUMBERING UPDATED. Intro 0, Original 1. Existing completion retained.");
        }
        private static void Move(string from,string to)
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(from)==null) return;
            string error=AssetDatabase.MoveAsset(from,to); if(!string.IsNullOrEmpty(error)) throw new System.Exception(error);
        }
    }
}

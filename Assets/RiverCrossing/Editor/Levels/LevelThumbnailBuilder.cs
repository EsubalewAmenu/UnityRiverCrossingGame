using System.IO;
using RiverCrossing.Levels;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace RiverCrossing.Editor.Levels
{
    public static class LevelThumbnailBuilder
    {
        [MenuItem("River Crossing/Presentation/Build Level Thumbnails")]
        public static void Build()
        {
            if(EditorApplication.isPlaying) return;
            string original=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            Directory.CreateDirectory("Assets/RiverCrossing/Resources/LevelThumbnails");
            var catalog=AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/RiverCrossing/Levels/LevelCatalog.asset");
            foreach(var entry in catalog.levels)
            {
                EditorSceneManager.OpenScene("Assets/Scenes/"+entry.sceneName+".unity");
                var game=Object.FindFirstObjectByType<CrossingLevelController>(); var camera=game.environment.levelCamera;
                game.environment.ApplyLighting();
                var target=new RenderTexture(640,360,24); target.Create(); var prior=RenderTexture.active; var old=camera.targetTexture;
                var pixels=new Texture2D(640,360,TextureFormat.RGB24,false);
                try
                {
                    camera.targetTexture=target; camera.aspect=16f/9; camera.Render(); RenderTexture.active=target;
                    pixels.ReadPixels(new Rect(0,0,640,360),0,0); pixels.Apply();
                    File.WriteAllBytes("Assets/RiverCrossing/Resources/LevelThumbnails/Level"+entry.number+".png",pixels.EncodeToPNG());
                }
                finally { RenderTexture.active=prior; camera.targetTexture=old; camera.ResetAspect(); target.Release(); Object.DestroyImmediate(target); Object.DestroyImmediate(pixels); }
            }
            EditorSceneManager.OpenScene(original); AssetDatabase.Refresh();
        }
    }
}

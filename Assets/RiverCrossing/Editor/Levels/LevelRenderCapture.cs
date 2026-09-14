using System;
using System.IO;
using RiverCrossing.Levels;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Editor.Levels
{
    /// <summary>Reusable camera + UI capture for any crossing level. Always restores runtime render targets.</summary>
    internal sealed class LevelRenderCapture : IDisposable
    {
        private readonly Camera camera;
        private readonly UIDocument document;
        private readonly RenderTexture scene,output,oldCamera,oldPanel;
        private readonly VisualElement backdrop;
        public LevelRenderCapture(CrossingLevelController game,UIDocument ui,int width=1280,int height=720)
        {
            camera=game.levelCamera; document=ui; oldCamera=camera.targetTexture; oldPanel=ui.panelSettings.targetTexture;
            scene=new RenderTexture(width,height,24); scene.Create();
            output=new RenderTexture(width,height,24); output.Create();
            camera.targetTexture=scene; camera.aspect=width/(float)height; ui.panelSettings.targetTexture=output;
            game.FrameCamera();
            foreach(var component in ui.GetComponents<MonoBehaviour>()) if(component is ICrossingHud hud) hud.Refresh();
            backdrop=new VisualElement{pickingMode=PickingMode.Ignore};
            backdrop.style.position=Position.Absolute; backdrop.style.left=0; backdrop.style.top=0;
            backdrop.style.width=Length.Percent(100); backdrop.style.height=Length.Percent(100);
            backdrop.style.backgroundImage=Background.FromRenderTexture(scene); ui.rootVisualElement.Insert(0,backdrop);
        }
        public void Save(string path)
        {
            var prior=RenderTexture.active; Texture2D image=null;
            try
            {
                RenderTexture.active=output; image=new Texture2D(output.width,output.height,TextureFormat.RGB24,false);
                image.ReadPixels(new Rect(0,0,output.width,output.height),0,0); image.Apply();
                File.WriteAllBytes(path,image.EncodeToPNG());
            }
            finally { RenderTexture.active=prior; if(image!=null) UnityEngine.Object.DestroyImmediate(image); }
        }
        public void Dispose()
        {
            backdrop.RemoveFromHierarchy();
            if(camera!=null) { camera.targetTexture=oldCamera; camera.ResetAspect(); }
            if(document!=null) document.panelSettings.targetTexture=oldPanel;
            scene.Release(); output.Release(); UnityEngine.Object.DestroyImmediate(scene); UnityEngine.Object.DestroyImmediate(output);
        }
    }
}

using UnityEngine;

namespace RiverCrossing.Levels
{
    /// <summary>One shared valley prefab supplies scenery, river, camera, lighting, audio and crossing anchors.</summary>
    public sealed class RiverEnvironment : MonoBehaviour
    {
        public bool night; public Camera levelCamera;
        public Renderer river;
        public Transform leftLanding, rightLanding, leftMooring, rightMooring;
        public AudioSource music, ambience;
        private void Awake() => ApplyLighting();
        public void ApplyLighting()
        {
            if(night) { RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight=new Color(.24f,.29f,.42f); RenderSettings.fog=true; RenderSettings.fogMode=FogMode.Linear; RenderSettings.fogColor=new Color(.035f,.075f,.15f); RenderSettings.fogStartDistance=36; RenderSettings.fogEndDistance=95; return; }
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.72f,.84f,.88f);
            RenderSettings.ambientEquatorColor=new Color(.62f,.72f,.55f);
            RenderSettings.ambientGroundColor=new Color(.35f,.42f,.33f);
            RenderSettings.fog=true; RenderSettings.fogMode=FogMode.Linear;
            RenderSettings.fogColor=new Color(.57f,.82f,.84f);
            RenderSettings.fogStartDistance=36; RenderSettings.fogEndDistance=95;
        }
    }
}

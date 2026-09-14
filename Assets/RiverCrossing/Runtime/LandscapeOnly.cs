using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing
{
    /// <summary>Landscape on mobile; a blocking rotate panel for portrait host windows (including WebGL).</summary>
    public sealed class LandscapeOnly : MonoBehaviour
    {
        public static bool Blocked => Screen.width<Screen.height;
        private VisualElement cover;
        private PanelSettings panel;
        private bool wasBlocked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Create()
        {
            Screen.autorotateToPortrait=false; Screen.autorotateToPortraitUpsideDown=false;
            Screen.autorotateToLandscapeLeft=true; Screen.autorotateToLandscapeRight=true;
            Screen.orientation=ScreenOrientation.AutoRotation;
            var root=new GameObject("Landscape only",typeof(LandscapeOnly)); DontDestroyOnLoad(root);
        }
        private void Awake()
        {
            panel=Instantiate(Resources.Load<PanelSettings>("LandingPanelSettings")); panel.targetTexture=null; panel.sortingOrder=10000;
            var document=gameObject.AddComponent<UIDocument>(); document.panelSettings=panel; document.sortingOrder=10000;
            var root=document.rootVisualElement; root.pickingMode=PickingMode.Ignore;
            cover=new VisualElement{name="landscape-required",focusable=true};
            cover.style.position=Position.Absolute; cover.style.left=cover.style.right=cover.style.top=cover.style.bottom=0;
            cover.style.backgroundColor=new Color(.08f,.22f,.24f); cover.style.alignItems=Align.Center; cover.style.justifyContent=Justify.Center;
            var title=new Label("TURN YOUR DEVICE"); title.style.fontSize=30; title.style.color=Color.white;
            var text=new Label("River Crossing plays in landscape."); text.style.fontSize=18; text.style.color=new Color(.85f,.92f,.82f);
            cover.Add(title); cover.Add(text); root.Add(cover);
            cover.RegisterCallback<KeyDownEvent>(evt=>evt.StopPropagation()); Update();
        }
        private void Update()
        {
            bool blocked=Blocked; cover.style.display=blocked?DisplayStyle.Flex:DisplayStyle.None;
            if(blocked&&!wasBlocked) cover.Focus(); wasBlocked=blocked;
        }
        private void OnDestroy() { if(panel!=null) Destroy(panel); }
    }
}

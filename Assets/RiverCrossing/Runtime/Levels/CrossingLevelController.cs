using UnityEngine;
using RiverCrossing.Ads;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace RiverCrossing.Levels
{
    public interface ICrossingHud
    {
        bool HasFocusedButton { get; }
        bool BlocksWorldPointer(Vector2 screen);
        void Refresh();
        void ResetPanels();
    }

    /// <summary>Shared level lifecycle, camera framing, pointer input, audio, pause and actor animation.</summary>
    public abstract class CrossingLevelController : MonoBehaviour
    {
        public CrossingLevelDefinition definition;
        public RiverEnvironment environment;
        public CrossingCharacter traveller;
        public CrossingBoat boat;
        // These serialized names preserve existing Level 1 scene references during migration.
        [HideInInspector] public Camera levelCamera;
        [HideInInspector] public Transform leftLanding, rightLanding, leftMooring, rightMooring;
        [HideInInspector] public AudioSource music, ambience;
        [HideInInspector] public Renderer river;
        public bool Paused { get; private set; }
        public float Progress { get; protected set; }
        public bool ReducedMotion { get; private set; }
        protected float elapsed, animationClock;
        protected Vector3 movementStart;
        protected bool leaving;
        private Material riverMaterial;
        private AudioSource effects;
        private AudioClip arrivalChime;
        private CrossingFeedback atmosphere;
        public bool ChallengeMode { get; private set; }
        private int minimum;
        private int suppressPointerThroughFrame=-1;
        public int MinimumCrossings => minimum>0?minimum:(minimum=CrossingHints.Minimum(definition));
        public void StartChallenge(){Restart();ChallengeMode=true;Hud.Refresh();}
        public void ReplayNormally(){ChallengeMode=false;Restart();Hud.Refresh();}
        protected abstract ICrossingHud Hud { get; }
        protected abstract bool IsFinished { get; }
        protected abstract bool IsRowing { get; }
        protected abstract bool IsWalking { get; }
        protected abstract bool IsSeated { get; }
        protected abstract bool IsCelebrating { get; }
        protected abstract void BindHud();
        protected abstract void Advance(float deltaTime);
        protected abstract void HandleHit(Collider hit);
        public abstract void PrimaryAction();

        protected virtual void Awake()
        {
            if (environment != null)
            {
                levelCamera=environment.levelCamera; river=environment.river;
                leftLanding=environment.leftLanding; rightLanding=environment.rightLanding;
                leftMooring=environment.leftMooring; rightMooring=environment.rightMooring;
                music=environment.music; ambience=environment.ambience;
            }
            ReducedMotion=PlayerPrefs.GetInt("RiverCrossing.Menu.ReducedMotion",0)==1;
            riverMaterial=new Material(river.sharedMaterial); river.sharedMaterial=riverMaterial;
            effects=gameObject.AddComponent<AudioSource>(); arrivalChime=MakeChime();
            bool muted=PlayerPrefs.GetInt("RiverCrossing.Menu.Muted",0)==1;
            float volume=muted?0:PlayerPrefs.GetFloat("RiverCrossing.Menu.Music",.5f);
            music.volume=volume*.65f; ambience.volume=volume*.4f;
            effects.volume=muted?0:PlayerPrefs.GetFloat("RiverCrossing.Menu.Effects",.7f);
            Restart();
        }
        protected virtual void Start() { atmosphere=gameObject.AddComponent<CrossingFeedback>(); atmosphere.Bind(this); BindHud(); }
        protected virtual void Update()
        {
            if(LandscapeOnly.Blocked||AdService.Instance.Busy) return;
            FrameCamera();
            if(Keyboard.current!=null&&Keyboard.current.escapeKey.wasPressedThisFrame&&!leaving) SetPaused(!Paused);
            if(!Paused&&!leaving)
            {
                var pointer=Pointer.current;
                if(Time.frameCount>suppressPointerThroughFrame&&pointer!=null&&pointer.press.wasPressedThisFrame&&!Hud.BlocksWorldPointer(pointer.position.ReadValue())
                    &&Physics.Raycast(levelCamera.ScreenPointToRay(pointer.position.ReadValue()),out var hit,200)) HandleHit(hit.collider);
                if(Keyboard.current!=null&&Keyboard.current.spaceKey.wasPressedThisFrame&&!Hud.HasFocusedButton) PrimaryAction();
                Tick(Time.deltaTime);
            }
            Hud.Refresh();
        }
        public void FrameCamera()
        {
            float reserved=Mathf.Clamp01(AdService.Instance.BannerReservedPixels/Mathf.Max(1,Screen.height));
            // Always clear the entire framebuffer. A partial viewport leaves pixels beside
            // a cutout-aware native banner undefined on some Android GPUs.
            levelCamera.rect=new Rect(0,0,1,1);
            float width=levelCamera.targetTexture!=null?levelCamera.targetTexture.width:Screen.width;
            float height=levelCamera.targetTexture!=null?levelCamera.targetTexture.height:Screen.height;
            levelCamera.aspect=width/Mathf.Max(1,height*(1-reserved));
            levelCamera.ResetProjectionMatrix();
            if(levelCamera.orthographic) levelCamera.orthographicSize=Mathf.Max(7.8f,13.8f/levelCamera.aspect);
            else levelCamera.fieldOfView=2*Mathf.Atan(Mathf.Tan(45*Mathf.Deg2Rad/2)*Mathf.Max(1,(16f/9)/levelCamera.aspect))*Mathf.Rad2Deg;
            var clip=Matrix4x4.identity;clip.m11=1-reserved;clip.m13=-reserved;
            levelCamera.projectionMatrix=clip*levelCamera.projectionMatrix;
        }
        public void Tick(float deltaTime)
        {
            if(Paused||leaving||LandscapeOnly.Blocked||AdService.Instance.Busy) return;
            elapsed+=Mathf.Max(0,deltaTime); animationClock+=Mathf.Max(0,deltaTime);
            Advance(Mathf.Max(0,deltaTime));
            boat?.Animate(IsRowing,animationClock,ReducedMotion);
            AnimateActors();
            atmosphere?.Tick(animationClock,IsRowing,IsWalking,ReducedMotion);
            riverMaterial.SetFloat("_FlowTime",ReducedMotion?0:animationClock);
        }
        protected virtual void AnimateActors()
        {
            if(traveller==null) return;
            traveller.Pose(IsSeated,IsWalking||IsRowing,IsCelebrating,animationClock,ReducedMotion);
            if(IsSeated) traveller.HoldOars(boat);
        }
        public virtual void Restart()
        {
            elapsed=animationClock=Progress=0; Paused=false; atmosphere?.ResetEffects();
            if(traveller!=null)
            {
                traveller.transform.SetParent(null,true); traveller.transform.position=leftLanding.position;
                traveller.transform.rotation=Quaternion.Euler(0,90,0);
                traveller.Pose(false,false,false,0,true);
            }
            boat?.MoveBetween(leftMooring.position,rightMooring.position,0);
            boat?.Animate(false,0,true);
            if(music!=null) music.UnPause(); if(ambience!=null) ambience.UnPause();
            Hud?.ResetPanels();
        }
        public void SetPaused(bool paused)
        {
            if(IsFinished||leaving) return;
            if(Paused&&!paused)suppressPointerThroughFrame=Time.frameCount+1;
            Paused=paused; atmosphere?.SetPaused(paused);
            if(paused) { music.Pause(); ambience.Pause(); }
            else { music.UnPause(); ambience.UnPause(); }
        }
        protected void CompleteLevel()
        {
            CrossingRecords.Record(definition,this is BridgeController bridge&&!bridge.Session.WeightMode?bridge.Session.UsedMinutes:this is IPuzzleLevel puzzle?puzzle.Crossings:1);
            PlayerPrefs.SetInt(definition.CompletionKey,1); PlayerPrefs.Save();
            effects.PlayOneShot(arrivalChime); if(traveller!=null) traveller.transform.rotation=Quaternion.Euler(0,165,0);
        }
        protected static void MoveArc(Transform actor,Vector3 from,Vector3 to,float progress,float height)
        {
            float t=Mathf.Clamp01(progress);
            actor.position=Vector3.Lerp(from,to,Mathf.SmoothStep(0,1,t))+Vector3.up*Mathf.Sin(t*Mathf.PI)*height;
        }
        public void GoToMenu() => LoadScene(definition.menuScene);
        public void GoToNextLevel() => LoadScene(definition.nextLevelScene);
        public bool HasNextLevel => !string.IsNullOrEmpty(definition.nextLevelScene)&&Application.CanStreamedLevelBeLoaded(definition.nextLevelScene);
        private void LoadScene(string scene)
        {
            if(leaving||string.IsNullOrEmpty(scene)||!Application.CanStreamedLevelBeLoaded(scene)) return;
            leaving=true; SceneManager.LoadSceneAsync(scene);
        }
        private static AudioClip MakeChime()
        {
            const int rate=22050; var samples=new float[rate]; float[] notes={523.25f,659.25f,783.99f};
            for(int i=0;i<samples.Length;i++) for(int n=0;n<notes.Length;n++)
            {
                float t=i/(float)rate-n*.14f;
                if(t>=0) samples[i]+=Mathf.Sin(t*2*Mathf.PI*notes[n])*Mathf.Exp(-t*7)*Mathf.Min(t*100,1)*.12f;
            }
            var clip=AudioClip.Create("Crossing complete",rate,1,rate,false); clip.SetData(samples,0); return clip;
        }
        protected virtual void OnDestroy()
        {
            AdService.Instance.SetBanner(false);
            if(riverMaterial!=null) Destroy(riverMaterial);
            if(arrivalChime!=null) Destroy(arrivalChime);
        }
    }
}

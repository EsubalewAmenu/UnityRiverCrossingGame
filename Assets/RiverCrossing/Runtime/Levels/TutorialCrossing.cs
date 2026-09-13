using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RiverCrossing.Levels
{
    public sealed class TutorialCrossing : MonoBehaviour
    {
        public CrossingLevelDefinition definition;
        public CrossingCharacter traveller;
        public CrossingBoat boat;
        public Camera levelCamera;
        public Transform leftLanding, rightLanding, leftMooring, rightMooring;
        public TutorialHud hud;
        public AudioSource music, ambience;
        public Renderer river;
        public CrossingSession Session { get; } = new CrossingSession();
        public bool Paused { get; private set; }
        public float Progress { get; private set; }
        public bool ReducedMotion { get; private set; }
        private float elapsed, animationClock;
        private Vector3 movementStart;
        private Material riverMaterial;
        private AudioSource effects;
        private AudioClip arrivalChime;
        private bool leaving;

        private void Awake()
        {
            ReducedMotion = PlayerPrefs.GetInt("RiverCrossing.Menu.ReducedMotion", 0) == 1;
            riverMaterial = new Material(river.sharedMaterial);
            river.sharedMaterial = riverMaterial;
            effects = gameObject.AddComponent<AudioSource>();
            arrivalChime = MakeChime();
            bool muted = PlayerPrefs.GetInt("RiverCrossing.Menu.Muted", 0) == 1;
            float volume = muted ? 0 : PlayerPrefs.GetFloat("RiverCrossing.Menu.Music", .5f);
            music.volume = volume * .65f;
            ambience.volume = volume * .4f;
            effects.volume = muted ? 0 : PlayerPrefs.GetFloat("RiverCrossing.Menu.Effects", .7f);
            Restart();
        }

        private void Start() { hud.Bind(this); }

        private void Update()
        {
            // Keep the whole crossing visible when the display aspect changes.
            if (levelCamera.orthographic) levelCamera.orthographicSize = Mathf.Max(7.8f, 13.8f / levelCamera.aspect);
            else levelCamera.fieldOfView = 2 * Mathf.Atan(Mathf.Tan(45 * Mathf.Deg2Rad / 2) * Mathf.Max(1, (16f / 9) / levelCamera.aspect)) * Mathf.Rad2Deg;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !leaving)
                SetPaused(!Paused);
            if (!Paused && !leaving)
            {
                HandlePointer();
                if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame && !hud.HasFocusedButton)
                    PrimaryAction();
                Tick(Time.deltaTime);
            }
            hud.Refresh();
        }

        private void HandlePointer()
        {
            var pointer = Pointer.current;
            if (pointer == null || !pointer.press.wasPressedThisFrame) return;
            var screen = pointer.position.ReadValue();
            if (hud.BlocksWorldPointer(screen)) return;
            if (!Physics.Raycast(levelCamera.ScreenPointToRay(screen), out var hit, 200)) return;
            if (hit.collider.GetComponentInParent<CrossingCharacter>() != null) TapTraveller();
            else if (hit.collider.GetComponentInParent<CrossingBoat>() != null) TapBoat();
        }

        public void PrimaryAction()
        {
            if (Session.Phase == CrossingPhase.AwaitingBoarding || Session.Phase == CrossingPhase.Arrived) TapTraveller();
            else if (Session.Phase == CrossingPhase.Aboard) TapBoat();
        }

        public void TapTraveller()
        {
            if (Paused || leaving) return;
            if (Session.TryBoard())
            {
                movementStart = traveller.transform.position;
                elapsed = 0;
            }
            else if (Session.TryDisembark())
            {
                traveller.transform.SetParent(null, true);
                movementStart = traveller.transform.position;
                elapsed = 0;
            }
        }

        public void TapBoat()
        {
            if (Paused || leaving) return;
            if (Session.TryCross()) elapsed = 0;
            else if (Session.Phase == CrossingPhase.AwaitingBoarding) hud.ShowHint("The boat needs its rower. Tap the traveller first.");
        }

        /// <summary>All movement advances from this clock, so pause/restart cancel cleanly without pending coroutines.</summary>
        public void Tick(float deltaTime)
        {
            if (Paused || leaving) return;
            elapsed += deltaTime;
            animationClock += deltaTime;
            var phase = Session.Phase;
            if (phase == CrossingPhase.Boarding)
            {
                float t = Mathf.Clamp01(elapsed / definition.boardingDuration);
                traveller.transform.position = Vector3.Lerp(movementStart, boat.seat.position, Mathf.SmoothStep(0, 1, t)) + Vector3.up * Mathf.Sin(t * Mathf.PI) * .35f;
                if (t >= 1)
                {
                    traveller.transform.SetParent(boat.seat, false);
                    traveller.transform.localPosition = Vector3.zero;
                    traveller.transform.localRotation = Quaternion.Euler(0, 90, 0);
                    Session.FinishBoarding();
                }
                Progress = t * .18f;
            }
            else if (phase == CrossingPhase.Crossing)
            {
                float t = Mathf.Clamp01(elapsed / definition.crossingDuration);
                boat.MoveBetween(leftMooring.position, rightMooring.position, t);
                Progress = .18f + t * .64f;
                if (t >= 1) Session.FinishCrossing();
            }
            else if (phase == CrossingPhase.Disembarking)
            {
                float t = Mathf.Clamp01(elapsed / definition.disembarkingDuration);
                traveller.transform.position = Vector3.Lerp(movementStart, rightLanding.position, Mathf.SmoothStep(0, 1, t)) + Vector3.up * Mathf.Sin(t * Mathf.PI) * .4f;
                Progress = .82f + t * .18f;
                if (t >= 1 && Session.FinishDisembarking())
                {
                    PlayerPrefs.SetInt(definition.CompletionKey, 1);
                    PlayerPrefs.Save();
                    effects.PlayOneShot(arrivalChime);
                    traveller.transform.rotation = Quaternion.Euler(0, 165, 0);
                }
            }
            phase = Session.Phase;
            bool walking = phase == CrossingPhase.Boarding || phase == CrossingPhase.Disembarking;
            traveller.Pose(Session.IsAboard && !walking, walking || phase == CrossingPhase.Crossing, phase == CrossingPhase.Completed, animationClock, ReducedMotion);
            boat.Animate(phase == CrossingPhase.Crossing, animationClock, ReducedMotion);
            riverMaterial.SetFloat("_FlowTime", ReducedMotion ? 0 : animationClock);
        }

        public void Restart()
        {
            Session.Reset();
            elapsed = animationClock = Progress = 0;
            Paused = false;
            traveller.transform.SetParent(null, true);
            traveller.transform.position = leftLanding.position;
            traveller.transform.rotation = Quaternion.Euler(0, 90, 0);
            boat.MoveBetween(leftMooring.position, rightMooring.position, 0);
            traveller.Pose(false, false, false, 0, true);
            boat.Animate(false, 0, true);
            if (music != null) music.UnPause();
            if (ambience != null) ambience.UnPause();
            if (hud != null) hud.ResetPanels();
        }

        public void SetPaused(bool paused)
        {
            if (Session.Phase == CrossingPhase.Completed || leaving) return;
            Paused = paused;
            if (paused) { music.Pause(); ambience.Pause(); }
            else { music.UnPause(); ambience.UnPause(); }
        }

        public void GoToMenu() => LoadScene(definition.menuScene);
        public void GoToNextLevel() => LoadScene(definition.nextLevelScene);
        public bool HasNextLevel => !string.IsNullOrEmpty(definition.nextLevelScene) && Application.CanStreamedLevelBeLoaded(definition.nextLevelScene);
        private void LoadScene(string scene)
        {
            if (leaving || string.IsNullOrEmpty(scene) || !Application.CanStreamedLevelBeLoaded(scene)) return;
            leaving = true;
            SceneManager.LoadSceneAsync(scene);
        }

        private static AudioClip MakeChime()
        {
            const int rate = 22050;
            var samples = new float[rate];
            float[] notes = { 523.25f, 659.25f, 783.99f };
            for (int i = 0; i < samples.Length; i++)
                for (int n = 0; n < notes.Length; n++)
                {
                    float t = i / (float)rate - n * .14f;
                    if (t >= 0) samples[i] += Mathf.Sin(t * 2 * Mathf.PI * notes[n]) * Mathf.Exp(-t * 7) * Mathf.Min(t * 100, 1) * .12f;
                }
            var clip = AudioClip.Create("Crossing complete", rate, 1, rate, false);
            clip.SetData(samples, 0); return clip;
        }
        private void OnDestroy()
        {
            if (riverMaterial != null) Destroy(riverMaterial);
            if (arrivalChime != null) Destroy(arrivalChime);
        }
    }
}

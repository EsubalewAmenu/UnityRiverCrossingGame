using System;
using RiverCrossing.Ads;
using RiverCrossing.Levels;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RiverCrossing
{
    /// <summary>The menu owns presentation only; puzzle scenes can be assigned when they are ready.</summary>
    [RequireComponent(typeof(UIDocument))]
    public sealed class LandingPage : MonoBehaviour
    {
        [SerializeField, Tooltip("Leave empty until the first puzzle scene is ready and added to Build Settings.")]
        private string firstLevelScene = "";
        public string FirstLevelScene => firstLevelScene;
        [SerializeField] private RiverCrossing.Levels.LevelCatalog levelCatalog;
        [SerializeField] private AudioClip music;
        [SerializeField] private AudioClip ambience;

        private const string Prefix = "RiverCrossing.Menu.";
        private VisualElement root, safeArea, home, overlay, dialog, title;
        private Button returnFocus;
        private AudioSource musicSource, ambienceSource, effectsSource;
        private AudioClip clickClip;
        private bool reducedMotion, muted;
        private float musicVolume, effectsVolume;
        private string selectedBoat;
        private readonly VisualElement[] sparkles = new VisualElement[18];
        private readonly Vector2[] sparklePositions = new Vector2[18];
        private Rect lastSafeArea;
        private Vector2Int lastScreen;

        private void OnEnable()
        {
            musicVolume = PlayerPrefs.GetFloat(Prefix + "Music", .5f);
            effectsVolume = PlayerPrefs.GetFloat(Prefix + "Effects", .7f);
            reducedMotion = PlayerPrefs.GetInt(Prefix + "ReducedMotion", 0) == 1;
            muted = PlayerPrefs.GetInt(Prefix + "Muted", 0) == 1;
            selectedBoat = PlayerPrefs.GetString(Prefix + "Boat", "Classic");
            root = GetComponent<UIDocument>().rootVisualElement;
            root.Clear();
            root.styleSheets.Add(Resources.Load<StyleSheet>("LandingPage"));
            root.AddToClassList("landing-root");
            var background = Element(root, "landscape");
            background.style.backgroundImage = Resources.Load<Texture2D>("RiverLandscape");
            background.pickingMode = PickingMode.Ignore;
            var shade = Element(root, "bottom-shade");
            shade.pickingMode = PickingMode.Ignore;
            var particles = Element(root, "particles");
            particles.pickingMode = PickingMode.Ignore;
            for (int i = 0; i < sparkles.Length; i++)
            {
                sparkles[i] = Element(particles, "sparkle");
                sparkles[i].pickingMode = PickingMode.Ignore;
                sparklePositions[i] = new Vector2(24 + (i * 13.7f) % 67, 38 + (i * 9.3f) % 56);
            }
            safeArea = Element(root, "safe-area");
            home = Element(safeArea, "home");
            BuildHome();
            overlay = Element(safeArea, "overlay");
            overlay.style.display = DisplayStyle.None;
            overlay.RegisterCallback<PointerDownEvent>(evt => { if (evt.target == overlay) CloseDialog(); });
            root.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            SetupAudio();
            UpdateSafeArea();
        }

        private void BuildHome()
        {
            var top = Element(home, "top-bar");
            Text(top, "A LITTLE LOGIC. A BIG ADVENTURE.", "eyebrow");
            var sound = ActionButton(top, muted ? "SOUND OFF" : "SOUND ON", "sound-button", () =>
            {
                muted = !muted;
                PlayerPrefs.SetInt(Prefix + "Muted", muted ? 1 : 0);
                PlayerPrefs.Save();
                ApplyAudio();
                home.Q<Button>("sound-toggle").text = muted ? "SOUND OFF" : "SOUND ON";
            });
            sound.name = "sound-toggle";
            sound.tooltip = "Mute or unmute menu audio";
            title = Element(home, "title-block");
            Text(title, "THE GREAT", "title-kicker");
            Text(title, "RIVER", "title-river");
            Text(title, "CROSSING", "title-crossing");
            Text(title, "Small boat. Clever moves. Endless possibilities.", "subtitle");
            var playArea = Element(home, "play-area");
            var play = ActionButton(playArea, "PLAY  ›", "play-button", () => OpenLevels());
            play.name = "play-button";
            Text(playArea, "YOUR NEXT ADVENTURE IS JUST ACROSS THE RIVER", "play-caption");
            var footer = Element(home, "footer");
            var left = Element(footer, "footer-group");
            MenuButton(left, "settings-button", "gear", "SETTINGS", OpenSettings);
            var right = Element(footer, "footer-group");
            MenuButton(right, "levels-button", "levels", "LEVELS", OpenLevels);
            MenuButton(right, "boats-button", "boat", "BOAT SHOP", OpenBoats);
            Text(home, "RIVER CROSSING  /  THE JOURNEY BEGINS", "version-label");
        }

        private void MenuButton(VisualElement parent, string name, string icon, string label, Action action)
        {
            var button = ActionButton(parent, "", "menu-button", action);
            button.name = name;
            button.Add(new MenuIcon(icon));
            Text(button, label, "menu-label").pickingMode = PickingMode.Ignore;
        }

        public void OpenLevels()
        {
            OpenDialog("CHOOSE YOUR CROSSING", "Every great journey starts with one small boat.", "levels-dialog");
            dialog.AddToClassList("level-gallery-dialog");
            var nav=Element(dialog,"gallery-navigation"); Text(nav,"EXPLORE THE RIVER", "chapter-title");
            var arrows=Element(nav,"footer-group");
            var gallery=new ScrollView(ScrollViewMode.Horizontal){name="level-gallery"}; gallery.AddToClassList("level-gallery");
            gallery.verticalScrollerVisibility=ScrollerVisibility.Hidden; gallery.horizontalScrollerVisibility=ScrollerVisibility.AlwaysVisible;
            ActionButton(arrows,"‹","gallery-arrow",()=>gallery.scrollOffset-=new Vector2(240,0)).tooltip="Previous levels";
            ActionButton(arrows,"›","gallery-arrow",()=>gallery.scrollOffset+=new Vector2(240,0)).tooltip="Next levels";
            dialog.Add(gallery);
            int total=50;
            if(levelCatalog!=null&&levelCatalog.levels!=null) foreach(var item in levelCatalog.levels) total=Mathf.Max(total,item.number+1);
            Button latestUnlocked=null;
            for(int i=0;i<total;i++)
            {
                int number=i; var entry=levelCatalog!=null?levelCatalog.Find(number):null;
                bool available=entry!=null&&Application.CanStreamedLevelBeLoaded(entry.sceneName);
                bool unlocked=available&&CrossingRecords.IsUnlocked(number);
                bool completed=PlayerPrefs.GetInt("RiverCrossing.Progress.Level"+(number+1),0)==1;
                var tile=ActionButton(gallery,"","level-card",()=>OpenLevel(number)); tile.name="level-"+number;
                var thumbnail=Element(tile,"level-thumbnail"); thumbnail.pickingMode=PickingMode.Ignore;
                var texture=Resources.Load<Texture2D>("LevelThumbnails/Level"+number);
                if(texture!=null) thumbnail.style.backgroundImage=texture;
                else { var icon=new MenuIcon("boat"); icon.AddToClassList("thumbnail-boat"); thumbnail.Add(icon); }
                if(!unlocked){var locked=new MenuIcon("lock"){name="level-lock"};locked.AddToClassList("level-lock");thumbnail.Add(locked);tile.AddToClassList("locked-level");}
                else latestUnlocked=tile;
                Text(tile,"LEVEL "+number,"card-number").pickingMode=PickingMode.Ignore;
                Text(tile,entry!=null?entry.title:"Uncharted crossing","card-title").pickingMode=PickingMode.Ignore;
                string bestKey="RiverCrossing.Progress.Level"+(number+1)+(entry!=null&&entry.scoreInMinutes?".BestMinutes":".BestCrossings");
                Text(tile,!available?"COMING SOON":!unlocked?"PASS LEVEL "+(number-1)+" TO UNLOCK":completed?(PlayerPrefs.GetInt(bestKey,0)>0?"BEST "+PlayerPrefs.GetInt(bestKey)+(entry!=null&&entry.scoreInMinutes?" MINUTES · REPLAY":" CROSSINGS · REPLAY"):"REPLAY"):"PLAY  ›","card-status").pickingMode=PickingMode.Ignore;
                tile.tooltip=entry!=null?entry.title:"This crossing is still being built"; tile.SetEnabled(unlocked);
                if(completed&&entry!=null) Text(tile,CrossingRecords.StarText(CrossingRecords.Stars(entry)),"card-stars").pickingMode=PickingMode.Ignore;
                tile.RegisterCallback<FocusInEvent>(_=>gallery.ScrollTo(tile));
            }
            // Layout must resolve before ScrollTo can position the newest unlocked card.
            bool scrolled=false;
            gallery.contentContainer.RegisterCallback<GeometryChangedEvent>(_=>{
                if(!scrolled&&latestUnlocked!=null&&gallery.contentViewport.layout.width>0){scrolled=true;gallery.schedule.Execute(()=>gallery.ScrollTo(latestUnlocked));}
            });
            Text(dialog,"Swipe, scroll, or use the arrows to explore. New crossings are on the way.","panel-note");
            gallery.RegisterCallback<WheelEvent>(evt=>{ gallery.scrollOffset+=new Vector2(evt.delta.y*35+evt.delta.x*35,0); evt.StopPropagation(); });
        }

        private void OpenFirstLevel()
        {
            if (!string.IsNullOrWhiteSpace(firstLevelScene) && Application.CanStreamedLevelBeLoaded(firstLevelScene))
            {
                SceneManager.LoadSceneAsync(firstLevelScene);
                return;
            }
            OpenDialog("THE FIRST CROSSING", "Our adventure starts here.", "first-level-dialog");
            var boat = new MenuIcon("boat");
            boat.AddToClassList("large-boat");
            dialog.Add(boat);
            Text(dialog, "The riverbank is ready. The first puzzle is coming next.", "body-copy");
            Text(dialog, "For now, explore the menu and pick your favourite boat.", "muted-copy");
            ActionButton(dialog, "BACK TO LEVELS", "primary-button", OpenLevels);
        }

        public void OpenLevel(int number)
        {
            if(!CrossingRecords.IsUnlocked(number))return;
            var entry = levelCatalog != null ? levelCatalog.Find(number) : null;
            if (entry != null && Application.CanStreamedLevelBeLoaded(entry.sceneName))
                SceneManager.LoadSceneAsync(entry.sceneName);
            else if (number == 0) OpenFirstLevel();
        }

        public void OpenSettings()
        {
            OpenDialog("MAKE YOURSELF AT HOME", "A few little things, just the way you like them.", "settings-dialog");
            var musicSlider = new Slider("Music & river ambience", 0, 1) { value = musicVolume, name = "music-slider" };
            musicSlider.AddToClassList("volume-slider");
            musicSlider.RegisterValueChangedCallback(evt => { musicVolume = evt.newValue; ApplyAudio(); });
            dialog.Add(musicSlider);
            var effectsSlider = new Slider("Button sounds", 0, 1) { value = effectsVolume, name = "effects-slider" };
            effectsSlider.AddToClassList("volume-slider");
            effectsSlider.RegisterValueChangedCallback(evt => { effectsVolume = evt.newValue; ApplyAudio(); });
            dialog.Add(effectsSlider);
            var motion = new Toggle("Reduce motion") { value = reducedMotion, name = "motion-toggle" };
            motion.AddToClassList("motion-toggle");
            motion.RegisterValueChangedCallback(evt => reducedMotion = evt.newValue);
            dialog.Add(motion);
            Text(dialog, "Turn off floating effects and title movement for a quieter screen.", "muted-copy");
            var privacy=ActionButton(dialog,"AD PRIVACY OPTIONS","secondary-button",()=>AdService.Instance.ShowPrivacyOptions(message=>Debug.Log(message)));
            privacy.name="ad-privacy-options";
            privacy.schedule.Execute(()=>privacy.style.display=AdService.Instance.PrivacyRequired?DisplayStyle.Flex:DisplayStyle.None).Every(500);
            ActionButton(dialog,"PRIVACY POLICY","secondary-button",()=>Application.OpenURL("https://datascienceplc.com/privacy-policy"));
            ActionButton(dialog, "SAVE & BACK", "primary-button", CloseDialog);
        }

        public void OpenHelp()
        {
            OpenDialog("A BOAT. A RIVER. A LITTLE LOGIC.", "Get everyone safely to the other side.", "help-dialog");
            HelpRow("01", "Get on board", "Tap the farmer and an item to board. They will wait for you.");
            HelpRow("02", "Ready? GO!", "Change the load by tapping items. Press GO when the farmer is seated.");
            HelpRow("03", "Arrive safely", "Passengers step ashore automatically. Keep both banks safe and bring items back when needed.");
            Text(dialog, "Level 1 teaches the basics. Later crossings will introduce passengers and puzzles.", "panel-note");
            ActionButton(dialog, "GOT IT", "primary-button", CloseDialog);
        }

        private void HelpRow(string number, string heading, string body)
        {
            var row = Element(dialog, "help-row");
            Text(row, number, "step-number");
            var copy = Element(row, "help-copy");
            Text(copy, heading, "step-title");
            Text(copy, body, "muted-copy");
        }

        public void OpenBoats()
        {
            OpenDialog("BOAT SKIN SHOP", "A little personality for your next adventure.", "boats-dialog");
            var cards = Element(dialog, "boat-cards");
            string[] names = { "Classic", "Sunset", "Lagoon" };
            Color[] colors = { new Color(.60f, .32f, .13f), new Color(.79f, .27f, .22f), new Color(.12f, .48f, .53f) };
            for (int i = 0; i < names.Length; i++)
            {
                string boatName = names[i];
                var card = Element(cards, "boat-card");
                var boat = new MenuIcon("boat") { HullColor = colors[i] };
                boat.AddToClassList("boat-art");
                card.Add(boat);
                Text(card, boatName.ToUpperInvariant(), "boat-name");
                Text(card, i == 0 ? "Your trusty first boat" : "A fresh coat of adventure", "boat-description");
                var select = ActionButton(card, selectedBoat == boatName ? "SELECTED" : "TRY THIS LOOK", "boat-select", () =>
                {
                    selectedBoat = boatName;
                    PlayerPrefs.SetString(Prefix + "Boat", selectedBoat);
                    PlayerPrefs.Save();
                    OpenBoats();
                });
                select.name = "boat-" + boatName.ToLowerInvariant();
                if (selectedBoat == boatName) card.AddToClassList("selected");
            }
            Text(dialog, "Free menu previews • No purchases yet • Your selection is saved", "panel-note");
        }

        private void OpenDialog(string heading, string subtitle, string name)
        {
            SavePreferences();
            if (overlay.style.display == DisplayStyle.None)
                returnFocus = root.focusController.focusedElement as Button;
            home.SetEnabled(false);
            overlay.Clear();
            overlay.style.display = DisplayStyle.Flex;
            dialog = Element(overlay, "dialog");
            dialog.name = name;
            var header = Element(dialog, "dialog-header");
            var text = Element(header, "dialog-heading");
            Text(text, heading, "dialog-title");
            Text(text, subtitle, "dialog-subtitle");
            var close = ActionButton(header, "×", "close-button", CloseDialog);
            close.name = "close-dialog";
            close.tooltip = "Close (Escape)";
            dialog.schedule.Execute(() => close.Focus());
        }

        public void CloseDialog()
        {
            SavePreferences();
            overlay.style.display = DisplayStyle.None;
            overlay.Clear();
            home.SetEnabled(true);
            (returnFocus ?? home.Q<Button>("play-button")).Focus();
        }

        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode == KeyCode.Escape && overlay.style.display != DisplayStyle.None)
            {
                CloseDialog();
                evt.StopPropagation();
            }
            // Keep keyboard focus inside the visible dialog, including Shift+Tab.
            if (evt.keyCode == KeyCode.Tab && overlay.style.display != DisplayStyle.None)
            {
                var controls = dialog.Query<VisualElement>().Where(e => e.focusable && e.enabledInHierarchy && e.tabIndex >= 0).ToList();
                if (controls.Count == 0) return;
                int index = controls.IndexOf(root.focusController.focusedElement as VisualElement);
                index = (index + (evt.shiftKey ? -1 : 1) + controls.Count) % controls.Count;
                controls[index].Focus();
                root.focusController.IgnoreEvent(evt);
                evt.StopPropagation();
            }
        }

        private void Update()
        {
            if (root == null) return;
            var target = GetComponent<UIDocument>().panelSettings.targetTexture;
            int width = target != null ? target.width : Screen.width;
            int height = target != null ? target.height : Screen.height;
            if (lastScreen.x != width || lastScreen.y != height || (target == null && lastSafeArea != Screen.safeArea)) UpdateSafeArea();
            // Android back and Escape also work if no UI control currently has focus.
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && overlay.style.display != DisplayStyle.None)
                CloseDialog();
            float time = Time.unscaledTime;
            title.style.translate = new Translate(0, reducedMotion ? 0 : Mathf.Sin(time * .8f) * 3);
            for (int i = 0; i < sparkles.Length; i++)
            {
                var p = sparklePositions[i];
                sparkles[i].style.left = Length.Percent(p.x + (reducedMotion ? 0 : Mathf.Sin(time * .22f + i) * 1.4f));
                sparkles[i].style.top = Length.Percent(p.y - (reducedMotion ? 0 : Mathf.Repeat(time * .45f + i, 9)));
                sparkles[i].style.opacity = reducedMotion ? 0 : Mathf.Pow(Mathf.Max(0, Mathf.Sin(time * .85f + i * 1.7f)), 5) * .75f;
            }
        }

        private void UpdateSafeArea()
        {
            var target = GetComponent<UIDocument>().panelSettings.targetTexture;
            lastScreen = target != null ? new Vector2Int(target.width, target.height) : new Vector2Int(Screen.width, Screen.height);
            lastSafeArea = target != null ? new Rect(0, 0, target.width, target.height) : Screen.safeArea;
            float w = Mathf.Max(lastScreen.x, 1), h = Mathf.Max(lastScreen.y, 1);
            safeArea.style.left = Length.Percent(lastSafeArea.xMin / w * 100);
            safeArea.style.right = Length.Percent((w - lastSafeArea.xMax) / w * 100);
            safeArea.style.top = Length.Percent((h - lastSafeArea.yMax) / h * 100);
            safeArea.style.bottom = Length.Percent(lastSafeArea.yMin / h * 100);
            root.EnableInClassList("portrait", w / h < 1.15f);
            root.EnableInClassList("compact", w / h > 2.05f);
        }

        private void SetupAudio()
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.clip = music;
            ambienceSource = gameObject.AddComponent<AudioSource>();
            ambienceSource.loop = true;
            ambienceSource.clip = ambience;
            effectsSource = gameObject.AddComponent<AudioSource>();
            // A short, soft two-tone chime, generated once; no external audio dependency.
            const int rate = 22050;
            var samples = new float[2646];
            for (int i = 0; i < samples.Length; i++)
            {
                float t = (float)i / rate;
                samples[i] = (Mathf.Sin(2 * Mathf.PI * 660 * t) + .35f * Mathf.Sin(2 * Mathf.PI * 990 * t)) * Mathf.Exp(-t * 38) * Mathf.Min(t * 400, 1) * .15f;
            }
            clickClip = AudioClip.Create("Menu chime", samples.Length, 1, rate, false);
            clickClip.SetData(samples, 0);
            ApplyAudio();
            if (music != null) musicSource.Play();
            if (ambience != null) ambienceSource.Play();
        }

        private void ApplyAudio()
        {
            if (musicSource == null) return;
            musicSource.volume = muted ? 0 : musicVolume;
            ambienceSource.volume = muted ? 0 : musicVolume * .4f;
            effectsSource.volume = muted ? 0 : effectsVolume;
        }

        private void SavePreferences()
        {
            PlayerPrefs.SetFloat(Prefix + "Music", musicVolume);
            PlayerPrefs.SetFloat(Prefix + "Effects", effectsVolume);
            PlayerPrefs.SetInt(Prefix + "ReducedMotion", reducedMotion ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void OnApplicationPause(bool paused) { if (paused) SavePreferences(); }
        private void OnDisable()
        {
            SavePreferences();
            if (root != null) root.UnregisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);
            if (musicSource != null) Destroy(musicSource);
            if (ambienceSource != null) Destroy(ambienceSource);
            if (effectsSource != null) Destroy(effectsSource);
            if (clickClip != null) Destroy(clickClip);
        }

        private Button ActionButton(VisualElement parent, string label, string className, Action action)
        {
            var button = new Button(() => { if (!muted && effectsSource != null) effectsSource.PlayOneShot(clickClip); action(); }) { text = label };
            button.AddToClassList(className);
            parent.Add(button);
            return button;
        }
        private static VisualElement Element(VisualElement parent, string className)
        {
            var element = new VisualElement();
            element.AddToClassList(className);
            parent.Add(element);
            return element;
        }
        private static Label Text(VisualElement parent, string value, string className)
        {
            var label = new Label(value);
            label.AddToClassList(className);
            parent.Add(label);
            return label;
        }
    }
}

using System;
using RiverCrossing.Ads;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Levels
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class TutorialHud : MonoBehaviour, ICrossingHud
    {
        private UIDocument document;
        private TutorialCrossing game;
        private VisualElement root, safe, fill, overlay, card, steps, bannerBackdrop;
        private Label instruction, description, levelLabel;
        private Button primary;
        private Label cue;
        private CrossingPhase lastPhase = (CrossingPhase)(-1);
        private bool lastPaused, showingWin, instructionsRequested;
        private float hintUntil;
        private string temporaryHint;
        private Button priorFocus;
        public bool HasFocusedButton => root?.focusController?.focusedElement is Button;

        public void Bind(TutorialCrossing controller)
        {
            game = controller;
            document = GetComponent<UIDocument>();
            root = document.rootVisualElement;
            root.Clear();
            root.styleSheets.Add(Resources.Load<StyleSheet>("TutorialHud"));
            root.AddToClassList("tutorial-root");
            root.pickingMode = PickingMode.Ignore;
            bannerBackdrop=Box(root,"banner-backdrop");bannerBackdrop.pickingMode=PickingMode.Ignore;
            safe = Box(root, "safe-frame");
            safe.pickingMode = PickingMode.Ignore;
            var top = Box(safe, "level-header");
            top.pickingMode = PickingMode.Ignore;
            Button(top, "‹  HOME", "home-level", game.GoToMenu).AddToClassList("utility-button");
            var centre = Box(top, "level-heading");
            centre.pickingMode = PickingMode.Ignore;
            levelLabel = Label(centre, "LEVEL " + game.definition.levelNumber, "level-number");
            var progress = Box(centre, "progress-track");
            fill = Box(progress, "progress-fill");
            var utilities = Box(top, "utilities");
            Button(utilities, "↻", "restart-level", game.Restart).AddToClassList("utility-button");
            Button(utilities, "II  PAUSE", "pause-level", () => game.SetPaused(true)).AddToClassList("utility-button");
            var info = Box(safe, "instruction-card");
            info.pickingMode = PickingMode.Ignore;
            instruction = Label(info, "", "instruction-title");
            description = Label(info, "", "instruction-description");
            cue = Label(safe, "TAP THE FARMER\n▼", "world-cue");
            cue.AddToClassList("world-cue");
            var bottom = Box(safe, "bottom-controls");
            bottom.pickingMode = PickingMode.Ignore;
            steps = Box(bottom, "steps");
            Label(steps, "1  BOARD", "step");
            Label(steps, "2  CROSS", "step");
            Label(steps, "3  ARRIVE", "step");
            primary = Button(bottom, "BOARD THE BOAT  ›", "crossing-action", game.PrimaryAction);
            primary.AddToClassList("action-button");
            Label(bottom, "TAP THE FARMER TO BOARD, THEN PRESS GO", "input-caption");
            overlay = Box(root, "tutorial-overlay");
            overlay.style.display = DisplayStyle.None;
            overlay.RegisterCallback<PointerUpEvent>(evt=>{if(game.Paused&&instructionsRequested){evt.StopPropagation();game.SetPaused(false);Refresh();}},TrickleDown.TrickleDown);
            root.RegisterCallback<KeyDownEvent>(TrapFocus, TrickleDown.TrickleDown);
            instructionsRequested=true; game.SetPaused(true); Refresh();
        }

        public bool BlocksWorldPointer(Vector2 screen)
        {
            if (AdService.Instance.Busy || screen.y>Screen.height-AdService.Instance.BannerReservedPixels || game.Paused || showingWin || root?.panel == null) return true;
            var point = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(screen.x, Screen.height - screen.y));
            var picked = root.panel.Pick(point);
            return picked is Button || picked?.GetFirstAncestorOfType<Button>() != null;
        }

        public void ShowHint(string text) { temporaryHint = text; hintUntil = Time.unscaledTime + 2.5f; }

        public void Refresh()
        {
            if (root == null || game == null) return;
            var target = document.panelSettings.targetTexture;
            float width = target != null ? target.width : Screen.width;
            float height = target != null ? target.height : Screen.height;
            root.EnableInClassList("portrait-level", width / Mathf.Max(1, height) < 1.2f);
            Rect area = target != null ? new Rect(0, 0, width, height) : Screen.safeArea;
            AdService.Instance.SetBanner(true);
            overlay.style.top=Length.Percent(Mathf.Max(100*(height-area.yMax)/Mathf.Max(1,height),100*AdService.Instance.BannerReservedPixels/Mathf.Max(1,Screen.height)));
            overlay.style.bottom=Length.Percent(100*area.yMin/Mathf.Max(1,height));
            safe.style.left = Length.Percent(100 * area.xMin / Mathf.Max(1, width));
            safe.style.right = Length.Percent(100 * (width - area.xMax) / Mathf.Max(1, width));
            safe.style.top = Length.Percent(Mathf.Max(100 * (height - area.yMax) / Mathf.Max(1, height),100*AdService.Instance.BannerReservedPixels/Mathf.Max(1,Screen.height)));
            AdService.Instance.SetBanner(true);
            bannerBackdrop.style.height=Length.Percent(100*AdService.Instance.BannerReservedPixels/Mathf.Max(1,Screen.height));
            safe.style.bottom = Length.Percent(100 * area.yMin / Mathf.Max(1, height));
            fill.style.width = Length.Percent(game.Progress * 100);
            var phase = game.Session.Phase;
            if (phase != lastPhase)
            {
                lastPhase = phase;
                temporaryHint = null;
                switch (phase)
                {
                    case CrossingPhase.AwaitingBoarding: SetCopy("A SMALL STEP. A NEW ADVENTURE.", "Tap the traveller to get into the boat.", "BOARD THE BOAT  ›", "TAP THE TRAVELLER\n▼", 0); break;
                    case CrossingPhase.Boarding: SetCopy("ALL ABOARD!", "Your traveller is getting into the boat.", "BOARDING…", "", 0); break;
                    case CrossingPhase.Aboard: SetCopy("READY WHEN YOU ARE", "Press GO when you are ready to cross.", "CROSS THE RIVER  ›", "TAP THE BOAT\n▼", 1); break;
                    case CrossingPhase.Crossing: SetCopy("YOU'RE ON YOUR WAY", "One little boat. One big adventure.", "CROSSING…", "", 1); break;
                    case CrossingPhase.Arrived: SetCopy("THE OTHER SIDE!", "Tap the traveller to step onto the right bank.", "STEP ASHORE  ›", "TAP TO STEP ASHORE\n▼", 2); break;
                    case CrossingPhase.Disembarking: SetCopy("A SAFE LANDING", "Just a few steps to finish your first crossing.", "STEPPING ASHORE…", "", 2); break;
                    case CrossingPhase.Completed: ShowCompletion(); break;
                }
            }
            if (temporaryHint != null && Time.unscaledTime < hintUntil) description.text = temporaryHint;
            else if (temporaryHint != null) { temporaryHint = null; lastPhase = (CrossingPhase)(-1); }
            bool interactable = phase == CrossingPhase.AwaitingBoarding || phase == CrossingPhase.Aboard || phase == CrossingPhase.Arrived;
            primary.text = "GO  >";
            primary.SetEnabled(phase == CrossingPhase.Aboard && !game.Paused);
            cue.style.display = phase == CrossingPhase.AwaitingBoarding && !game.Paused ? DisplayStyle.Flex : DisplayStyle.None;
            if (interactable)
            {
                Vector3 point = phase == CrossingPhase.Aboard ? game.boat.transform.position + Vector3.up * 2.35f : game.traveller.transform.position + Vector3.up * 2.7f;
                var viewport = game.levelCamera.WorldToViewportPoint(point);
                float rootWidth = root.resolvedStyle.width, rootHeight = root.resolvedStyle.height;
                float safeLeft = safe.resolvedStyle.left, safeTop = safe.resolvedStyle.top;
                cue.style.left = Mathf.Clamp(viewport.x * rootWidth - safeLeft - 85, 4, Mathf.Max(4, safe.resolvedStyle.width - 174));
                cue.style.top = Mathf.Clamp((1 - viewport.y) * rootHeight - safeTop - 42, 155, Mathf.Max(155, safe.resolvedStyle.height - 180));
            }
            if (game.Paused != lastPaused)
            {
                lastPaused = game.Paused;
                if (lastPaused) ShowPause();
                else if (!showingWin) CloseOverlay();
            }
        }

        private void SetCopy(string title, string detail, string action, string callout, int step)
        {
            instruction.text = title; description.text = detail; primary.text = action; cue.text = callout;
            for (int i = 0; i < steps.childCount; i++)
            {
                steps[i].EnableInClassList("current", i == step);
                steps[i].EnableInClassList("finished", i < step);
            }
        }

        private void BeginOverlay(string name)
        {
            priorFocus = root.focusController.focusedElement as Button;
            safe.SetEnabled(false);
            overlay.Clear(); overlay.style.display = DisplayStyle.Flex;
            var scroll=new ScrollView(ScrollViewMode.Vertical);scroll.AddToClassList("modal-scroll");overlay.Add(scroll);
            card = Box(scroll, "result-card"); card.name = name;
        }

        private void ShowCompletion()
        {
            showingWin = true;
            BeginOverlay("level-complete");
            Label(card, "LEVEL " + game.definition.levelNumber + " COMPLETE", "result-title");
            Label(card, "★★★", "reward-star").name="completion-stars";
            Label(card, "YOU MADE IT!", "result-heading");
            Label(card, "From one bank to the other.\nYour first adventure is complete.", "result-copy");
            var actions=Box(card,"completion-actions");
            var replay = Button(actions, "PLAY AGAIN  ↻", "replay-level", game.Restart); replay.AddToClassList("action-button");
            Button(actions, "BACK TO THE RIVERBANK", "completion-home", game.GoToMenu).AddToClassList("secondary-button");
            if (game.HasNextLevel) Button(actions, "NEXT LEVEL  ›", "next-level", game.GoToNextLevel).AddToClassList("secondary-button");
            else Label(card, "More crossings are on the way.", "result-note");
            card.schedule.Execute(() => replay.Focus());
        }

        private void ShowPause()
        {
            BeginOverlay("level-paused");
            Label(card, instructionsRequested?"YOUR FIRST CROSSING":"TAKE A BREATHER", "result-title");
            Label(card, instructionsRequested?"Help the traveller reach the right bank.\n\nTap the traveller to board, then press GO.\nHe steps ashore automatically on arrival.":"The river can wait.", "result-copy");
            var resume = Button(card, instructionsRequested?"START CROSSING  ›":"KEEP GOING  ›", "resume-level", () => game.SetPaused(false)); resume.AddToClassList("action-button");
            if(!instructionsRequested) Button(card, "START AGAIN", "pause-restart", game.Restart).AddToClassList("secondary-button");
            if(!instructionsRequested) Button(card, "BACK TO THE RIVERBANK", "pause-home", game.GoToMenu).AddToClassList("secondary-button");
            card.schedule.Execute(() => resume.Focus());
        }

        public void ResetPanels()
        {
            showingWin = lastPaused = false;
            lastPhase = (CrossingPhase)(-1);
            temporaryHint = null;
            if (overlay != null) CloseOverlay();
        }

        private void CloseOverlay()
        {
            instructionsRequested=false; overlay.style.display = DisplayStyle.None; overlay.Clear(); safe.SetEnabled(true);
            (priorFocus ?? primary)?.Focus();
        }

        private void TrapFocus(KeyDownEvent evt)
        {
            if (overlay.style.display == DisplayStyle.None || evt.keyCode != KeyCode.Tab) return;
            var buttons = card.Query<Button>().ToList();
            int index = buttons.IndexOf(root.focusController.focusedElement as Button);
            buttons[(index + (evt.shiftKey ? -1 : 1) + buttons.Count) % buttons.Count].Focus();
            root.focusController.IgnoreEvent(evt); evt.StopPropagation();
        }

        private static VisualElement Box(VisualElement parent, string style) { var e = new VisualElement(); e.AddToClassList(style); parent.Add(e); return e; }
        private static Label Label(VisualElement parent, string text, string style) { var e = new Label(text) { pickingMode = PickingMode.Ignore }; e.AddToClassList(style); parent.Add(e); return e; }
        private static Button Button(VisualElement parent, string text, string name, Action action) { var e = new Button(action) { text = text, name = name }; parent.Add(e); return e; }
        private void OnDisable() { root?.UnregisterCallback<KeyDownEvent>(TrapFocus, TrickleDown.TrickleDown); }
    }
}

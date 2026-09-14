using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Levels
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class PuzzleHud : MonoBehaviour, ICrossingHud
    {
        private RiverPuzzleController game;
        private UIDocument document;
        private VisualElement root,safe,overlay,card,fill;
        private Label counter;
        private Button cross,undo;
        private bool lastPaused,rulesRequested,helpRequested,terminal;
        private PuzzlePhase lastPhase=(PuzzlePhase)(-1);
        public bool HasFocusedButton => root?.focusController?.focusedElement is Button;

        public void Bind(RiverPuzzleController controller)
        {
            game=controller; document=GetComponent<UIDocument>(); root=document.rootVisualElement;
            root.Clear(); root.styleSheets.Add(Resources.Load<StyleSheet>("PuzzleHud"));
            root.AddToClassList("tutorial-root"); root.AddToClassList("puzzle-root"); root.pickingMode=PickingMode.Ignore;
            safe=Box(root,"safe-frame"); safe.pickingMode=PickingMode.Ignore;
            var top=Box(safe,"level-header"); top.pickingMode=PickingMode.Ignore;
            Button(top,"‹  HOME","home-level",game.GoToMenu,"utility-button");
            var center=Box(top,"level-heading");
            Text(center,"LEVEL "+game.definition.levelNumber+" · "+game.definition.displayTitle,"level-number");
            fill=Box(Box(center,"progress-track"),"progress-fill");
            counter=Text(center,"","puzzle-counter");
            var tools=Box(top,"utilities");
            Button(tools,"RULES","rules-button",()=>{ rulesRequested=true; game.SetPaused(true); },"utility-button");
            Button(tools,"HELP","help-button",()=>{ helpRequested=true; game.SetPaused(true); },"utility-button");
            undo=Button(tools,"UNDO","undo-crossing",game.Undo,"utility-button");
            undo.tooltip="Undo the last crossing";
            Button(tools,"II","pause-level",()=>game.SetPaused(true),"utility-button");
            var bottom=Box(safe,"puzzle-controls");
            cross=Button(bottom,"GO","crossing-action",game.PrimaryAction,"action-button");
            overlay=Box(root,"tutorial-overlay"); overlay.style.display=DisplayStyle.None;
            root.RegisterCallback<KeyDownEvent>(TrapFocus,TrickleDown.TrickleDown);
            Refresh();
        }
        public bool BlocksWorldPointer(Vector2 screen)
        {
            if(game.Paused||terminal||root?.panel==null) return true;
            var position=RuntimePanelUtils.ScreenToPanel(root.panel,new Vector2(screen.x,Screen.height-screen.y));
            var picked=root.panel.Pick(position);
            return picked is Button||picked?.GetFirstAncestorOfType<Button>()!=null;
        }
        public void Refresh()
        {
            if(root==null||game==null) return;
            var target=document.panelSettings.targetTexture;
            float width=target!=null?target.width:Screen.width,height=target!=null?target.height:Screen.height;
            Rect area=target!=null?new Rect(0,0,width,height):Screen.safeArea;
            safe.style.left=Length.Percent(100*area.xMin/Mathf.Max(1,width));
            safe.style.right=Length.Percent(100*(width-area.xMax)/Mathf.Max(1,width));
            safe.style.top=Length.Percent(100*(height-area.yMax)/Mathf.Max(1,height));
            safe.style.bottom=Length.Percent(100*area.yMin/Mathf.Max(1,height));
            root.EnableInClassList("portrait-level",width/Mathf.Max(1,height)<1.2f);
            var session=game.Session;
            fill.style.width=Length.Percent(game.Progress*100);
            counter.text=session.DeliveredCount+" / "+session.PassengerCount+" ITEMS ACROSS  ·  "+session.Crossings+" CROSSINGS";
            cross.SetEnabled(game.CanGo); cross.text="GO";
            undo.SetEnabled(session.CanUndo&&game.Animation==TripAnimation.Idle&&!game.Paused);
            if(session.Phase!=lastPhase)
            {
                lastPhase=session.Phase;
                if(lastPhase==PuzzlePhase.Failed) ShowFailure();
                else if(lastPhase==PuzzlePhase.Completed) ShowComplete();
            }
            if(game.Paused!=lastPaused)
            {
                lastPaused=game.Paused;
                if(lastPaused) ShowPause(); else if(!terminal) CloseOverlay();
            }
        }
        private void BeginOverlay(string name,string heading)
        {
            safe.SetEnabled(false); overlay.Clear(); overlay.style.display=DisplayStyle.Flex;
            card=Box(overlay,"result-card"); card.name=name;
            Text(card,heading,"result-title");
        }
        private void FocusFirst() => card.schedule.Execute(()=>card.Q<Button>()?.Focus());
        private void ShowFailure()
        {
            terminal=true; BeginOverlay("puzzle-failed","A BANK WAS LEFT UNSAFE");
            Text(card,"!","failure-mark");
            Text(card,game.Session.FailureReason,"result-copy");
            Text(card,"The farmer protects the items only on his own bank.","result-copy");
            Button(card,"UNDO LAST CROSSING","failure-undo",game.Undo,"action-button");
            Button(card,"START AGAIN","failure-restart",game.Restart,"secondary-button");
            Button(card,"BACK TO THE RIVERBANK","failure-home",game.GoToMenu,"secondary-button"); FocusFirst();
        }
        private void ShowComplete()
        {
            terminal=true; BeginOverlay("puzzle-complete",game.definition.displayTitle+" · COMPLETE");
            Text(card,"★","reward-star"); Text(card,"EVERYONE IS SAFE!","result-heading");
            string company="Farmer";
            for(int i=0;i<game.Puzzle.passengers.Length;i++)
                company+=(i==game.Puzzle.passengers.Length-1?" and ":", ")+game.Puzzle.passengers[i].displayName.ToLowerInvariant();
            Text(card,company+".\nAll together on the right bank.","result-copy");
            Text(card,game.Session.Crossings+" CROSSINGS  ·  NICELY DONE","result-stat");
            Button(card,"PLAY AGAIN  ↻","replay-level",game.Restart,"action-button");
            Button(card,"BACK TO THE RIVERBANK","completion-home",game.GoToMenu,"secondary-button");
            if(game.HasNextLevel) Button(card,"NEXT LEVEL  ›","next-level",game.GoToNextLevel,"secondary-button");
            else Text(card,"More river puzzles are on the way.","result-note"); FocusFirst();
        }
        private void ShowPause()
        {
            BeginOverlay("puzzle-paused",helpRequested?"HOW TO CROSS":rulesRequested?game.definition.displayTitle+" · RULES":"TAKE A BREATHER");
            if(rulesRequested)
            {
                Text(card,"BOAT CAPACITY: FARMER + 1 ITEM","result-stat");
                foreach(var rule in game.Puzzle.unattendedRules) Text(card,rule.explanation,"result-copy");
                Text(card,"The farmer keeps his bank safe. You may cross alone and bring items back.","result-copy");
            }
            else if(helpRequested)
            {
                Text(card,"Tap the farmer and one item to board, in either order.","result-copy");
                Text(card,"Tap an aboard passenger to step off. Choose another item to swap the load.","result-copy");
                Text(card,"Press GO when the farmer is seated. You can return alone. UNDO takes back the last crossing.","result-copy");
            }
            else Text(card,"Your crossing is paused.","result-copy");
            Button(card,"KEEP GOING  ›","resume-level",()=>game.SetPaused(false),"action-button");
            if(!helpRequested) Button(card,"START AGAIN","pause-restart",game.Restart,"secondary-button");
            Button(card,"BACK TO THE RIVERBANK","pause-home",game.GoToMenu,"secondary-button"); FocusFirst();
        }
        private void CloseOverlay()
        {
            overlay.style.display=DisplayStyle.None; overlay.Clear(); safe.SetEnabled(true); rulesRequested=helpRequested=false; cross.Focus();
        }
        public void ResetPanels()
        {
            terminal=lastPaused=rulesRequested=helpRequested=false; lastPhase=(PuzzlePhase)(-1);
            if(overlay!=null) CloseOverlay();
        }
        private void TrapFocus(KeyDownEvent evt)
        {
            if(overlay.style.display==DisplayStyle.None||evt.keyCode!=KeyCode.Tab) return;
            var buttons=card.Query<Button>().ToList(); int index=buttons.IndexOf(root.focusController.focusedElement as Button);
            buttons[(index+(evt.shiftKey?-1:1)+buttons.Count)%buttons.Count].Focus();
            root.focusController.IgnoreEvent(evt); evt.StopPropagation();
        }
        private static VisualElement Box(VisualElement parent,string style) { var item=new VisualElement(); item.AddToClassList(style); parent.Add(item); return item; }
        private static Label Text(VisualElement parent,string text,string style) { var item=new Label(text){pickingMode=PickingMode.Ignore}; item.AddToClassList(style); parent.Add(item); return item; }
        private static Button Button(VisualElement parent,string text,string name,Action callback,string style)
        { var button=new Button(callback){text=text,name=name}; button.AddToClassList(style); parent.Add(button); return button; }
        private void OnDisable() { root?.UnregisterCallback<KeyDownEvent>(TrapFocus,TrickleDown.TrickleDown); }
    }
}

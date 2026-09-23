using System;
using RiverCrossing.Ads;
using UnityEngine;
using UnityEngine.UIElements;

namespace RiverCrossing.Levels
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class PuzzleHud : MonoBehaviour, ICrossingHud
    {
        private IPuzzleLevel game;
        private UIDocument document;
        private VisualElement root,safe,overlay,card,fill;
        private Label counter,feedback,credits,stormStatus;
        private VisualElement bannerBackdrop;
        private float feedbackUntil;
        private CrossingLevelController Controller => (CrossingLevelController)game;
        public void ShowFeedback(string message){if(feedback==null)return;feedback.text=message;feedbackUntil=Time.unscaledTime+2.5f;}
        public void ClearFeedback(){feedbackUntil=0;}
        private bool TimedBridge=>game is BridgeController bridge&&!bridge.Session.WeightMode;
        private Button cross,undo;
        private Button islandLeft,islandRight,rowA,rowB;
        private Button lanternCarry,askGuard,leftLever,rightLever;
        private Label guardRecord;
        private bool questionRequested;
        private string chosenGuard="A";
        private Button[] fuelButtons;
        private Button largeBoat,smallBoat;
        private Label boatLoad;
        private Button torchOne,torchTwo,carrySpare;
        private Label islandRoute;
        private VisualElement potionControls;
        private Label potionPower;
        private readonly System.Collections.Generic.List<Button> drainButtons=new System.Collections.Generic.List<Button>();
        private bool lastPaused,rulesRequested,helpRequested,terminal,openingRules;
        private int hintCrossings=-1;
        private PuzzlePhase lastPhase=(PuzzlePhase)(-1);
        public bool HasFocusedButton => root?.focusController?.focusedElement is Button;

        public void Bind(IPuzzleLevel controller)
        {
            game=controller; document=GetComponent<UIDocument>(); root=document.rootVisualElement;
            drainButtons.Clear(); root.Clear(); root.styleSheets.Add(Resources.Load<StyleSheet>("PuzzleHud"));
            root.AddToClassList("tutorial-root"); root.AddToClassList("puzzle-root"); root.pickingMode=PickingMode.Ignore;
            bannerBackdrop=Box(root,"banner-backdrop"); bannerBackdrop.pickingMode=PickingMode.Ignore;
            safe=Box(root,"safe-frame"); safe.pickingMode=PickingMode.Ignore;
            var top=Box(safe,"level-header"); top.pickingMode=PickingMode.Ignore;
            Button(top,"‹  HOME","home-level",game.GoToMenu,"utility-button");
            var center=Box(top,"level-heading");
            Text(center,"LEVEL "+game.Definition.levelNumber+" · "+game.Definition.displayTitle,"level-number");
            fill=Box(Box(center,"progress-track"),"progress-fill");
            counter=Text(center,"","puzzle-counter");
            var tools=Box(top,"utilities");
            IconButton(tools,"rules","rules-button","Rules",()=>{ rulesRequested=true; game.SetPaused(true); });
            IconButton(tools,"help","help-button","Help",RequestHint);
            undo=IconButton(tools,"undo","undo-crossing","Undo",RequestUndo);
            undo.tooltip="Undo the last crossing";
            Button(tools,"II  PAUSE","pause-level",()=>game.SetPaused(true),"utility-button");
            var bottom=Box(safe,"puzzle-controls");
            if(game is PopulationCrossingController potionGame&&potionGame.Session.Potion!=null)
            {
                potionControls=Box(bottom,"potion-controls");
                potionPower=Text(potionControls,"","potion-power");
                var choices=Box(potionControls,"potion-choices");
                foreach(string potionId in potionGame.Puzzle.potionRule.containerIds)
                {
                    string id=potionId;
                    var choice=Button(choices,"DRAIN "+id,"drain-"+id,()=>{if(potionGame.Animation==FerryAnimation.Idle&&!game.Paused)potionGame.Session.SelectDrain(id);},"potion-choice");
                    drainButtons.Add(choice);
                }
            }
            if(game is BridgeController dual&&dual.Session.Dual!=null)
            {
                var choices=Box(Box(bottom,"potion-controls"),"potion-choices");
                torchOne=Button(choices,"LIGHT T1","light-t1",()=>{if(!game.Paused)dual.Session.SelectTorch(0);},"potion-choice");
                torchTwo=Button(choices,"LIGHT T2","light-t2",()=>{if(!game.Paused)dual.Session.SelectTorch(1);},"potion-choice");
                carrySpare=Button(choices,"CARRY SPARE","carry-spare",()=>{if(!game.Paused)dual.Session.ToggleCarryBoth();},"potion-choice");
            }
            if(game is IslandController island)
            {
                var route=Box(bottom,"potion-controls");islandRoute=Text(route,"","potion-power");
                var choices=Box(route,"potion-choices");
                islandLeft=Button(choices,"BANK A","island-left",()=>island.SelectDestination(island.Session.Boat-1),"potion-choice");
                islandRight=Button(choices,"BANK B","island-right",()=>island.SelectDestination(island.Session.Boat+1),"potion-choice");
                if(island.Session.Relay){rowA=Button(choices,"ROW A","row-a",()=>island.SelectRower(0),"potion-choice");rowB=Button(choices,"ROW B","row-b",()=>island.SelectRower(1),"potion-choice");}
            }
            if(game is TwoBoatsController two)
            {
                var route=Box(bottom,"potion-controls");boatLoad=Text(route,"","potion-power");
                var choices=Box(route,"potion-choices");
                largeBoat=Button(choices,"LARGE BOAT","large-boat",()=>two.SelectBoat(0),"potion-choice");
                smallBoat=Button(choices,"SMALL BOAT","small-boat",()=>two.SelectBoat(1),"potion-choice");
            }
            if(game is PopulationCrossingController shark&&shark.Session.SharkLantern!=null)
            {
                lanternCarry=Button(bottom,"LANTERN: LEAVE","lantern-carry",()=>{if(!game.Paused&&shark.Animation==FerryAnimation.Idle){shark.Session.SelectLantern(!shark.Session.SharkLantern.Carry);ClearFeedback();}},"potion-choice");
            }
            if(game is PopulationCrossingController fuelGame&&fuelGame.Session.Fuel!=null)
            {
                var choices=Box(Box(bottom,"potion-controls"),"potion-choices");fuelButtons=new Button[2];
                for(int i=0;i<2;i++){int index=i;fuelButtons[i]=Button(choices,"REFUEL F"+(i+1),"refuel-"+i,()=>fuelGame.Refuel(index),"potion-choice");}
                undo.tooltip="Undo the last crossing or refueling action";
            }
            if(game is PopulationCrossingController stormGame&&stormGame.Session.Storm!=null){stormStatus=Text(Box(bottom,"potion-controls"),"","potion-power");stormStatus.name="storm-status";}
            if(game is PopulationCrossingController guards&&guards.Session.Guards!=null){var panel=Box(bottom,"potion-controls");guardRecord=Text(panel,"","potion-power");guardRecord.name="guard-record";guardRecord.style.whiteSpace=WhiteSpace.Normal;guardRecord.style.maxWidth=760;var choices=Box(panel,"potion-choices");askGuard=Button(choices,"? ASK","ask-guard",OpenGuardQuestions,"potion-choice");leftLever=Button(choices,"LEFT LEVER","left-lever",()=>guards.Session.SelectLever(0),"potion-choice");rightLever=Button(choices,"RIGHT LEVER","right-lever",()=>guards.Session.SelectLever(1),"potion-choice");leftLever.style.minWidth=170;rightLever.style.minWidth=170;}
            credits=Text(bottom,"","credit-balance"); credits.name="credit-balance";
            cross=Button(bottom,"GO  >","crossing-action",game.PrimaryAction,"action-button");
            feedback=Text(safe,"","feedback-toast");
            overlay=Box(root,"tutorial-overlay"); overlay.style.display=DisplayStyle.None;
            overlay.RegisterCallback<PointerUpEvent>(evt=>{
                if(!game.Paused||terminal)return;
                if(rulesRequested||((helpRequested||questionRequested)&&evt.target==overlay)){evt.StopPropagation();game.SetPaused(false);Refresh();}
            },TrickleDown.TrickleDown);
            root.RegisterCallback<KeyDownEvent>(TrapFocus,TrickleDown.TrickleDown);
            openingRules=rulesRequested=true; game.SetPaused(true); Refresh();
        }
        public bool BlocksWorldPointer(Vector2 screen)
        {
            if(AdService.Instance.Busy||screen.y>Screen.height-AdService.Instance.BannerReservedPixels||game.Paused||terminal||root?.panel==null) return true;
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
            AdService.Instance.SetBanner(true);
            overlay.style.top=Length.Percent(Mathf.Max(100*(height-area.yMax)/Mathf.Max(1,height),100*AdService.Instance.BannerReservedPixels/Mathf.Max(1,Screen.height)));
            overlay.style.bottom=Length.Percent(100*area.yMin/Mathf.Max(1,height));
            safe.style.left=Length.Percent(100*area.xMin/Mathf.Max(1,width));
            safe.style.right=Length.Percent(100*(width-area.xMax)/Mathf.Max(1,width));
            safe.style.top=Length.Percent(Mathf.Max(100*(height-area.yMax)/Mathf.Max(1,height),100*AdService.Instance.BannerReservedPixels/Mathf.Max(1,Screen.height)));
            safe.style.bottom=Length.Percent(100*area.yMin/Mathf.Max(1,height));
            root.EnableInClassList("portrait-level",width/Mathf.Max(1,height)<1.2f);

            fill.style.width=Length.Percent(game.Progress*100);
            counter.text=game.DeliveredCount+" / "+game.PassengerCount+" "+game.CounterNoun+" ACROSS  ·  "+game.Crossings+" CROSSINGS";
            if(stormStatus!=null&&game is PopulationCrossingController stormGame){var storm=stormGame.Session.Storm;stormStatus.text=storm.Pending?"STORM: "+storm.PairNames+" RETURN TO START":storm.Used?"STORM PASSED - NO MORE RETURNS":"STORM AT 4 ACROSS - TWO WILL RETURN";}
            if(guardRecord!=null&&game is PopulationCrossingController guards){var state=guards.Session.Guards;guardRecord.text=state.Record;bool ready=guards.Animation==FerryAnimation.Idle&&game.Phase==PuzzlePhase.Ready&&!game.Paused;askGuard.text=state.Asked?"? ANSWER":"? ASK";askGuard.SetEnabled(ready);leftLever.SetEnabled(ready);rightLever.SetEnabled(ready);leftLever.EnableInClassList("drain-selected",state.Selected==0);rightLever.EnableInClassList("drain-selected",state.Selected==1);}
            feedback.style.display=Time.unscaledTime<feedbackUntil?DisplayStyle.Flex:DisplayStyle.None;
            if(Controller.ChallengeMode) counter.text+=" · GOAL "+Controller.MinimumCrossings;
            if(game is PopulationCrossingController family&&family.Puzzle.weightCapacityKg>0)counter.text+=" · "+family.Session.AboardWeightKg+" / "+family.Puzzle.weightCapacityKg+" KG";
            if(game is BridgeController bridge&&!bridge.Session.WeightMode)counter.text=bridge.Session.Remaining+" / "+bridge.Session.BatteryLimit+" MIN LEFT · NEXT "+bridge.Session.SelectedMinutes+" MIN · "+game.DeliveredCount+" / "+game.PassengerCount+" ACROSS"+(Controller.ChallengeMode?" · GOAL "+Controller.MinimumCrossings+" MIN":"");
            if(game is BridgeController bombBridge&&bombBridge.Session.TimeBomb)counter.text="FUSE "+bombBridge.Session.Remaining+" / 21 MIN | NEXT "+bombBridge.Session.SelectedMinutes+" MIN | "+game.DeliveredCount+" / 5 ACROSS";
            if(game is BridgeController weighted&&weighted.Session.WeightMode)counter.text=weighted.Session.SelectedWeight+" / "+weighted.Session.WeightCapacityKg+" KG | LANTERN: "+(weighted.Session.TorchBank==0?"LEFT":"RIGHT")+" | "+game.Crossings+" CROSSINGS";
            if(game is BridgeController dualBridge&&dualBridge.Session.Dual!=null)
            {
                var session=dualBridge.Session;var torches=session.Dual;
                counter.text=session.UsedMinutes+" MIN USED | NEXT "+session.SelectedMinutes+" MIN | "+game.DeliveredCount+" / 4 ACROSS";
                Button[] buttons={torchOne,torchTwo};
                for(int i=0;i<2;i++){buttons[i].text=(torches.Lit==i?"LIGHTING ":"LIGHT ")+"T"+(i+1)+" - "+torches.Life(i)+"m ("+(torches.Bank(i)==0?"L":"R")+")";buttons[i].SetEnabled(game.Phase==PuzzlePhase.Ready&&torches.Bank(i)==session.TorchBank&&torches.Life(i)>0);buttons[i].EnableInClassList("drain-selected",torches.Lit==i);}
                carrySpare.text=torches.CarryBoth?"SPARE: CARRYING":"SPARE: LEAVE";carrySpare.SetEnabled(game.Phase==PuzzlePhase.Ready&&torches.Bank(0)==session.TorchBank&&torches.Bank(1)==session.TorchBank);carrySpare.EnableInClassList("drain-selected",torches.CarryBoth);
            }
            if(game is PopulationCrossingController fuelGame&&fuelGame.Session.Fuel!=null)
            {
                var fuel=fuelGame.Session.Fuel;counter.text="TANK "+fuel.Liters+" / 6 L | "+game.Crossings+" TRIPS | "+game.DeliveredCount+" / 6 ACROSS";
                for(int i=0;i<2;i++){fuelButtons[i].text=fuel.Full(i)?"REFUEL F"+(i+1)+" (+3 L)":"F"+(i+1)+": EMPTY";fuelButtons[i].SetEnabled(!game.Paused&&fuelGame.Animation==FerryAnimation.Idle&&fuel.CanRefuel(fuelGame.Session,i));fuelButtons[i].tooltip="Right dock only. Bring the full can here; tank must have space for 3 liters.";}
            }
            if(game is PopulationCrossingController amnesia&&amnesia.Session.Amnesiacs!=null)counter.text="MISTAKES: "+amnesia.Session.Amnesiacs.Mistakes+"/2 | "+amnesia.Session.Amnesiacs.CandidateLabel+" | "+game.Crossings+" CROSSINGS";
            if(game is PopulationCrossingController magnetic&&magnetic.Session.Magnetic)counter.text="TRIP CREDITS: "+magnetic.Session.CreditsRemaining+"/7 | NEXT: "+(magnetic.Session.SelectedCreditCost==0?"--":magnetic.Session.SelectedCreditCost.ToString())+" | "+game.Crossings+" CROSSINGS";
            if(game is PopulationCrossingController tiered&&tiered.Session.Tiered!=null){var state=tiered.Session.Tiered;counter.text="MASTER: "+(2-state.MasterTrips)+"/2 | SOLO PERMIT: "+(state.PermitUsed?"USED":"READY")+" | ROWER: "+(state.Rower(tiered.Session.Aboard)??"NONE")+" | "+game.Crossings+" TRIPS";}
            if(game is PopulationCrossingController shifting&&shifting.Session.ShiftingRaft!=null){var state=shifting.Session.ShiftingRaft;counter.text="NEXT ACROSS: "+state.NextAcross+" | RETURN: 1 | LAST RETURN: "+(state.LastReturner??"NONE")+" | "+game.Crossings+" TRIPS";}
            if(game is PopulationCrossingController isotope&&isotope.Session.Isotope!=null){var state=isotope.Session.Isotope;counter.text="I1: "+state.First+"/2 | I2: "+state.Second+"/2 EXPOSURE | SCI ROWS: "+state.RowsLeft+"/2 | "+game.Crossings+" TRIPS";}
            if(game is PopulationCrossingController mission&&mission.Puzzle.maxTrips>0)counter.text=mission.Session.TripsRemaining+" / "+mission.Puzzle.maxTrips+" TRIPS LEFT · "+game.DeliveredCount+" / "+game.PassengerCount+" ACROSS";
            if(game is PopulationCrossingController potions&&potions.Session.Potion!=null)
            {
                var potion=potions.Session.Potion;
                potionPower.text="POWER "+potion.Total.ToString("0.###")+" / "+potion.Rule.requiredPower+" NEEDED - CHOOSE ONE TO HALVE";
                for(int i=0;i<drainButtons.Count;i++)
                {
                    string id=potions.Puzzle.potionRule.containerIds[i];var button=drainButtons[i];
                    button.text=(potion.Selected==id?"DRAIN ":"")+id+" "+(potion.Power(id)*100).ToString("0.##")+"%";
                    button.EnableInClassList("drain-selected",potion.Selected==id);
                    button.SetEnabled(potions.Session.IsAboard(id)&&potions.Animation==FerryAnimation.Idle&&game.Phase==PuzzlePhase.Ready);
                }
            }
            if(game is PopulationCrossingController ward&&ward.Puzzle.HasElementalWard)
            {
                string id=ward.Puzzle.elementalWard.totemId;
                counter.text+=" - TOTEM "+(ward.Session.IsAboard(id)?"ABOARD":ward.Session.BankOf(id)==RiverBank.Left?"LEFT WARD":"RIGHT WARD");
            }
            if(game is IslandController island)
            {
                islandRoute.text="AT "+island.Session.StopName(island.Session.Boat).ToUpperInvariant()+" - "+(island.Session.Destination<0?"CHOOSE DESTINATION":"TO "+island.Session.StopName(island.Session.Destination).ToUpperInvariant());
                islandLeft.parent.style.display=(island.Session.Relay||island.Session.Boat==1)?DisplayStyle.Flex:DisplayStyle.None;
                islandLeft.text=island.Session.Boat>0?island.Session.StopName(island.Session.Boat-1).ToUpperInvariant():"START";
                islandRight.text=island.Session.Boat<island.Session.End?island.Session.StopName(island.Session.Boat+1).ToUpperInvariant():"END";
                islandLeft.SetEnabled(island.Animation==FerryAnimation.Idle&&island.Session.Boat>0);islandRight.SetEnabled(island.Animation==FerryAnimation.Idle&&island.Session.Boat<island.Session.End);
                if(rowA!=null){rowA.text="ROW A: "+island.Session.ChargesA;rowB.text="ROW B: "+island.Session.ChargesB;rowA.SetEnabled(island.Animation==FerryAnimation.Idle&&island.SeatIndex(0)>=0&&island.Session.ChargesA>0);rowB.SetEnabled(island.Animation==FerryAnimation.Idle&&island.SeatIndex(1)>=0&&island.Session.ChargesB>0);rowA.EnableInClassList("drain-selected",island.Session.Rower==0);rowB.EnableInClassList("drain-selected",island.Session.Rower==1);}
                islandLeft.EnableInClassList("drain-selected",island.Session.Destination==island.Session.Boat-1);islandRight.EnableInClassList("drain-selected",island.Session.Destination==island.Session.Boat+1);
            }
            if(game is TwoBoatsController two)
            {
                var session=two.Session;Button[] choices={largeBoat,smallBoat};
                for(int i=0;i<2;i++){choices[i].text=(i==0?"LARGE":"SMALL")+" - "+(session.BoatLocation(i)==0?"LEFT":"RIGHT");choices[i].EnableInClassList("drain-selected",session.Selected==i);choices[i].SetEnabled(two.Animation==FerryAnimation.Idle&&game.Phase==PuzzlePhase.Ready);}
                boatLoad.text=(session.Selected==0?"LARGE":"SMALL")+": "+session.Aboard.Count+"/"+two.Puzzle.capacities[session.Selected]+" PEOPLE | "+session.Weight+"/"+two.Puzzle.weightLimits[session.Selected]+" KG";
                counter.text=game.DeliveredCount+"/4 PEOPLE | "+session.BoatsDelivered+"/2 BOATS | "+game.Crossings+" TRIPS";
            }
            if(game is PopulationCrossingController shark&&shark.Session.SharkLantern!=null)
            {
                var light=shark.Session.SharkLantern;counter.text="LANTERN: "+light.Charges+"/4 | "+(light.Bank==RiverBank.Left?"LEFT":"RIGHT")+" | "+game.Crossings+" CROSSINGS";
                lanternCarry.text=light.Carry?"LANTERN: CARRYING":"LANTERN: LEAVE";lanternCarry.EnableInClassList("drain-selected",light.Carry);lanternCarry.SetEnabled(shark.Animation==FerryAnimation.Idle&&game.Phase==PuzzlePhase.Ready&&light.Bank==shark.Session.BoatBank);
            }
            cross.SetEnabled(game.CanGo); cross.text="GO  >";
            credits.text=AdService.Instance.Credits+" CREDITS / HINT / UNDO";
            bannerBackdrop.style.height=Length.Percent(100*AdService.Instance.BannerReservedPixels/Mathf.Max(1,Screen.height));
            undo.SetEnabled(game.CanUndo);undo.tooltip=AdService.Instance.Credits>0?"Use 1 credit to undo":"Watch an ad for 3 hint / undo credits";
            if(game.Phase!=lastPhase)
            {
                lastPhase=game.Phase;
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
            var scroll=new ScrollView(ScrollViewMode.Vertical);scroll.AddToClassList("modal-scroll");overlay.Add(scroll);
            card=Box(scroll,"result-card"); card.name=name;
            Text(card,heading,"result-title");
        }
        private void FocusFirst() => card.schedule.Execute(()=>card.Q<Button>()?.Focus());
        private void ShowFailure()
        {
            terminal=true; BeginOverlay("puzzle-failed",game is PopulationCrossingController guardFailure&&guardFailure.Session.Guards!=null?"THE BOAT SANK":game is PopulationCrossingController amnesia&&amnesia.Session.Amnesiacs!=null?"THIRD DRIFT":game is PopulationCrossingController magnetic&&magnetic.Session.Magnetic?"TRIP CREDITS EXHAUSTED":game is PopulationCrossingController potion&&potion.Session.Potion!=null?"POTION POWER LOST":game is BridgeController bomb&&bomb.Session.TimeBomb?"THE BOMB DETONATED":game is BridgeController?"THE TORCH RAN OUT":game is PopulationCrossingController timed&&timed.Session.TimerExpired?(string.IsNullOrEmpty(timed.Puzzle.tripLimitFailure)?"SELF-DESTRUCT · MISSION FAILED":"CROSSING LIMIT REACHED"):"A BANK WAS LEFT UNSAFE");
            Text(card,"!","failure-mark");
            Text(card,game.FailureReason,"result-copy");
            Text(card,game.FailureAdvice,"result-copy");
            Button(card,"UNDO LAST CROSSING","failure-undo",RequestUndo,"action-button");
            Button(card,"START AGAIN","failure-restart",game.Restart,"secondary-button");
            Button(card,"BACK TO THE RIVERBANK","failure-home",game.GoToMenu,"secondary-button"); FocusFirst();
        }
        private void ShowComplete()
        {
            terminal=true; BeginOverlay("puzzle-complete",game.Definition.displayTitle+" · COMPLETE");
            var stars=Text(card,"","reward-star");stars.name="completion-stars"; Text(card,"EVERYONE IS SAFE!","result-heading");
            Text(card,game.CompletionCopy,"result-copy");
            int minimum=Controller.MinimumCrossings;
            int score=game is BridgeController bridge&&!bridge.Session.WeightMode?bridge.Session.UsedMinutes:game.Crossings;string unit=TimedBridge?"MINUTES":"CROSSINGS";
            int earned=CrossingRecords.Stars(score,minimum);stars.text=CrossingRecords.StarText(earned);stars.tooltip=earned+" out of 3 stars";
            Text(card,score+" "+unit,"result-stat");
            if(Controller.ChallengeMode) Text(card,score<=minimum?"OPTIMAL CHALLENGE COMPLETE!":"GOAL: "+minimum+" "+unit+" · TRY ANOTHER ROUTE","result-copy");
            var actions=Box(card,"completion-actions");
            if(game.HasNextLevel) Button(actions,"NEXT LEVEL  >","next-level",game.GoToNextLevel,"action-button");
            Button(actions,"PLAY AGAIN","replay-level",Controller.ReplayNormally,"secondary-button");
            if(minimum>0) Button(actions,"TRY OPTIMAL ROUTE","challenge-level",Controller.StartChallenge,"secondary-button");
            Button(actions,"HOME","completion-home",game.GoToMenu,"secondary-button");
            FocusFirst();
            var resultCard=card;resultCard.SetEnabled(false);
            resultCard.schedule.Execute(()=>{
                if(this==null||card!=resultCard||game.Phase!=PuzzlePhase.Completed)return;
                AdService.Instance.ShowCompletion(game.Definition.levelNumber,()=>{if(this!=null&&card==resultCard){resultCard.SetEnabled(true);FocusFirst();}});
            }).StartingIn(900);
        }
        private void ShowPause()
        {
            BeginOverlay("puzzle-paused",helpRequested?"HOW TO CROSS":rulesRequested?game.Definition.displayTitle+" · RULES":"TAKE A BREATHER");
            if(rulesRequested)
            {
                card.AddToClassList("rules-card");
                Text(card,game.Definition.objective,"result-copy");
                Text(card,game.CapacityCopy,"result-stat");
                foreach(var line in game.RuleCopy) Text(card,line,"result-copy");
                if(openingRules) Text(card,game is BridgeController bomb&&bomb.Session.TimeBomb?"Select travelers or Engineer + Bomb, then press GO. Planning uses no fuse time.":TimedBridge?"Tap one or two people to select, then press GO. Planning does not use battery.":game is BridgeController?"Select travelers, then press GO to carry the lantern across.":"Tap passengers to board, then press GO.","result-copy");
            }
            else if(helpRequested)
            {
                card.AddToClassList("hint-card");
                var advice=CrossingHints.For(game);
                var hint=Text(card,string.IsNullOrEmpty(advice.move)?advice.nudge:advice.move,"result-copy");hint.name="crossing-suggestion";
                Button(card,"OK","resume-level",()=>game.SetPaused(false),"action-button");FocusFirst();return;
            }
            else
            {
                Text(card,"Your crossing is paused.","result-copy");
                if(PlayerPrefs.GetInt(game.Definition.CompletionKey,0)==1&&Controller.MinimumCrossings>0)
                    Button(card,"TRY THE "+Controller.MinimumCrossings+(TimedBridge?"-MINUTE":"-CROSSING")+" CHALLENGE","challenge-level",Controller.StartChallenge,"secondary-button");
            }
            Button(card,openingRules?"START CROSSING  ›":"KEEP GOING  ›","resume-level",()=>game.SetPaused(false),"action-button");
            if(!rulesRequested&&!openingRules) Button(card,"START AGAIN","pause-restart",game.Restart,"secondary-button");
            if(!rulesRequested) Button(card,"BACK TO THE RIVERBANK","pause-home",game.GoToMenu,"secondary-button"); FocusFirst();
        }
        private void OpenGuardQuestions()
        {
            if(!(game is PopulationCrossingController g)||g.Animation!=FerryAnimation.Idle||game.Phase!=PuzzlePhase.Ready)return;
            questionRequested=true;rulesRequested=helpRequested=openingRules=false;game.SetPaused(true);lastPaused=true;ShowGuardQuestions();
        }
        private void ShowGuardQuestions()
        {
            var g=(PopulationCrossingController)game;var state=g.Session.Guards;
            BeginOverlay("guard-questions",state.Asked?"THE GUARD'S ANSWER":"ONE QUESTION ONLY");
            if(state.Asked)Text(card,state.Record,"result-copy");
            else{
                Text(card,"Choose a guard, then tap a question to use your only question. The guard must be ashore on your bank.","result-copy");
                var row=Box(card,"potion-choices");
                bool Available(string id)=>g.Session.BankOf(id)==g.Session.BoatBank&&!g.Session.IsAboard(id);
                if(!Available(chosenGuard))chosenGuard=Available("A")?"A":"B";
                foreach(string id in new[]{"A","B"}){string guard=id;var b=Button(row,"GUARD "+id,"question-guard-"+id,()=>{chosenGuard=guard;ShowGuardQuestions();},"potion-choice");b.SetEnabled(Available(id));b.EnableInClassList("drain-selected",chosenGuard==id);}
                for(int i=0;i<LyingGuardsState.Questions.Length;i++){int question=i;var b=Button(card,LyingGuardsState.Questions[i],"guard-question-"+i,()=>{if(g.Session.AskGuard(chosenGuard,question))ShowGuardQuestions();},"secondary-button");b.style.whiteSpace=WhiteSpace.Normal;b.SetEnabled(Available(chosenGuard));}
            }
            Button(card,"OK","close-questions",()=>{game.SetPaused(false);Refresh();},"action-button");FocusFirst();
        }
        private void RequestHint()
        {
            if(AdService.Instance.Busy)return;
            if(game.Phase!=PuzzlePhase.Ready){ShowFeedback("Finish this crossing before requesting a hint.");return;}
            if(hintCrossings==game.Crossings){helpRequested=true;game.SetPaused(true);lastPaused=true;ShowPause();return;}
            if(AdService.Instance.Credits>0){RevealPaidHint();return;}
            OfferReward(RewardPlacement.Hint);
        }
        private void RevealPaidHint()
        {
            if(!AdService.Instance.TrySpendCredit())return;
            hintCrossings=game.Crossings;helpRequested=true;rulesRequested=openingRules=false;
            game.SetPaused(true);lastPaused=game.Paused;ShowPause();
        }
        private void RequestUndo()
        {
            if(AdService.Instance.Busy)return;
            if(AdService.Instance.Credits>0){PerformPaidUndo();return;}
            OfferReward(RewardPlacement.Undo);
        }
        private void PerformPaidUndo()
        {
            game.SetPaused(false);int before=game.Crossings;game.Undo();
            if(game.Crossings<before)AdService.Instance.TrySpendCredit();
            Refresh();
        }
        private void OfferReward(RewardPlacement placement)
        {
            bool failed=game.Phase==PuzzlePhase.Failed;
            game.SetPaused(true);lastPaused=game.Paused;rulesRequested=helpRequested=openingRules=false;
            BeginOverlay("reward-offer","GET 3 CREDITS");
            var message=Text(card,"Watch one ad for 3 credits. Use each credit for a hint or an undo. Unused credits carry over.","result-copy");
            var watch=Button(card,"WATCH AD +3 CREDITS","watch-reward",null,"action-button");
            watch.clicked+=()=>{
                var offer=card;offer.SetEnabled(false);
                bool started=AdService.Instance.ShowReward(placement,earned=>{
                    if(this==null)return;
                    offer.SetEnabled(true);
                    if(!earned){message.text="The ad ended without a reward. You can try again or keep playing.";return;}
                    if(placement==RewardPlacement.Hint){RevealPaidHint();}
                    else{if(failed)terminal=false;PerformPaidUndo();}
                });
                if(!started){offer.SetEnabled(true);message.text="No ad is available right now. Please try again later, or keep playing.";}
            };
            Button(card,"NOT NOW","cancel-reward",()=>{if(failed)ShowFailure();else{game.SetPaused(false);Refresh();}},"secondary-button");FocusFirst();
        }
        private void CloseOverlay()
        {
            overlay.style.display=DisplayStyle.None; overlay.Clear(); safe.SetEnabled(true); questionRequested=openingRules=rulesRequested=helpRequested=false; cross.Focus();
        }
        public void ResetPanels()
        {
            hintCrossings=-1;terminal=lastPaused=rulesRequested=helpRequested=false; lastPhase=(PuzzlePhase)(-1);
            if(overlay!=null) CloseOverlay();
        }
        private void TrapFocus(KeyDownEvent evt)
        {
            if(overlay.style.display==DisplayStyle.None||evt.keyCode!=KeyCode.Tab) return;
            var buttons=card.Query<Button>().ToList(); int index=buttons.IndexOf(root.focusController.focusedElement as Button);
            buttons[(index+(evt.shiftKey?-1:1)+buttons.Count)%buttons.Count].Focus();
            root.focusController.IgnoreEvent(evt); evt.StopPropagation();
        }
        private static Button IconButton(VisualElement parent,string icon,string name,string label,Action action)
        {
            var button=Button(parent,"",name,action,"utility-button"); button.AddToClassList("symbol-button"); button.tooltip=label;
            var drawing=new MenuIcon(icon); drawing.style.width=26; drawing.style.height=26; drawing.pickingMode=PickingMode.Ignore; button.Add(drawing);
            var caption=new Label(label.ToUpperInvariant()){pickingMode=PickingMode.Ignore};button.Add(caption);return button;
        }
        private static VisualElement Box(VisualElement parent,string style) { var item=new VisualElement(); item.AddToClassList(style); parent.Add(item); return item; }
        private static Label Text(VisualElement parent,string text,string style) { var item=new Label(text){pickingMode=PickingMode.Ignore}; item.AddToClassList(style); parent.Add(item); return item; }
        private static Button Button(VisualElement parent,string text,string name,Action callback,string style)
        { var button=new Button(callback){text=text,name=name}; button.AddToClassList(style); parent.Add(button); return button; }
        private void OnDisable() { root?.UnregisterCallback<KeyDownEvent>(TrapFocus,TrickleDown.TrickleDown); }
    }
}

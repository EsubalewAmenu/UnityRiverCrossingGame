using UnityEngine;
namespace RiverCrossing.Levels
{
    public sealed class BridgeController:CrossingLevelController,IPuzzleLevel
    {
        public PuzzleHud hud;public FerryPerson[] people;public Transform torch;public Light torchLight;public Transform bridgeDeck;public Transform secondTorch;
        public BridgeSession Session {get;private set;}
        protected override void Awake(){Session=((BridgeDefinition)definition).CreateSession();from=new Vector3[people.Length];to=new Vector3[people.Length];base.Awake();}
        private Vector3[] from,to;private bool staging;private int carrier;private float duration;
        public CrossingLevelDefinition Definition=>definition;public PuzzlePhase Phase=>Session.Phase;public int DeliveredCount=>BridgeSession.Count(Session.RightMask);public int PassengerCount=>people.Length;public int Crossings=>Session.Crossings;
        public bool CanGo=>Session.CanGo&&!staging&&!Paused;public bool CanUndo=>Session.CanUndo&&!staging&&!Paused;
        public string CounterNoun=>"PEOPLE";public string FailureReason=>"The torch battery ran out before everyone reached the far bank.";
        public string FailureAdvice=>"Undo to recover the battery time, then plan who brings the torch back.";
        public string CompletionCopy=>Session.WeightMode?"All five travelers and the lantern are safely across.":Session.Dual!=null?"Everyone and both torches reached the far bank.\nTime: "+Session.UsedMinutes+" minutes.":"All "+PassengerCount+" people crossed the bridge.\n"+Session.Remaining+" minutes of battery remaining.";
        public string CapacityCopy=>Session.WeightMode?"BRIDGE: 2 PEOPLE AND "+Session.WeightCapacityKg+" KG":Session.Dual!=null?"BRIDGE: 2 PEOPLE | TORCHES: 12 + 19 MIN":"BRIDGE: 2 PEOPLE · BATTERY: "+Session.BatteryLimit+" MINUTES";
        public string[] RuleCopy=>Session.WeightMode?new[]{"Knight 85 kg | Sorceress 55 kg | Rogue 70 kg | Dwarf 120 kg | Elf 50 kg.","Carry the lantern on every crossing and return. Anyone can carry it; it weighs nothing.","No timer. Bring everyone across in as few trips as possible."}:Session.Dual!=null?new[]{TimeCopy(),"The 12-minute torch starts left; the 19-minute torch starts right.","Carry a lit torch on every trip. Only that torch loses power; a pair takes the slower person's time.","Bring everyone AND both torches to the right bank. A torch may reach zero on arrival. Carrying an unlit spare uses no seat."}:new[]{TimeCopy(),"One or two people cross with the torch. A pair takes the slower person's time.","The torch must return with someone. Get everyone across within "+Session.BatteryLimit+" minutes."};
        private string TimeCopy(){var labels=new string[Session.Ids.Length];for(int i=0;i<labels.Length;i++)labels[i]=Session.Ids[i]+": "+Session.Times[i]+" min";return string.Join(" · ",labels);}
        public string[] HelpCopy=>Session.WeightMode?new[]{"Select one or two travelers on the lantern bank, then press GO. The weight counter shows their combined load.","The Dwarf must cross alone. Plan who brings the lantern back. Undo restores the last crossing."}:Session.Dual!=null?new[]{"Select one or two people, then choose which torch to light. A torch must be on your bank and have enough power for the whole crossing.","When both torches are on your bank, you can carry the other one unlit. Press GO to cross. Planning uses no power; Undo restores both torches."}:new[]{"Tap one or two people on the torch's bank to select them. Tap again to deselect.","Press GO to walk across. One of the selected people carries the torch. Return trips use the same rules.","Battery time is charged only for crossings, not planning or animation time. Undo restores the last crossing and its battery time."};
        protected override ICrossingHud Hud=>hud;protected override bool IsFinished=>Phase==PuzzlePhase.Completed||Phase==PuzzlePhase.Failed;
        protected override bool IsRowing=>false;protected override bool IsWalking=>staging||Phase==PuzzlePhase.Travelling;protected override bool IsSeated=>false;protected override bool IsCelebrating=>Phase==PuzzlePhase.Completed;
        protected override void BindHud()=>hud.Bind(this);
        protected override void HandleHit(Collider hit){var person=hit.GetComponentInParent<FerryPerson>();if(person!=null)TapPerson(System.Array.IndexOf(people,person));}
        public void TapPerson(int i)
        {
            if(Paused||leaving||staging||Phase!=PuzzlePhase.Ready)return;
            if(!Session.Toggle(i)){hud.ShowFeedback(i>=0&&i<people.Length&&Session.BankOf(i)!=Session.TorchBank?Session.WeightMode?"The lantern is on the other bank.":"The torch is on the other bank.":Session.WeightMode?"Maximum two people and 140 kg. Unselect someone first.":"Only two people can cross together.");return;}
            hud.ClearFeedback();elapsed=0;staging=true;int slot=0;
            for(int j=0;j<people.Length;j++){from[j]=people[j].transform.position;to[j]=Session.Selected(j)?new Vector3(Session.TorchBank==0?-6.6f:6.6f,.82f,slot++==0?-.62f:.62f):people[j].Slot((RiverBank)Session.BankOf(j));}
        }
        public override void PrimaryAction()
        {
            if(!CanGo||leaving||!Session.Begin())return;
            staging=false;elapsed=0;duration=Session.WeightMode?3.5f:1.3f+Session.TripMinutes*.55f;carrier=-1;int slot=0;
            for(int i=0;i<people.Length;i++)if(Session.Selected(i))
            {
                if(carrier<0)carrier=i;from[i]=people[i].transform.position;to[i]=new Vector3(Session.TorchBank==0?6.6f:-6.6f,.82f,slot++==0?-.62f:.62f);
                people[i].transform.rotation=Quaternion.Euler(0,Session.TorchBank==0?90:-90,0);
            }
        }
        protected override void Advance(float deltaTime)
        {
            if(staging)
            {
                float t=Mathf.Clamp01(elapsed/.7f);for(int i=0;i<people.Length;i++)people[i].transform.position=Vector3.Lerp(from[i],to[i],Mathf.SmoothStep(0,1,t));if(t>=1)staging=false;
            }
            else if(Phase==PuzzlePhase.Travelling)
            {
                float t=Mathf.Clamp01(elapsed/duration);float allowed=Session.WeightMode?1:Mathf.Min(1,Session.Remaining/(float)Session.TripMinutes);
                for(int i=0;i<people.Length;i++)if(Session.Selected(i))people[i].transform.position=Vector3.Lerp(from[i],to[i],t*allowed);
                if(t>=1){Session.Finish();if(Phase!=PuzzlePhase.Failed)PlaceAll();if(Phase==PuzzlePhase.Completed)CompleteLevel();}
            }
            Progress=DeliveredCount/(float)PassengerCount;
        }
        protected override void AnimateActors()
        {
            for(int i=0;i<people.Length;i++){people[i].Character.Pose(false,staging||(Phase==PuzzlePhase.Travelling&&Session.Selected(i)),IsCelebrating,animationClock,ReducedMotion);people[i].FaceBadge(levelCamera);}
            if(Phase==PuzzlePhase.Travelling){var hand=people[carrier].Character.rightArm.Find("Hand");torch.position=hand.position+Vector3.up*.07f;torch.rotation=Quaternion.identity;}
            else if(Phase!=PuzzlePhase.Failed){torch.position=new Vector3(Session.TorchBank==0?-6.8f:6.8f,1.25f,-1.45f);torch.rotation=Quaternion.identity;}
            if(Session.Dual!=null){PoseTorch(torch,0);PoseTorch(secondTorch,1);}
            if(Session.Dual==null&&torchLight!=null)torchLight.intensity=Phase==PuzzlePhase.Failed?0:4;
        }
        private void PoseTorch(Transform model,int index)
        {
            if(model==null)return;var state=Session.Dual;
            bool carried=Phase==PuzzlePhase.Travelling&&(state.Lit==index||state.CarryBoth);
            model.position=carried?people[carrier].Character.rightArm.Find("Hand").position+new Vector3(index==state.Lit?0:.25f,.07f,0):new Vector3(state.Bank(index)==0?-6.8f:6.8f,1.25f,-1.45f-index*.75f);
            model.rotation=Quaternion.identity;
            var light=model.GetComponentInChildren<Light>();if(light!=null)light.intensity=carried&&index==state.Lit?4:0;
            var label=model.GetComponentInChildren<TextMesh>();if(label!=null){label.text="T"+(index+1)+"  "+state.Life(index)+" min";label.transform.rotation=levelCamera.transform.rotation;}
        }
        private void PlaceAll(){for(int i=0;i<people.Length;i++){people[i].Place((RiverBank)Session.BankOf(i));people[i].FaceBadge(levelCamera);}}
        public override void Restart(){Session.Reset();staging=false;base.Restart();PlaceAll();AnimateActors();}
        public void Undo(){if(!CanUndo||!Session.Undo())return;staging=false;elapsed=0;PlaceAll();AnimateActors();Progress=DeliveredCount/(float)PassengerCount;hud.ResetPanels();}
        public CrossingHints.Advice Hint()
        {
            if(Phase!=PuzzlePhase.Ready)return new CrossingHints.Advice{nudge="Finish the current crossing or undo after the battery runs out.",move="Resume or use Undo."};
            if(Session.WeightMode)
            {
                var route=BridgeSession.Plan(Session.RightMask,Session.TorchBank,Session.Times,Session.Weights,Session.WeightCapacityKg);
                if(route.crew==0)return new CrossingHints.Advice{move="Undo or restart to recover a route.",nudge="No safe continuation is available."};
                var names=new System.Collections.Generic.List<string>();for(int i=0;i<people.Length;i++)if((route.crew&(1<<i))!=0)names.Add(Session.Ids[i]);
                return new CrossingHints.Advice{remaining=route.minutes,crew=names.ToArray(),nudge="The Dwarf crosses alone. Keep someone available to return the lantern.",move="Select "+string.Join(" + ",names)+" only ("+BridgeSession.Weight(route.crew,Session.Weights)+" kg), then GO to the "+(Session.TorchBank==0?"right":"left")+" bank. Shortest remaining route: "+route.minutes+" crossings."};
            }
            if(Session.Dual!=null)
            {
                var route=Session.Dual.Plan(Session.RightMask,Session.TorchBank,Session.Times);
                if(route.crew==0)return new CrossingHints.Advice{nudge="No complete route fits the remaining batteries.",move="Undo a crossing to recover torch power, or restart."};
                var names=new System.Collections.Generic.List<string>();for(int i=0;i<people.Length;i++)if((route.crew&(1<<i))!=0)names.Add(Session.Ids[i]);
                return new CrossingHints.Advice{remaining=route.minutes,crew=names.ToArray(),nudge="Keep enough power on the correct bank for each return trip.",move="Select "+string.Join(" + ",names)+", light T"+(route.lit+1)+(route.both?", and carry the other torch unlit":", leaving the other torch behind")+". Press GO to the "+(Session.TorchBank==0?"right":"left")+" bank. Fastest remaining route: "+route.minutes+" minutes."};
            }
            var plan=BridgeSession.Plan(Session.RightMask,Session.TorchBank,Session.Times);
            if(plan.minutes>Session.Remaining)return new CrossingHints.Advice{nudge="This route needs more battery time than remains. Undo a crossing to try a different plan.",move="Undo the last crossing. Look for a way to send the two slowest people together."};
            var ids=new System.Collections.Generic.List<string>();for(int i=0;i<people.Length;i++)if((plan.crew&(1<<i))!=0)ids.Add(Session.Ids[i]);
            return new CrossingHints.Advice{remaining=plan.minutes,crew=ids.ToArray(),nudge="Try sending the two slowest people together, and use the faster people for torch returns.",move="Select "+string.Join(" + ",ids)+" only and press GO. This crossing takes "+BridgeSession.Cost(plan.crew,Session.Times)+" minutes; the fastest remaining route uses "+plan.minutes+" minutes."};
        }
    }
}


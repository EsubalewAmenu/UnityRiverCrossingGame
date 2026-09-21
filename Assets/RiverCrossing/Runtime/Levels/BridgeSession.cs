using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class BridgeSession
    {
        public readonly string[] Ids; public readonly int[] Times;
        public int BatteryLimit {get;}
        public BridgeSession(int[] times=null,int battery=17,bool dualTorches=false,int[] weights=null,int weightCapacityKg=0,string[] names=null,bool timeBomb=false){TimeBomb=timeBomb;if(timeBomb&&(dualTorches||weightCapacityKg>0||times==null||times.Length!=5||times[4]!=0))throw new ArgumentException("Invalid time bomb configuration.");Times=(int[])(times??new[]{1,2,5,8}).Clone();if(Times.Length<1||Times.Length>12||battery<1)throw new ArgumentException("Invalid bridge configuration.");Ids=new string[Times.Length];for(int i=0;i<Times.Length;i++){if(Times[i]<1&&!(TimeBomb&&i==BombIndex&&Times[i]==0))throw new ArgumentException("Crossing times must be positive.");Ids[i]=((char)('A'+i)).ToString();}BatteryLimit=battery;WeightCapacityKg=weightCapacityKg;Weights=weights==null?null:(int[])weights.Clone();if(WeightMode){if(dualTorches||Weights==null||Weights.Length!=Times.Length)throw new ArgumentException("Invalid weighted bridge configuration.");foreach(int weight in Weights)if(weight<=0)throw new ArgumentException("Weights must be positive.");if(names!=null&&names.Length==Ids.Length)Array.Copy(names,Ids,Ids.Length);}if(names!=null&&names.Length==Ids.Length)Array.Copy(names,Ids,Ids.Length);if(dualTorches)Dual=new DualTorchState();}
        public const int BombIndex=4, EngineerIndex=1;
        public bool TimeBomb {get;}
        public static bool ValidBombCrew(int crew)=> (crew&(1<<BombIndex))==0||(crew&(1<<EngineerIndex))!=0;
        public readonly int[] Weights;
        public int WeightCapacityKg {get;}
        public bool WeightMode=>WeightCapacityKg>0;
        public int SelectedWeight=>Weight(SelectedMask,Weights);
        public static int Weight(int mask,int[] weights){int total=0;if(weights!=null)for(int i=0;i<weights.Length;i++)if((mask&(1<<i))!=0)total+=weights[i];return total;}
        public DualTorchState Dual {get;private set;}
        private readonly Stack<DualTorchState> torchHistory=new Stack<DualTorchState>();
        public bool SelectTorch(int index)=>Phase==PuzzlePhase.Ready&&Dual!=null&&Dual.Select(index,TorchBank);
        public void ToggleCarryBoth(){if(Phase==PuzzlePhase.Ready)Dual?.ToggleCarry(TorchBank);}
        private int AllMask=>(1<<Times.Length)-1;
        public const int Battery=17;
        public int RightMask {get;private set;} public int TorchBank {get;private set;} public int UsedMinutes {get;private set;} public int Crossings {get;private set;}
        public int SelectedMask {get;private set;} public int TripMinutes {get;private set;}
        public PuzzlePhase Phase {get;private set;}
        private readonly Stack<(int mask,int bank,int minutes,int trips)> history=new Stack<(int,int,int,int)>();
        public int Remaining=>Dual!=null?Dual.Life(Dual.Lit):Math.Max(0,BatteryLimit-UsedMinutes);
        public int SelectedMinutes=>Cost(SelectedMask,Times);
        public bool CanGo=>Phase==PuzzlePhase.Ready&&SelectedMask!=0&&(!TimeBomb||ValidBombCrew(SelectedMask))&&(!WeightMode||SelectedWeight<=WeightCapacityKg)&&(Dual==null||(Dual.Bank(Dual.Lit)==TorchBank&&Remaining>=SelectedMinutes));
        public bool CanUndo=>history.Count>0&&(Phase==PuzzlePhase.Ready||Phase==PuzzlePhase.Failed);
        public int BankOf(int i)=>(RightMask>>i)&1;
        public bool Selected(int i)=>(SelectedMask&(1<<i))!=0;
        public bool Toggle(int i)
        {
            if(Phase!=PuzzlePhase.Ready||i<0||i>=Times.Length||BankOf(i)!=TorchBank)return false;
            if(Selected(i)){SelectedMask^=1<<i;return true;}
            if(Count(SelectedMask)>=2||(WeightMode&&SelectedWeight+Weights[i]>WeightCapacityKg))return false;SelectedMask|=1<<i;return true;
        }
        public bool Begin()
        {
            if(!CanGo)return false;history.Push((RightMask,TorchBank,UsedMinutes,Crossings));if(Dual!=null)torchHistory.Push(Dual.Copy());TripMinutes=SelectedMinutes;Phase=PuzzlePhase.Travelling;return true;
        }
        public bool Finish()
        {
            if(Phase!=PuzzlePhase.Travelling)return false;
            UsedMinutes+=TripMinutes;Crossings++;
            if(Dual!=null){Dual.Arrive(1-TorchBank,TripMinutes);RightMask^=SelectedMask;TorchBank=1-TorchBank;SelectedMask=0;Phase=RightMask==AllMask&&Dual.Locations==3?PuzzlePhase.Completed:Dual.First+Dual.Second==0?PuzzlePhase.Failed:PuzzlePhase.Ready;return true;}
            if(WeightMode){RightMask^=SelectedMask;TorchBank=1-TorchBank;SelectedMask=0;Phase=RightMask==AllMask?PuzzlePhase.Completed:PuzzlePhase.Ready;return true;}
            if(UsedMinutes>BatteryLimit){Phase=PuzzlePhase.Failed;SelectedMask=0;return true;}
            RightMask^=SelectedMask;TorchBank=1-TorchBank;SelectedMask=0;
            Phase=RightMask==AllMask?PuzzlePhase.Completed:UsedMinutes==BatteryLimit?PuzzlePhase.Failed:PuzzlePhase.Ready;return true;
        }
        public bool Undo(){if(!CanUndo)return false;var s=history.Pop();if(Dual!=null)Dual=torchHistory.Pop();RightMask=s.mask;TorchBank=s.bank;UsedMinutes=s.minutes;Crossings=s.trips;SelectedMask=TripMinutes=0;Phase=PuzzlePhase.Ready;return true;}
        public void Reset(){if(Dual!=null)Dual=new DualTorchState();torchHistory.Clear();RightMask=TorchBank=UsedMinutes=Crossings=SelectedMask=TripMinutes=0;Phase=PuzzlePhase.Ready;history.Clear();}
        public static int Count(int mask){int n=0;for(;mask!=0;mask>>=1)n+=mask&1;return n;}
        public static int Cost(int mask,int[] times=null){int max=0;int[] t=times??new[]{1,2,5,8};for(int i=0;i<t.Length;i++)if((mask&(1<<i))!=0)max=Math.Max(max,t[i]);return max;}
        // Dijkstra over bank arrangements and torch locations. Returns time, then first crew.
        public static (int minutes,int crew) Plan(int mask,int bank,int[] times=null,int[] weights=null,int weightCapacityKg=0,bool timeBomb=false)
        {
            times=times??new[]{1,2,5,8};int states=1<<times.Length,all=states-1,total=states*2;
            var distance=new int[total];var first=new int[total];var visited=new bool[total];for(int i=0;i<total;i++)distance[i]=10000;
            distance[mask+states*bank]=0;
            for(int iteration=0;iteration<total;iteration++)
            {
                int node=-1;for(int i=0;i<total;i++)if(!visited[i]&&(node<0||distance[i]<distance[node]))node=i;
                if(node<0||distance[node]==10000)break;if(node==total-1)return(distance[node],first[node]);visited[node]=true;
                int right=node%states,side=node/states,shore=side==1?right:all^right;
                for(int crew=1;crew<states;crew++)if((crew&shore)==crew&&Count(crew)<=2&&(!timeBomb||ValidBombCrew(crew))&&(weightCapacityKg<=0||Weight(crew,weights)<=weightCapacityKg))
                {
                    int next=(right^crew)+states*(1-side),cost=distance[node]+(weightCapacityKg>0?1:Cost(crew,times));
                    if(cost<distance[next]){distance[next]=cost;first[next]=first[node]==0?crew:first[node];}
                }
            }
            return(10000,0);
        }
    }


}


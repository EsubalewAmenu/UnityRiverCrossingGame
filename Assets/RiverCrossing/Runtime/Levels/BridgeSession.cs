using System;
using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class BridgeSession
    {
        public readonly string[] Ids={"A","B","C","D"}; public readonly int[] Times={1,2,5,8};
        public const int Battery=17;
        public int RightMask {get;private set;} public int TorchBank {get;private set;} public int UsedMinutes {get;private set;} public int Crossings {get;private set;}
        public int SelectedMask {get;private set;} public int TripMinutes {get;private set;}
        public PuzzlePhase Phase {get;private set;}
        private readonly Stack<(int mask,int bank,int minutes,int trips)> history=new Stack<(int,int,int,int)>();
        public int Remaining=>Math.Max(0,Battery-UsedMinutes);
        public int SelectedMinutes=>Cost(SelectedMask);
        public bool CanGo=>Phase==PuzzlePhase.Ready&&SelectedMask!=0;
        public bool CanUndo=>history.Count>0&&(Phase==PuzzlePhase.Ready||Phase==PuzzlePhase.Failed);
        public int BankOf(int i)=>(RightMask>>i)&1;
        public bool Selected(int i)=>(SelectedMask&(1<<i))!=0;
        public bool Toggle(int i)
        {
            if(Phase!=PuzzlePhase.Ready||i<0||i>3||BankOf(i)!=TorchBank)return false;
            if(Selected(i)){SelectedMask^=1<<i;return true;}
            if(Count(SelectedMask)>=2)return false;SelectedMask|=1<<i;return true;
        }
        public bool Begin()
        {
            if(!CanGo)return false;history.Push((RightMask,TorchBank,UsedMinutes,Crossings));TripMinutes=SelectedMinutes;Phase=PuzzlePhase.Travelling;return true;
        }
        public bool Finish()
        {
            if(Phase!=PuzzlePhase.Travelling)return false;
            UsedMinutes+=TripMinutes;Crossings++;
            if(UsedMinutes>Battery){Phase=PuzzlePhase.Failed;SelectedMask=0;return true;}
            RightMask^=SelectedMask;TorchBank=1-TorchBank;SelectedMask=0;
            Phase=RightMask==15?PuzzlePhase.Completed:UsedMinutes==Battery?PuzzlePhase.Failed:PuzzlePhase.Ready;return true;
        }
        public bool Undo(){if(!CanUndo)return false;var s=history.Pop();RightMask=s.mask;TorchBank=s.bank;UsedMinutes=s.minutes;Crossings=s.trips;SelectedMask=TripMinutes=0;Phase=PuzzlePhase.Ready;return true;}
        public void Reset(){RightMask=TorchBank=UsedMinutes=Crossings=SelectedMask=TripMinutes=0;Phase=PuzzlePhase.Ready;history.Clear();}
        public static int Count(int mask){int n=0;for(;mask!=0;mask>>=1)n+=mask&1;return n;}
        public static int Cost(int mask){int max=0;int[] t={1,2,5,8};for(int i=0;i<4;i++)if((mask&(1<<i))!=0)max=Math.Max(max,t[i]);return max;}
        // Dijkstra over 16 bank arrangements and two torch locations. Returns time, then first crew.
        public static (int minutes,int crew) Plan(int mask,int bank)
        {
            var distance=new int[32];var first=new int[32];var visited=new bool[32];for(int i=0;i<32;i++)distance[i]=10000;
            distance[mask+16*bank]=0;
            for(int iteration=0;iteration<32;iteration++)
            {
                int node=-1;for(int i=0;i<32;i++)if(!visited[i]&&(node<0||distance[i]<distance[node]))node=i;
                if(node<0||distance[node]==10000)break;if(node==31)return(distance[node],first[node]);visited[node]=true;
                int right=node%16,side=node/16,shore=side==1?right:15^right;
                for(int crew=1;crew<16;crew++)if((crew&shore)==crew&&Count(crew)<=2)
                {
                    int next=(right^crew)+16*(1-side),cost=distance[node]+Cost(crew);
                    if(cost<distance[next]){distance[next]=cost;first[next]=first[node]==0?crew:first[node];}
                }
            }
            return(10000,0);
        }
    }


}


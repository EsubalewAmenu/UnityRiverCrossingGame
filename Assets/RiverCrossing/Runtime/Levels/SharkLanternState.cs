using System.Collections.Generic;
namespace RiverCrossing.Levels
{
    public sealed class SharkLanternState
    {
        public RiverBank Bank {get;private set;}
        public int Charges {get;private set;}=4;
        public bool Carry {get;private set;}
        public SharkLanternState Copy()=>new SharkLanternState{Bank=Bank,Charges=Charges,Carry=Carry};
        public bool Select(bool carry,RiverBank boat){if(carry&&Bank!=boat)return false;Carry=carry;return true;}
        public string Restriction(RiverBank boat,int count)=>count==1&&(!Carry||Bank!=boat||Charges==0)?"Solo crossings need the lantern aboard with a charge remaining.":null;
        public void Arrive(RiverBank destination,int count){if(Carry){Bank=destination;if(count==1)Charges--;}Carry=false;}
        private sealed class Node{public int mask,boat,lantern,charges,depth,firstCrew;public bool firstCarry;}
        public static CrossingHints.Advice Hint(PopulationCrossingSession session)
        {
            string[] ids={"H1","H2","H3","W1","W2","W3"};int mask=0;for(int i=0;i<6;i++)if(session.BankOf(ids[i])==RiverBank.Right)mask|=1<<i;
            var queue=new Queue<Node>();var seen=new HashSet<int>();var light=session.SharkLantern;
            queue.Enqueue(new Node{mask=mask,boat=(int)session.BoatBank,lantern=(int)light.Bank,charges=light.Charges});
            bool Safe(int bank){for(int i=0;i<3;i++)if((bank&(1<<(i+3)))!=0&&(bank&(1<<i))==0&&(bank&7)!=0)return false;return true;}
            while(queue.Count>0)
            {
                var n=queue.Dequeue();int key=(((n.mask*2+n.boat)*2+n.lantern)*5)+n.charges;if(!seen.Add(key))continue;
                if(n.mask==63){var crew=new List<string>();for(int i=0;i<6;i++)if((n.firstCrew&(1<<i))!=0)crew.Add(ids[i]);return new CrossingHints.Advice{remaining=n.depth,crew=crew.ToArray(),carryLantern=n.firstCarry,move=n.depth==0?"Everyone is across.":"Board "+string.Join(" + ",crew)+" only. Set lantern to "+(n.firstCarry?"CARRY":"LEAVE")+", then press GO to the "+(session.BoatBank==RiverBank.Left?"right":"left")+" bank."};}
                int shore=n.boat==1?n.mask:63^n.mask;
                for(int crew=1;crew<64;crew++)
                {
                    int count=BridgeSession.Count(crew);if(count>2||(crew&shore)!=crew||!Safe(shore^crew))continue;int next=n.mask^crew;if(!Safe(next)||!Safe(63^next))continue;
                    for(int carry=0;carry<2;carry++){if(carry==1&&n.lantern!=n.boat||count==1&&(carry==0||n.charges==0))continue;
                        queue.Enqueue(new Node{mask=next,boat=1-n.boat,lantern=carry==1?1-n.boat:n.lantern,charges=n.charges-(count==1?1:0),depth=n.depth+1,firstCrew=n.depth==0?crew:n.firstCrew,firstCarry=n.depth==0?carry==1:n.firstCarry});}
                }
            }
            return new CrossingHints.Advice{remaining=-1,move="The lantern's position or remaining charges cannot finish this route. Undo or restart."};
        }
    }
}

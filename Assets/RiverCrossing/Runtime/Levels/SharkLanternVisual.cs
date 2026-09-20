using UnityEngine;
namespace RiverCrossing.Levels
{
    public sealed class SharkLanternVisual : MonoBehaviour
    {
        public PopulationCrossingController game;
        public Transform lantern,shark;
        public Renderer glow;
        void LateUpdate()
        {
            var state=game.Session?.SharkLantern;if(state==null)return;
            bool aboard=state.Carry;
            lantern.SetParent(aboard?game.boat.visuals:null,true);
            if(aboard)lantern.localPosition=new Vector3(1.05f,.55f,0);
            else lantern.position=new Vector3(state.Bank==RiverBank.Left?-6.4f:6.4f,.55f,1.8f);
            lantern.rotation=Quaternion.identity;glow.enabled=state.Charges>0;
            if(!game.Paused&&!game.ReducedMotion){float t=Time.time*.35f;shark.position=new Vector3(Mathf.Sin(t)*1.8f,.23f,4.5f+Mathf.Cos(t)*1.1f);shark.rotation=Quaternion.Euler(0,90-t*Mathf.Rad2Deg,0);}
        }
    }
}

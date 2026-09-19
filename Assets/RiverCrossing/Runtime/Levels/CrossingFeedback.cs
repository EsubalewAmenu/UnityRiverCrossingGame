using System.Collections.Generic;
using UnityEngine;
namespace RiverCrossing.Levels
{
    /// <summary>Shared, clock-driven feedback. No independent animation or particle clock runs during pause.</summary>
    public sealed class CrossingFeedback : MonoBehaviour
    {
        private CrossingLevelController game; private AudioSource sound; private AudioClip step,splash,dock;
        private Material material; private readonly List<Transform> actors=new List<Transform>();private readonly List<LineRenderer> rings=new List<LineRenderer>();
        private LineRenderer[] seats,wake,trails;private Vector3[] centers;private float[] born;private int ripple;private float lastStep,lastSplash,lastClock;private bool wasRowing;
        public void Bind(CrossingLevelController controller)
        {
            game=controller;sound=gameObject.AddComponent<AudioSource>();sound.volume=PlayerPrefs.GetInt("RiverCrossing.Menu.Muted",0)==1?0:PlayerPrefs.GetFloat("RiverCrossing.Menu.Effects",.7f)*.55f;
            step=Foley("Footstep",.10f,90,.25f);splash=Foley("Oar splash",.32f,360,.75f);dock=Foley("Dock arrival",.25f,140,.35f);
            material=new Material(Shader.Find("Sprites/Default"));
            if(game.traveller!=null)actors.Add(game.traveller.transform);
            if(game is RiverPuzzleController original)foreach(var actor in original.passengers)actors.Add(actor.transform);
            if(game is PopulationCrossingController population)foreach(var actor in population.people)actors.Add(actor.transform);
            if(game is IslandController island)foreach(var actor in island.people)actors.Add(actor.transform);
            if(game is BridgeController bridge)foreach(var actor in bridge.people)actors.Add(actor.transform);
            foreach(var actor in actors)rings.Add(Line("Selected passenger",.045f));
            int seatCount=game is PopulationCrossingController ferry?ferry.Puzzle.capacity:2;
            seats=new LineRenderer[seatCount];for(int i=0;i<seatCount;i++)seats[i]=Line(i==0?"Rower seat":"Passenger seat",.035f);
            trails=new[]{Line("Boat wake",.035f),Line("Boat wake",.035f)};
            foreach(var trail in trails){trail.loop=false;trail.positionCount=12;}
            wake=new LineRenderer[8];centers=new Vector3[8];born=new float[8];
            for(int i=0;i<wake.Length;i++){wake[i]=Line("River ripple",.035f);born[i]=-100;}
        }
        private LineRenderer Line(string name,float width)
        {
            var item=new GameObject(name).AddComponent<LineRenderer>();item.transform.SetParent(transform,false);item.sharedMaterial=material;
            item.useWorldSpace=true;item.loop=true;item.positionCount=32;item.widthMultiplier=width;item.numCornerVertices=2;item.enabled=false;return item;
        }
        private static void Ring(LineRenderer line,Vector3 center,float x,float z,Color color)
        {
            line.enabled=true;line.startColor=line.endColor=color;
            for(int i=0;i<32;i++){float angle=i*2*Mathf.PI/32;line.SetPosition(i,center+new Vector3(Mathf.Cos(angle)*x,0,Mathf.Sin(angle)*z));}
        }
        private bool Selected(Transform actor)
        {
            if(game is IslandController island)return island.SeatIndex(System.Array.IndexOf(island.people,actor.GetComponent<FerryPerson>()))>=0;
            if(game is BridgeController bridge)return bridge.Session.Selected(System.Array.IndexOf(bridge.people,actor.GetComponent<FerryPerson>()));
            if(game is PopulationCrossingController population){var person=actor.GetComponent<FerryPerson>();return person!=null&&population.Session.IsAboard(person.id);}
            if(game is RiverPuzzleController original){var passenger=actor.GetComponent<CrossingPassenger>();return passenger!=null?original.Session.SelectedItem==passenger.id:original.FarmerAboard||original.Animation==TripAnimation.Boarding;}
            return game is TutorialCrossing tutorial&&tutorial.Session.IsAboard;
        }
        public void Tick(float clock,bool rowing,bool walking,bool reduced)
        {
            if(clock<lastClock)ResetEffects();lastClock=clock;
            int count=0;for(int i=0;i<actors.Count;i++)
            {
                bool selected=Selected(actors[i]);rings[i].enabled=selected;if(!selected)continue;count++;
                Ring(rings[i],actors[i].position+Vector3.up*.07f,.42f,.42f,new Color(1,.82f,.28f,.95f));
            }
            if(game is BridgeController){if(walking&&clock-lastStep>.28f){sound.PlayOneShot(step);lastStep=clock;}return;}
            bool rower=count>0,passenger=count>1;
            if(game is RiverPuzzleController original){rower=original.FarmerAboard;passenger=original.Session.SelectedItem!=null;}
            bool terminal=game is IPuzzleLevel puzzle&&(puzzle.Phase==PuzzlePhase.Completed||puzzle.Phase==PuzzlePhase.Failed);
            Transform second=game is PopulationCrossingController||game is IslandController?game.boat.companionSeat:game.boat.cargoSeat;
            for(int i=0;i<seats.Length;i++)
            {
                if(terminal||(i==1&&game is TutorialCrossing)||rowing){seats[i].enabled=false;continue;}
                var seat=game is PopulationCrossingController||game is IslandController?game.boat.PersonSeat(i):i==0?game.boat.seat:second;bool full=game is PopulationCrossingController ferry?(i==0?ferry.Session.HasRower:ferry.Session.HasRower?count>i:count>=i):i==0?rower:passenger;
                Ring(seats[i],seat.position+Vector3.up*.16f,.26f,.26f,full?new Color(.57f,1,.43f,.95f):new Color(.85f,.94f,.9f,.48f));
            }
            for(int side=0;side<2;side++)
            {
                var trail=trails[side];trail.enabled=rowing&&!reduced;
                if(!trail.enabled)continue;trail.startColor=new Color(.85f,.97f,1,.48f);trail.endColor=new Color(.85f,.97f,1,0);
                for(int i=0;i<12;i++)
                {
                    float t=i/11f;var point=game.boat.transform.position-game.boat.transform.right*(.8f+t*2.6f)+game.boat.transform.forward*(side==0?1:-1)*(.4f+t*.7f);
                    point.y=game.river.bounds.max.y+.04f;trail.SetPosition(i,point);
                }
            }
            if(walking&&clock-lastStep>.28f){sound.PlayOneShot(step);lastStep=clock;}
            if(rowing&&clock-lastSplash>.78f)
            {
                sound.PlayOneShot(splash);lastSplash=clock;
                if(!reduced){int i=ripple++%wake.Length;centers[i]=game.boat.transform.position+game.boat.transform.forward*(i%2==0?1.0f:-1.0f);centers[i].y=game.river.bounds.max.y+.035f;born[i]=clock;}
            }
            if(wasRowing&&!rowing)sound.PlayOneShot(dock);wasRowing=rowing;
            for(int i=0;i<wake.Length;i++)
            {
                float age=clock-born[i];wake[i].enabled=!reduced&&age>=0&&age<2.5f;
                if(wake[i].enabled)Ring(wake[i],centers[i],.32f+age*.45f,.18f+age*.22f,new Color(.80f,.96f,1,(1-age/2.5f)*.5f));
            }
        }
        public void SetPaused(bool paused){if(paused)sound?.Pause();else sound?.UnPause();}
        public void ResetEffects(){lastStep=lastSplash=lastClock=0;wasRowing=false;sound?.Stop();if(trails!=null)foreach(var trail in trails)trail.enabled=false;if(wake!=null)for(int i=0;i<wake.Length;i++){wake[i].enabled=false;born[i]=-100;}}
        private static AudioClip Foley(string name,float duration,float pitch,float noiseAmount)
        {
            const int rate=22050;var samples=new float[(int)(rate*duration)];var random=new System.Random(17);float smooth=0;
            for(int i=0;i<samples.Length;i++){float t=i/(float)rate;smooth=Mathf.Lerp(smooth,(float)random.NextDouble()*2-1,.22f);float envelope=Mathf.Sin(Mathf.PI*i/samples.Length)*Mathf.Exp(-t*12);samples[i]=(smooth*noiseAmount+Mathf.Sin(t*2*Mathf.PI*pitch)*(1-noiseAmount)*.35f)*envelope*.6f;}
            var clip=AudioClip.Create(name,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
        private void OnDestroy(){if(material!=null)Destroy(material);if(step!=null)Destroy(step);if(splash!=null)Destroy(splash);if(dock!=null)Destroy(dock);}
    }
}

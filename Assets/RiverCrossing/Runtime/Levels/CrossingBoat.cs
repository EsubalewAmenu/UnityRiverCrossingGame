using UnityEngine;

namespace RiverCrossing.Levels
{
    public sealed class CrossingBoat : MonoBehaviour
    {
        public Transform visuals, seat, nearOar, farOar;
        public Transform cargoSeat;
        public Transform companionSeat;
        public Transform[] extraPassengerSeats;
        public Transform PersonSeat(int index) => index==0?seat:index==1?companionSeat:extraPassengerSeats[index-2];
        public Renderer hull;
        private Material skinMaterial;
        public float TravelProgress { get; private set; }

        private void Awake()
        {
            string selected = PlayerPrefs.GetString("RiverCrossing.Menu.Boat", "Classic");
            if (selected == "Classic") return;
            skinMaterial = new Material(hull.sharedMaterial);
            skinMaterial.color = selected == "Sunset" ? new Color(.65f, .23f, .16f) : new Color(.1f, .40f, .44f);
            hull.sharedMaterial = skinMaterial;
        }

        public void MoveBetween(Vector3 start, Vector3 destination, float progress)
        {
            TravelProgress = Mathf.Clamp01(progress);
            float eased = Mathf.SmoothStep(0, 1, TravelProgress);
            transform.position = Vector3.Lerp(start, destination, eased);
        }

        public void Animate(bool rowing, float clock, bool reducedMotion)
        {
            float bob = reducedMotion ? 0 : Mathf.Sin(clock * 1.9f) * .035f;
            visuals.localPosition = new Vector3(0, bob, 0);
            visuals.localRotation = Quaternion.Euler(reducedMotion ? 0 : Mathf.Sin(clock * 1.6f) * .8f, 0, 0);
            float stroke = rowing && !reducedMotion ? Mathf.Sin(clock * 4) : 0;
            nearOar.localRotation = Quaternion.Euler(8 + stroke * 10, stroke * 26, 0);
            farOar.localRotation = Quaternion.Euler(-8 - stroke * 10, -stroke * 26, 0);
        }

        private void OnDestroy() { if (skinMaterial != null) Destroy(skinMaterial); }
    }
}

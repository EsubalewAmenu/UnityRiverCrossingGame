using UnityEngine;
namespace RiverCrossing.Ads
{
    [CreateAssetMenu(menuName="River Crossing/Ad Settings")]
    public sealed class AdSettings : ScriptableObject
    {
        public bool useTestAds=true;
        public bool audienceConfirmed;
        public bool childDirected;
        public bool underAgeOfConsent;
        public string androidBanner,androidInterstitial,androidHintReward,androidUndoReward;
        public string iosBanner,iosInterstitial,iosHintReward,iosUndoReward;
        public const string TestAppId="ca-app-pub-3940256099942544~3347511713";
#if UNITY_IOS
        public string Banner=>useTestAds?"ca-app-pub-3940256099942544/2435281174":iosBanner;
        public string Interstitial=>useTestAds?"ca-app-pub-3940256099942544/4411468910":iosInterstitial;
        public string Hint=>useTestAds?"ca-app-pub-3940256099942544/1712485313":iosHintReward;
        public string Undo=>useTestAds?"ca-app-pub-3940256099942544/1712485313":iosUndoReward;
#else
        public string Banner=>useTestAds?"ca-app-pub-3940256099942544/9214589741":androidBanner;
        public string Interstitial=>useTestAds?"ca-app-pub-3940256099942544/1033173712":androidInterstitial;
        public string Hint=>useTestAds?"ca-app-pub-3940256099942544/5224354917":androidHintReward;
        public string Undo=>useTestAds?"ca-app-pub-3940256099942544/5224354917":androidUndoReward;
#endif
    }
}

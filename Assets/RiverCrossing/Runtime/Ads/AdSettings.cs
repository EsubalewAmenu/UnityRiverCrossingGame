using UnityEngine;
namespace RiverCrossing.Ads
{
    [CreateAssetMenu(menuName="River Crossing/Ad Settings")]
    public sealed class AdSettings : ScriptableObject
    {
        public bool useTestAds=true;
        public bool iosUseTestAds=true;
        public bool audienceConfirmed;
        public bool childDirected;
        public bool underAgeOfConsent;
        public string androidBanner,androidInterstitial,androidHintReward,androidUndoReward;
        public string iosBanner,iosInterstitial,iosHintReward,iosUndoReward;
        public const string TestAppId="ca-app-pub-3940256099942544~3347511713";
        public const string IosTestAppId="ca-app-pub-3940256099942544~1458002511";
        public bool UsesTestAds(bool ios)=>ios?iosUseTestAds:useTestAds;
        public string Unit(bool ios,int placement)
        {
            if(placement<0||placement>3)throw new System.ArgumentOutOfRangeException(nameof(placement));
            if(UsesTestAds(ios))return ios
                ?(placement==0?"ca-app-pub-3940256099942544/2435281174":placement==1?"ca-app-pub-3940256099942544/4411468910":"ca-app-pub-3940256099942544/1712485313")
                :(placement==0?"ca-app-pub-3940256099942544/9214589741":placement==1?"ca-app-pub-3940256099942544/1033173712":"ca-app-pub-3940256099942544/5224354917");
            return ios?(placement==0?iosBanner:placement==1?iosInterstitial:placement==2?iosHintReward:iosUndoReward)
                :(placement==0?androidBanner:placement==1?androidInterstitial:placement==2?androidHintReward:androidUndoReward);
        }
#if UNITY_IOS
        const bool IsIos=true;
#else
        const bool IsIos=false;
#endif
        public bool CurrentUsesTestAds=>UsesTestAds(IsIos);
        public string Banner=>Unit(IsIos,0);
        public string Interstitial=>Unit(IsIos,1);
        public string Hint=>Unit(IsIos,2);
        public string Undo=>Unit(IsIos,3);
    }
}

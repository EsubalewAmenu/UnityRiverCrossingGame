#if UNITY_IOS && !UNITY_EDITOR
using System;
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

namespace RiverCrossing.Ads
{
    internal static class IOSTrackingAuthorization
    {
        [DllImport("__Internal")] static extern int RCTrackingStatus();
        [DllImport("__Internal")] static extern void RCRequestTracking();

        public static IEnumerator Request(Action completed)
        {
            // ATT must be requested while the app is active, after the consent UI closes.
            yield return null;
            while (!Application.isFocused) yield return null;
            if (RCTrackingStatus() == 0)
            {
                RCRequestTracking();
                float deadline = Time.realtimeSinceStartup + 60;
                while (RCTrackingStatus() == 0 && Time.realtimeSinceStartup < deadline)
                    yield return null;
            }
            // AdMob respects the resulting ATT status, including denial/restriction.
            completed();
        }
    }
}
#endif

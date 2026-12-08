using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using UnityEngine;

namespace LaneHopper
{
    // Single place for analytics events; the rest of the game never touches Firebase directly
    public class AnalyticsManager : MonoBehaviour
    {
        // Static: survives scene reloads, like the ads SDK
        private static bool s_initStarted;
        private static bool s_isReady;

        private void Awake()
        {
            if (s_initStarted) return;
            s_initStarted = true;

            // Firebase needs Google Play services on the phone; check and fix before use
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            {
                if (task.Result == DependencyStatus.Available)
                {
                    s_isReady = true;
                    Debug.Log("[Analytics] Firebase ready.");
                }
                else
                {
                    Debug.LogError($"[Analytics] Firebase not available: {task.Result}");
                }
            });
        }

        public void LogLevelStart(int level)
        {
            Send("level_start", new Parameter("level", level));
        }

        public void LogLevelComplete(int level, int coins)
        {
            Send("level_complete", new Parameter("level", level), new Parameter("coins", coins));
        }

        public void LogLevelFail(int level, float seconds, int coins)
        {
            Send("level_fail",
                new Parameter("level", level),
                new Parameter("seconds", seconds),
                new Parameter("coins", coins));
        }

        public void LogRewardedWatched(string placement)
        {
            Send("ad_rewarded_watched", new Parameter("placement", placement));
        }

        public void LogInterstitialShown(int level)
        {
            Send("ad_interstitial_shown", new Parameter("level", level));
        }

        private void Send(string eventName, params Parameter[] parameters)
        {
            // Always log locally so events are visible in the Editor too
            Debug.Log($"[Analytics] {eventName}");

            if (!s_isReady) return;
            FirebaseAnalytics.LogEvent(eventName, parameters);
        }
    }
}
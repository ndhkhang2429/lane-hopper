using UnityEngine;

namespace LaneHopper
{
    // Single place for analytics events; Firebase will be plugged in here later
    public class AnalyticsManager : MonoBehaviour
    {
        public void LogLevelStart(int level) => Log($"level_start level={level}");
        public void LogLevelComplete(int level, int coins) => Log($"level_complete level={level} coins={coins}");
        public void LogLevelFail(int level, float seconds, int coins) => Log($"level_fail level={level} seconds={seconds:F1} coins={coins}");
        public void LogRewardedWatched(string placement) => Log($"ad_rewarded_watched placement={placement}");
        public void LogInterstitialShown(int level) => Log($"ad_interstitial_shown level={level}");

        private void Log(string message) => Debug.Log($"[Analytics] {message}");
    }
}
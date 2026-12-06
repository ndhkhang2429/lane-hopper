using System;
using UnityEngine;
using Unity.Services.LevelPlay;

namespace LaneHopper
{
    // Wraps the LevelPlay SDK so the rest of the game never touches it directly
    public class AdsManager : MonoBehaviour
    {
        [SerializeField] private string _appKey = "2a4391abd";
        [SerializeField] private string _rewardedAdUnitId = "jenws1zg6g5iisw7";
        [SerializeField] private string _interstitialAdUnitId = "yo7zulnmuezp3phi";

        // Static: survives scene reloads, so the SDK is initialized once per launch
        private static bool s_initStarted;
        private static bool s_isInitialized;

        private LevelPlayRewardedAd _rewardedAd;
        private LevelPlayInterstitialAd _interstitialAd;
        private Action _onRewarded;
        private Action _onInterstitialFinished;

        public bool IsInitialized => s_isInitialized;

        private void Start()
        {
            // Subscribe before Init so we never miss the callback
            LevelPlay.OnInitSuccess += OnInitSuccess;
            LevelPlay.OnInitFailed += OnInitFailed;

            // Scene reloaded after the SDK was ready: just create the ad objects
            if (s_isInitialized)
            {
                CreateAds();
                return;
            }

            if (s_initStarted) return;

            s_initStarted = true;
            LevelPlay.Init(_appKey);
        }

        private void OnInitSuccess(LevelPlayConfiguration configuration)
        {
            s_isInitialized = true;
            Debug.Log("[Ads] LevelPlay initialized.");
            CreateAds();
        }

        private void OnInitFailed(LevelPlayInitError error)
        {
            // Allow a retry on the next scene load
            s_initStarted = false;
            Debug.LogError($"[Ads] LevelPlay init failed: {error}");
        }

        private void CreateAds()
        {
            if (_rewardedAd != null) return;

            // Rewarded: player chooses to watch, gets a reward when finished
            _rewardedAd = new LevelPlayRewardedAd(_rewardedAdUnitId);
            _rewardedAd.OnAdLoaded += OnRewardedLoaded;
            _rewardedAd.OnAdLoadFailed += OnRewardedLoadFailed;
            _rewardedAd.OnAdRewarded += OnRewardedRewarded;
            _rewardedAd.OnAdClosed += OnRewardedClosed;
            _rewardedAd.LoadAd();

            // Interstitial: full-screen ad shown between levels
            _interstitialAd = new LevelPlayInterstitialAd(_interstitialAdUnitId);
            _interstitialAd.OnAdLoaded += OnInterstitialLoaded;
            _interstitialAd.OnAdLoadFailed += OnInterstitialLoadFailed;
            _interstitialAd.OnAdDisplayFailed += OnInterstitialDisplayFailed;
            _interstitialAd.OnAdClosed += OnInterstitialClosed;
            _interstitialAd.LoadAd();
        }

        // ---------- Rewarded ----------

        public bool IsRewardedReady()
        {
            return _rewardedAd != null && _rewardedAd.IsAdReady();
        }

        public void ShowRewarded(Action onRewarded)
        {
            if (!IsRewardedReady())
            {
                Debug.LogWarning("[Ads] Rewarded ad not ready.");
                return;
            }

            // Keep the callback; the ad does not know what the reward is
            _onRewarded = onRewarded;
            _rewardedAd.ShowAd();
        }

        private void OnRewardedLoaded(LevelPlayAdInfo info) => Debug.Log("[Ads] Rewarded loaded.");

        private void OnRewardedLoadFailed(LevelPlayAdError error) => Debug.LogWarning($"[Ads] Rewarded load failed: {error}");

        private void OnRewardedRewarded(LevelPlayAdInfo info, LevelPlayReward reward)
        {
            // Grant the reward here, not in OnAdClosed: it can even arrive after Closed
            Action callback = _onRewarded;
            _onRewarded = null;
            callback?.Invoke();
        }

        private void OnRewardedClosed(LevelPlayAdInfo info)
        {
            // Preload the next one so it is ready instantly next time
            _rewardedAd.LoadAd();
        }

        // ---------- Interstitial ----------

        // Returns false if no ad is ready, so the caller can continue right away
        public bool TryShowInterstitial(Action onFinished)
        {
            if (_interstitialAd == null || !_interstitialAd.IsAdReady()) return false;

            _onInterstitialFinished = onFinished;
            _interstitialAd.ShowAd();
            return true;
        }

        private void OnInterstitialLoaded(LevelPlayAdInfo info) => Debug.Log("[Ads] Interstitial loaded.");

        private void OnInterstitialLoadFailed(LevelPlayAdError error) => Debug.LogWarning($"[Ads] Interstitial load failed: {error}");

        private void OnInterstitialDisplayFailed(LevelPlayAdInfo info, LevelPlayAdError error)
        {
            // Never leave the player stuck if the ad cannot show
            Debug.LogWarning($"[Ads] Interstitial display failed: {error}");
            FinishInterstitial();
        }

        private void OnInterstitialClosed(LevelPlayAdInfo info)
        {
            _interstitialAd.LoadAd();
            FinishInterstitial();
        }

        private void FinishInterstitial()
        {
            Action callback = _onInterstitialFinished;
            _onInterstitialFinished = null;
            callback?.Invoke();
        }

        private void OnDestroy()
        {
            LevelPlay.OnInitSuccess -= OnInitSuccess;
            LevelPlay.OnInitFailed -= OnInitFailed;

            if (_rewardedAd != null)
            {
                _rewardedAd.OnAdLoaded -= OnRewardedLoaded;
                _rewardedAd.OnAdLoadFailed -= OnRewardedLoadFailed;
                _rewardedAd.OnAdRewarded -= OnRewardedRewarded;
                _rewardedAd.OnAdClosed -= OnRewardedClosed;
                _rewardedAd.DestroyAd();
            }

            if (_interstitialAd != null)
            {
                _interstitialAd.OnAdLoaded -= OnInterstitialLoaded;
                _interstitialAd.OnAdLoadFailed -= OnInterstitialLoadFailed;
                _interstitialAd.OnAdDisplayFailed -= OnInterstitialDisplayFailed;
                _interstitialAd.OnAdClosed -= OnInterstitialClosed;
                _interstitialAd.DestroyAd();
            }
        }
    }
}
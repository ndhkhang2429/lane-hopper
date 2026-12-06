using UnityEngine;
using Unity.Services.LevelPlay;

namespace LaneHopper
{
    public class AdsManager : MonoBehaviour
    {
        [SerializeField] private string _appKey;

        // Static: belongs to the class, so it survives scene reloads
        private static bool s_initStarted;
        private static bool s_isInitialized;

        // Read-only so other scripts can check if the ad SDK is ready
        public bool IsInitialized => s_isInitialized;

        private void Start()
        {
            // Subscribe before Init so we never miss the callback
            LevelPlay.OnInitSuccess += OnInitSuccess;
            LevelPlay.OnInitFailed += OnInitFailed;

            // Init only once per app launch, not on every scene reload
            if (s_initStarted) return;

            s_initStarted = true;
            LevelPlay.Init(_appKey);
        }

        private void OnInitSuccess(LevelPlayConfiguration configuration)
        {
            s_isInitialized = true;
            Debug.Log("LevelPlay initialized successfully.");
        }

        private void OnInitFailed(LevelPlayInitError error)
        {
            // Allow a retry on the next scene load
            s_initStarted = false;
            Debug.LogError($"LevelPlay initialization failed: {error}");
        }

        private void OnDestroy()
        {
            // Unsubscribe so the static event does not keep a destroyed object
            LevelPlay.OnInitSuccess -= OnInitSuccess;
            LevelPlay.OnInitFailed -= OnInitFailed;
        }
    }
}
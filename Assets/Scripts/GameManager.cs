using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LaneHopper
{
    public class GameManager : MonoBehaviour
    {
        private const string TotalCoinsKey = "total_coins";
        private const string LevelsCompletedKey = "levels_completed";

        [Header("Level Settings")]
        [SerializeField] private float _levelDuration = 30f;
        [SerializeField] private int _interstitialEvery = 3;

        [Header("Services")]
        [SerializeField] private AdsManager _ads;
        [SerializeField] private AnalyticsManager _analytics;

        [Header("UI")]
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private GameObject _levelCompletePanel;
        [SerializeField] private GameObject _continueButton;
        [SerializeField] private GameObject _doubleCoinsButton;
        [SerializeField] private TMP_Text _coinText;

        private bool _isRunOver;
        private bool _hasContinued;
        private bool _hasDoubledCoins;
        private int _runCoins;
        private int _savedCoins;
        private int _levelNumber;
        private float _elapsed;

        // Read-only so other scripts can check if the run has ended (win or lose)
        public bool IsRunOver => _isRunOver;

        private void Start()
        {
            Time.timeScale = 1f;
            _levelNumber = PlayerPrefs.GetInt(LevelsCompletedKey, 0) + 1;
            UpdateCoinUI();

            _gameOverPanel.SetActive(false);
            _levelCompletePanel.SetActive(false);

            _analytics.LogLevelStart(_levelNumber);
        }

        private void Update()
        {
            if (_isRunOver) return;

            _elapsed += Time.deltaTime;
            if (_elapsed >= _levelDuration)
            {
                LevelComplete();
            }
        }

        public void AddCoin(int amount)
        {
            if (_isRunOver) return;

            _runCoins += amount;
            UpdateCoinUI();
        }

        // ---------- Lose + rewarded Continue ----------

        public void GameOver()
        {
            if (_isRunOver) return;

            _isRunOver = true;
            Time.timeScale = 0f;
            SaveRunCoins();
            _analytics.LogLevelFail(_levelNumber, _elapsed, _runCoins);

            // Offer Continue once per run, and only if an ad is actually ready
            _continueButton.SetActive(!_hasContinued && _ads.IsRewardedReady());
            _gameOverPanel.SetActive(true);
        }

        public void OnContinueClicked()
        {
            // Hide first so a double tap cannot show two ads
            _continueButton.SetActive(false);
            _ads.ShowRewarded(Revive);
        }

        private void Revive()
        {
            _analytics.LogRewardedWatched("continue");
            _hasContinued = true;
            _isRunOver = false;
            _gameOverPanel.SetActive(false);

            // Clear everything on screen so the player is not hit right after reviving.
            // Find is fine here: it runs once, not every frame.
            FallingMover[] falling = FindObjectsByType<FallingMover>(FindObjectsSortMode.None);
            foreach (FallingMover item in falling)
            {
                Destroy(item.gameObject);
            }

            Time.timeScale = 1f;
        }

        // ---------- Win + rewarded x2 coins + interstitial ----------

        public void LevelComplete()
        {
            if (_isRunOver) return;

            _isRunOver = true;
            Time.timeScale = 0f;
            SaveRunCoins();
            PlayerPrefs.SetInt(LevelsCompletedKey, _levelNumber);
            PlayerPrefs.Save();
            _analytics.LogLevelComplete(_levelNumber, _runCoins);

            _doubleCoinsButton.SetActive(_runCoins > 0 && _ads.IsRewardedReady());
            _levelCompletePanel.SetActive(true);
        }

        public void OnDoubleCoinsClicked()
        {
            _doubleCoinsButton.SetActive(false);
            _ads.ShowRewarded(DoubleCoins);
        }

        private void DoubleCoins()
        {
            _analytics.LogRewardedWatched("double_coins");
            _hasDoubledCoins = true;
            _runCoins *= 2;
            UpdateCoinUI();
            SaveRunCoins();
        }

        public void OnNextClicked()
        {
            // Interstitial every Nth completed level (3, 6, 9...), never right after a rewarded ad
            bool isDue = _levelNumber % _interstitialEvery == 0;
            if (isDue && !_hasDoubledCoins && _ads.TryShowInterstitial(Restart))
            {
                _analytics.LogInterstitialShown(_levelNumber);
                return;
            }

            Restart();
        }

        // ---------- Helpers ----------

        private void SaveRunCoins()
        {
            // Only add coins not saved yet: a revived run can end twice
            int unsaved = _runCoins - _savedCoins;
            int total = PlayerPrefs.GetInt(TotalCoinsKey, 0) + unsaved;
            PlayerPrefs.SetInt(TotalCoinsKey, total);
            PlayerPrefs.Save();
            _savedCoins = _runCoins;
            Debug.Log($"Run coins: {_runCoins}, total coins: {total}");
        }

        private void UpdateCoinUI()
        {
            _coinText.text = _runCoins.ToString();
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
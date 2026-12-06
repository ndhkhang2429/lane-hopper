using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LaneHopper
{
    public class GameManager : MonoBehaviour
    {
        private const string TotalCoinsKey = "total_coins";

        [Header("Level Setting")]
        [SerializeField] private float _levelDuration = 30f;

        [Header("UI References")]
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private GameObject _levelCompletePanel;
        [SerializeField] private TMP_Text _coinText;

        private bool _isRunOver;
        private int _runCoins;
        private float _elapsed;

        // Property chỉ đọc cho phép các script khác kiểm tra trạng thái kết thúc ván (thắng hoặc thua)
        public bool IsRunOver => _isRunOver;

        private void Start()
        {
            Time.timeScale = 1f;
            _runCoins = 0;
            _elapsed = 0f;
            UpdateCoinUI();

            if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(false);
            }

            if (_levelCompletePanel != null)
            {
                _levelCompletePanel.SetActive(false);
            }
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

        private void UpdateCoinUI()
        {
            if (_coinText != null)
            {
                _coinText.text = _runCoins.ToString();
            }
        }

        public void GameOver()
        {
            if (_isRunOver) return;

            _isRunOver = true;
            Time.timeScale = 0f;
            SaveRunCoins();

            if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(true);
            }
        }

        public void LevelComplete()
        {
            if (_isRunOver) return;

            _isRunOver = true;
            Time.timeScale = 0f;
            SaveRunCoins();

            if (_levelCompletePanel != null)
            {
                _levelCompletePanel.SetActive(true);
            }
        }

        private void SaveRunCoins()
        {
            // Add this run's coins to the saved total, then write to disk
            int total = PlayerPrefs.GetInt(TotalCoinsKey, 0) + _runCoins;
            PlayerPrefs.SetInt(TotalCoinsKey, total);
            PlayerPrefs.Save();
            Debug.Log($"Run coins: {_runCoins}, total coins: {total}");
        }

        public void Restart()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }
    }
}
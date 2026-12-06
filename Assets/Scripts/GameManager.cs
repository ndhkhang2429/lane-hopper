using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LaneHopper
{
    public class GameManager : MonoBehaviour
    {
        private const string TotalCoinsKey = "total_coins";

        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private TMP_Text _coinText;

        private bool _isGameOver;
        private int _runCoins;

        // Property chỉ đọc cho phép các script khác kiểm tra trạng thái thua
        public bool IsGameOver => _isGameOver;

        private void Start()
        {
            Time.timeScale = 1f;
            _runCoins = 0;
            UpdateCoinUI();

            if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(false);
            }
        }

        public void AddCoin(int amount)
        {
            if (_isGameOver) return;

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
            if (_isGameOver) return;

            _isGameOver = true;
            Time.timeScale = 0f;
            SaveRunCoins();

            if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(true);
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
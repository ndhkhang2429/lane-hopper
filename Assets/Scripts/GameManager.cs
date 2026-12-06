using UnityEngine;
using UnityEngine.SceneManagement;

namespace LaneHopper
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private GameObject _gameOverPanel;

        private bool _isGameOver;

        // Property chỉ đọc cho phép các script khác kiểm tra trạng thái thua
        public bool IsGameOver => _isGameOver;

        private void Start()
        {
            Time.timeScale = 1f;

            if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(false);
            }
        }

        public void GameOver()
        {
            if (_isGameOver) return;

            _isGameOver = true;
            Time.timeScale = 0f;

            if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(true);
            }
        }

        public void Restart()
        {
            int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(currentSceneIndex);
        }
    }
}
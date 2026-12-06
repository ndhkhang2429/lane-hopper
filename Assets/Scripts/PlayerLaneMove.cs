using UnityEngine;
using UnityEngine.InputSystem;

namespace LaneHopper
{
    public class PlayerLaneMover : MonoBehaviour
    {
        [SerializeField] private GameConfigSO _config;
        [SerializeField] private GameManager _gameManager;
        [SerializeField] private float _moveSpeed = 15f;

        private int _currentLane = 1; // 0 = left, 1 = middle, 2 = right

        private void Update()
        {
            HandleInput();
            MoveToTargetLane();
        }

        private void HandleInput()
        {
            if (_gameManager != null && _gameManager.IsGameOver) return;
            if(Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
            {
                float touchX = Pointer.current.position.ReadValue().x;
                ChangeLaneByScreenPosition(touchX);
            }
        }

        private void ChangeLaneByScreenPosition(float screenX)
        {
            if(screenX < Screen.width * 0.5f)
            {
                _currentLane--;
            }
            else
            {
                _currentLane++;
            }
            // Keep the lane inside 0..2
            _currentLane = Mathf.Clamp(_currentLane, 0, 2);
        }

        private void MoveToTargetLane()
        {
            float targetX = _config.GetLaneX(_currentLane);

            Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                _moveSpeed * Time.deltaTime
            );
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Obstacle"))
            {
                if (_gameManager != null)
                {
                    _gameManager.GameOver();
                }
            }
            else if (other.CompareTag("Coin"))
            {
                if (_gameManager != null)
                {
                    _gameManager.AddCoin(1);
                }
                Destroy(other.gameObject);
            }
        }
    }
}

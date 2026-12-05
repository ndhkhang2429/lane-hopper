using UnityEngine;

namespace LaneHopper
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Obstacle _obstaclePrefab;
        [SerializeField] private float _spawnInterval = 1f;
        [SerializeField] private GameConfigSO _config;

        private float _timer;

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= _spawnInterval)
            {
                SpawnObstacle();
                _timer = 0f;
            }
        }

        private void SpawnObstacle()
        {
            if (_obstaclePrefab == null) return;

            // Pick random lane 0 (left), 1 (mid), 2 (right)
            int randomLane = Random.Range(0, 3);

            // Cal the X-coordinate to be identical to the Player's: lane 0 -> -_laneWidth, lane 1 -> 0, lane 2 -> +_laneWidth
            float spawnX = _config.GetLaneX(randomLane);

            Vector3 spawnPosition = new Vector3(spawnX, transform.position.y, 0f);

            Instantiate(_obstaclePrefab, spawnPosition, Quaternion.identity);
        }
    }
}


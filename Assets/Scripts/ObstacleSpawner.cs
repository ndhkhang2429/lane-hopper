using UnityEngine;

namespace LaneHopper
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private FallingMover _obstaclePrefab;
        [SerializeField] private FallingMover _coinPrefab;
        [SerializeField, Range(0f, 1f)] private float _coinChance = 0.3f;
        [SerializeField] private float _spawnInterval = 1f;
        [SerializeField] private GameConfigSO _config;

        private float _timer;

        private void Start()
        {
            // Warn loudly instead of failing silently when a reference is missing
            if (_obstaclePrefab == null) Debug.LogWarning("Obstacle prefab is not assigned", this);
            if (_coinPrefab == null) Debug.LogWarning("Coin prefab is not assigned", this);
            if (_config == null) Debug.LogWarning("Game config is not assigned", this);
        }

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= _spawnInterval)
            {
                SpawnItem();
                _timer -= _spawnInterval;
            }
        }

        private void SpawnItem()
        {
            // Pick a random lane: 0 = left, 1 = middle, 2 = right
            int randomLane = Random.Range(0, 3);
            Vector3 spawnPosition = new Vector3(_config.GetLaneX(randomLane), transform.position.y, 0f);

            // Roll a number in 0..1; below _coinChance means a coin
            bool shouldSpawnCoin = Random.value < _coinChance;
            FallingMover prefabToSpawn = shouldSpawnCoin ? _coinPrefab : _obstaclePrefab;

            if (prefabToSpawn != null)
            {
                Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
            }
        }
    }
}
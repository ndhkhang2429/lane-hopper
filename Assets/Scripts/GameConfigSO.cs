using UnityEngine;

namespace LaneHopper {
    [CreateAssetMenu(fileName = "GameConfig", menuName = "LaneHopper/Game Config")]

    public class GameConfigSO : ScriptableObject
    {
        [SerializeField] private float _laneWidth = 1.5f;

        public float LaneWidth => _laneWidth;

        public float GetLaneX(int lane)
        {
            return _laneWidth * (lane - 1);
        }
    }
}


using UnityEngine;

namespace LaneHopper
{
    public class FallingMover : MonoBehaviour
    {
        [SerializeField] private float _fallSpeed = 6f;

        private void Update()
        {
            // Move down every frame
            transform.Translate(Vector3.down * _fallSpeed * Time.deltaTime);

            // Destroy once it leaves the screen
            if (transform.position.y < -7f)
            {
                Destroy(gameObject);
            }
        }
    }
}


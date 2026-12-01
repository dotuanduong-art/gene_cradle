using UnityEngine;

namespace Gene.World
{
    /// <summary>
    /// One background layer (Art Bible §5), placed at its room's centre (the anchor). Sits at anchor + (camera - anchor) * (1 - factor),
    /// so factor 1 follows the world, 0.2 barely moves and 1.2 slides the opposite way faster than the world.
    /// Measuring the camera from the anchor (not from where it was at Start) keeps it right when the camera jumps in from another room.
    /// Order 300 runs after CinemachineBrain (200, and Boot uses Smart update), so the camera has already moved this frame.
    /// </summary>
    [DefaultExecutionOrder(300)]
    public sealed class ParallaxLayer : MonoBehaviour
    {
        // Art Bible §5 geometry, not balance.
        [SerializeField] private float _factor;

        private Transform _camera;
        private Vector2 _anchor;

        public static Vector2 Offset(Vector2 cameraDelta, float factor) => cameraDelta * (1f - factor);

        private void Start()
        {
            var main = Camera.main;
            if (!main) { enabled = false; return; }
            _camera = main.transform;
            _anchor = transform.position;
        }

        private void LateUpdate()
        {
            var position = _anchor + Offset((Vector2)_camera.position - _anchor, _factor);
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }
    }
}

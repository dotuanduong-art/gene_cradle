using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.Dev
{
    /// <summary>Dev-only: moves this object with WASD. Excluded from release builds (Gene.Dev define constraint).</summary>
    public sealed class DebugMover : MonoBehaviour
    {
        [SerializeField] private float _unitsPerSecond;

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;

            var direction = new Vector2(
                (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            transform.position += (Vector3)(direction.normalized * (_unitsPerSecond * Time.deltaTime));
        }
    }
}

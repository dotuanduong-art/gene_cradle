using UnityEngine;

namespace Gene.UI
{
    /// <summary>Turns a Navigate stick/dpad value into single menu steps: one step each time it leaves the dead centre, along the dominant axis.</summary>
    public sealed class NavStepper
    {
        private const float Threshold = 0.5f; // input feel, not balance

        private bool _held;

        /// <summary>(0,0) when idle or still held; otherwise a unit step. Up is +y.</summary>
        public Vector2Int Poll(Vector2 value)
        {
            if (value.magnitude < Threshold)
            {
                _held = false;
                return Vector2Int.zero;
            }
            if (_held) return Vector2Int.zero;
            _held = true;
            return Mathf.Abs(value.x) > Mathf.Abs(value.y)
                ? new Vector2Int(value.x > 0 ? 1 : -1, 0)
                : new Vector2Int(0, value.y > 0 ? 1 : -1);
        }
    }
}

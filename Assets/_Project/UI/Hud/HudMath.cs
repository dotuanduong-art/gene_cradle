using UnityEngine;

namespace Gene.UI
{
    /// <summary>Pure HUD geometry (UI pixels, y down).</summary>
    public static class HudMath
    {
        /// <summary>value / max clamped to 0..1; 0 when max is not positive.</summary>
        public static float Fraction(float value, float max) => max <= 0f ? 0f : Mathf.Clamp01(value / max);

        /// <summary>True when a viewport point (0..1, y up) is outside the screen.</summary>
        public static bool IsOffscreen(Vector2 viewport) => viewport.x < 0f || viewport.x > 1f || viewport.y < 0f || viewport.y > 1f;

        /// <summary>
        /// Where the gene shell arrow sits: the point on the screen edge (inset by <paramref name="margin"/>) in the direction of the target,
        /// and the clockwise angle in degrees from "pointing right". <paramref name="viewport"/> is the shell's viewport position, y up.
        /// </summary>
        public static Vector2 EdgeArrow(Vector2 viewport, Vector2 panelSize, float margin, out float angleDegrees)
        {
            var half = panelSize * 0.5f;
            var d = new Vector2((viewport.x - 0.5f) * panelSize.x, (0.5f - viewport.y) * panelSize.y); // from the centre, y down
            angleDegrees = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            var tx = Mathf.Abs(d.x) < 1e-4f ? float.PositiveInfinity : (half.x - margin) / Mathf.Abs(d.x);
            var ty = Mathf.Abs(d.y) < 1e-4f ? float.PositiveInfinity : (half.y - margin) / Mathf.Abs(d.y);
            var t = Mathf.Min(tx, ty);
            return float.IsInfinity(t) ? half : half + d * t;
        }
    }
}

using UnityEngine;

namespace Gene.Visuals
{
    /// <summary>Pure frame-index maths for sprite flipbooks.</summary>
    public static class FlipbookMath
    {
        /// <summary>Loop wraps, non-loop clamps to the last frame. count &lt;= 0 gives 0.</summary>
        public static int FrameAt(float elapsed, float fps, int count, bool loop)
        {
            if (count <= 0) return 0;
            var frame = Mathf.Max(0, Mathf.FloorToInt(elapsed * fps));
            return loop ? frame % count : Mathf.Min(frame, count - 1);
        }

        /// <summary>True once a non-looping clip has shown all its frames for their full time.</summary>
        public static bool IsFinished(float elapsed, float fps, int count) => count <= 0 || elapsed * fps >= count;
    }
}

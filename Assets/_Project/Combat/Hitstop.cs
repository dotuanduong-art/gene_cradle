using UnityEngine;

namespace Gene.Combat
{
    /// <summary>
    /// Pure hitstop timing in real time. Remembers the time scale from before the first hit and hands it back;
    /// overlapping hits end at the latest hit plus its duration, so a flurry cannot freeze time for good.
    /// </summary>
    public sealed class Hitstop
    {
        private const float FrameSeconds = 1f / 60f; // Balance counts hitstop in 60 fps frames

        private float _endsAt;
        private float _savedScale;

        public bool Active { get; private set; }

        public static float FramesToSeconds(int frames) => frames * FrameSeconds;

        /// <summary>Returns the time scale to apply now (0).</summary>
        public float Begin(float now, float duration, float currentScale)
        {
            if (!Active)
            {
                _savedScale = currentScale;
                _endsAt = now;
                Active = true;
            }
            _endsAt = Mathf.Max(_endsAt, now + duration);
            return 0f;
        }

        public bool TryEnd(float now, out float restoreScale)
        {
            restoreScale = _savedScale;
            if (!Active || now < _endsAt) return false;
            Active = false;
            return true;
        }
    }
}

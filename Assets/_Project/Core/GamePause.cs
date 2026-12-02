using System;
using UnityEngine;

namespace Gene.Core
{
    /// <summary>
    /// Counted pause: every open pausing screen holds one Push. Owns the base time scale (1 = normal; UI-4 sets the slow-down assist here),
    /// so anything that writes Time.timeScale (HitFeedback's hitstop) must go through <see cref="Resolve"/>.
    /// </summary>
    public sealed class GamePause
    {
        private int _count;

        public bool IsPaused => _count > 0;
        public int Count => _count;
        /// <summary>Time scale while not paused and not in hitstop; 1 is identity, not a balance number.</summary>
        public float BaseScale { get; set; } = 1f;
        public event Action Changed;

        public void Push()
        {
            _count++;
            if (_count == 1) Changed?.Invoke();
        }

        public void Pop()
        {
            if (_count == 0) throw new InvalidOperationException("GamePause.Pop without a matching Push.");
            _count--;
            if (_count == 0) Changed?.Invoke();
        }

        /// <summary>The time scale to write: 0 while paused, otherwise <paramref name="desired"/>.</summary>
        public float Resolve(float desired) => IsPaused ? 0f : desired;

        public void Apply() => Time.timeScale = Resolve(BaseScale);
    }
}

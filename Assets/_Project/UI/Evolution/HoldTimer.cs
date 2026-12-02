namespace Gene.UI
{
    /// <summary>Hold-to-confirm (UIUX 3): fills while held, fires once when full, and must be released before it can fire again. Pure.</summary>
    public sealed class HoldTimer
    {
        private readonly float _duration;
        private float _held;
        private bool _fired;

        public HoldTimer(float duration) => _duration = duration;

        /// <summary>0..1.</summary>
        public float Progress => _duration <= 0f ? 1f : _held / _duration;

        /// <summary>True on the one call that completes the hold.</summary>
        public bool Tick(bool isHeld, float deltaTime)
        {
            if (!isHeld)
            {
                Reset();
                return false;
            }
            if (_fired) return false;
            _held += deltaTime;
            if (_held < _duration) return false;
            _held = _duration;
            _fired = true;
            return true;
        }

        public void Reset()
        {
            _held = 0f;
            _fired = false;
        }
    }
}

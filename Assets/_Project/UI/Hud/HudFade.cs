using UnityEngine;

namespace Gene.UI
{
    /// <summary>HUD auto-fade (UIUX section 2): full for <c>hold</c> seconds after the last change, then fades to <c>minAlpha</c> over <c>fade</c> seconds.</summary>
    public sealed class HudFade
    {
        private readonly float _hold, _fade, _minAlpha;
        private float _idle;

        public HudFade(float hold, float fade, float minAlpha)
        {
            _hold = hold;
            _fade = fade;
            _minAlpha = minAlpha;
        }

        public float Alpha => _idle <= _hold ? 1f : Mathf.Lerp(1f, _minAlpha, _fade <= 0f ? 1f : (_idle - _hold) / _fade);

        /// <summary>Something shown by the HUD changed: show it fully again.</summary>
        public void Touch() => _idle = 0f;

        public void Tick(float dt) => _idle += dt;
    }
}

using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Gene.World
{
    /// <summary>Breathes a Light2D between two intensities (cradle, pickups). Uses Time.time, so hitstop freezes it with everything else.</summary>
    [RequireComponent(typeof(Light2D))]
    public sealed class GlowPulse : MonoBehaviour
    {
        // Art direction values set by the Editor builder, not balance.
        [SerializeField] private float _min;
        [SerializeField] private float _max;
        [SerializeField] private float _period;
        [SerializeField] private float _phase;

        private Light2D _light;

        private void Awake() => _light = GetComponent<Light2D>();

        private void Update() => _light.intensity = Mathf.Lerp(_min, _max, 0.5f + 0.5f * Mathf.Sin(Mathf.PI * 2f * (Time.time / _period + _phase)));
    }
}

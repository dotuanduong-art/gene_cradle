using UnityEngine;

namespace Gene.World
{
    /// <summary>Slowly rocks a sun ray back and forth around its own pivot (Z rotation), so the light shafts feel alive in the water.</summary>
    public sealed class RaySway : MonoBehaviour
    {
        // Art direction values set by the Editor builder, not balance.
        [SerializeField] private float _degrees;
        [SerializeField] private float _period;
        [SerializeField] private float _phase;

        private void Update() => transform.localRotation = Quaternion.Euler(0f, 0f, _degrees * Mathf.Sin(Mathf.PI * 2f * (Time.time / _period + _phase)));
    }
}

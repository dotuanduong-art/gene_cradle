using UnityEngine;

namespace Gene.World
{
    /// <summary>Low-oxygen water (trigger). Pair it with an AbilityGate for Mang mở rộng where it blocks the way.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class HypoxicZone : MonoBehaviour
    {
        private void OnTriggerStay2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (rb && rb.TryGetComponent(out PlayerOxygen oxygen)) oxygen.MarkHypoxic();
        }
    }
}

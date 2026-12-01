using UnityEngine;

namespace Gene.World
{
    /// <summary>Dark water (trigger): ambient light drops while the player is inside; Mắt kép widens the player's sight.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class DarkZone : MonoBehaviour
    {
        private void OnTriggerStay2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (rb && rb.TryGetComponent(out PlayerVision vision)) vision.MarkDark();
        }
    }
}

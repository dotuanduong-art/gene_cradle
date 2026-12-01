using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Trigger along transform.right: holds the player's speed along it at least CurrentSpeed unless dashing (Bứt cơ gate).</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class WaterCurrent : MonoBehaviour
    {
        [SerializeField] private WorldRules _rules;

        private void OnTriggerStay2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (!rb || !rb.TryGetComponent(out PlayerController player) || player.IsDashing) return;
            Vector2 along = transform.right;
            var speed = Vector2.Dot(rb.linearVelocity, along);
            if (speed < _rules.CurrentSpeed) rb.linearVelocity += along * (_rules.CurrentSpeed - speed);
        }
    }
}

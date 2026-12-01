using Gene.Core;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Ổ gen: touching it makes it the respawn point, heals and saves (GDD 4.5, 4.6).</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class GeneCradle : MonoBehaviour
    {
        [SerializeField] private string _id;

        /// <summary>Unique within its room.</summary>
        public string Id => _id;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (rb && rb.TryGetComponent<PlayerController>(out _)) Services.Get<GameSession>().RestAt(this);
        }
    }
}

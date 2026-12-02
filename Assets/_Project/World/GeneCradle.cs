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

        /// <summary>The cradle the player is inside right now (the evolution menu opens on Interact while this is set), or null.</summary>
        public static GeneCradle Touching { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Touching = null;

        private void OnDisable()
        {
            if (Touching == this) Touching = null;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!IsPlayer(other)) return;
            Touching = this;
            Services.Get<GameSession>().RestAt(this);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (Touching == this && IsPlayer(other)) Touching = null;
        }

        private static bool IsPlayer(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            return rb && rb.TryGetComponent<PlayerController>(out _);
        }
    }
}

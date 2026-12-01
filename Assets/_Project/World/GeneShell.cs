using Gene.Core;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Vỏ gen left where the player died; touching it gives back its biomass and DNA. Spawned by GameSession.</summary>
    public sealed class GeneShell : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (!rb || !rb.TryGetComponent<PlayerController>(out _)) return;
            Services.Get<GameSession>().CollectShell();
            Destroy(gameObject);
        }
    }
}

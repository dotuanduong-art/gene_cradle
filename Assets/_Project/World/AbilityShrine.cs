using Gene.Core;
using Gene.Evolution;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Grants a key ability at a fixed spot (trigger), once. The optional "Glow" object goes dark once the ability is owned.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class AbilityShrine : MonoBehaviour
    {
        [SerializeField] private AbilityData _ability;
        [SerializeField] private GameObject _glow;

        private void Start()
        {
            if (Services.Get<EvolutionService>().HasAbility(_ability.Id)) Dim();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (!rb || !rb.TryGetComponent<PlayerController>(out _)) return;
            var evolution = Services.Get<EvolutionService>();
            if (evolution.HasAbility(_ability.Id)) return;
            evolution.UnlockAbility(_ability.Id);
            Dim();
            Services.Get<GameSession>().Save();
        }

        private void Dim()
        {
            if (_glow) _glow.SetActive(false);
        }
    }
}

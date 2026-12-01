using Gene.Core;
using Gene.Evolution;
using UnityEngine;

namespace Gene.Player
{
    /// <summary>Copies EvolutionService.Stats onto the player. Re-applies on every trait change, load and health reset.</summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerTraits : MonoBehaviour
    {
        private PlayerController _player;
        private EvolutionService _evolution;
        private EventBus _bus;

        private void Awake() => _player = GetComponent<PlayerController>();

        private void Start() // services are registered in Awake
        {
            _evolution = Services.Get<EvolutionService>();
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<TraitsChanged>(OnTraitsChanged);
            _bus.Subscribe<GameLoaded>(OnLoaded);
            Apply();
        }

        private void OnDestroy()
        {
            _bus?.Unsubscribe<TraitsChanged>(OnTraitsChanged);
            _bus?.Unsubscribe<GameLoaded>(OnLoaded);
        }

        private void OnTraitsChanged(TraitsChanged e) => Apply();
        private void OnLoaded(GameLoaded e) => Apply();

        // Health.Init builds a new model, so GameSession raises TraitsChanged after every health reset.
        private void Apply()
        {
            var stats = _evolution.Stats;
            var ctx = _player.Context;
            ctx.SpeedMultiplier = stats.SwimSpeedMultiplier;
            ctx.BiteDamageOverride = stats.BiteDamage;
            ctx.DashInvulnBonus = stats.DashInvulnBonus;
            ctx.Health.Model.Armor = stats.Armor;
        }
    }
}

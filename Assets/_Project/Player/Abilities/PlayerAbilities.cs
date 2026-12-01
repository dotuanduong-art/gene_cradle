using Gene.Core;
using Gene.Evolution;
using UnityEngine;

namespace Gene.Player
{
    /// <summary>Enables each Ability component on the Player exactly when EvolutionService has its Id.</summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerAbilities : MonoBehaviour
    {
        private Ability[] _abilities;
        private EvolutionService _evolution;
        private EventBus _bus;

        private void Awake()
        {
            var player = GetComponent<PlayerController>();
            _abilities = GetComponentsInChildren<Ability>(true);
            foreach (var ability in _abilities)
            {
                ability.Init(player);
                ability.enabled = false;
            }
        }

        private void Start() // services are registered in Awake
        {
            _evolution = Services.Get<EvolutionService>();
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<AbilityUnlocked>(OnUnlocked);
            _bus.Subscribe<GameLoaded>(OnLoaded);
            Refresh();
        }

        private void OnDestroy()
        {
            _bus?.Unsubscribe<AbilityUnlocked>(OnUnlocked);
            _bus?.Unsubscribe<GameLoaded>(OnLoaded);
        }

        private void OnUnlocked(AbilityUnlocked e) => Refresh();
        private void OnLoaded(GameLoaded e) => Refresh();

        private void Refresh()
        {
            foreach (var ability in _abilities) ability.enabled = _evolution.HasAbility(ability.Data.Id);
        }
    }
}

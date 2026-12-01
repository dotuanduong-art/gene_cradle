using System;
using Gene.Core;
using Gene.Evolution;
using UnityEngine;

namespace Gene.World
{
    /// <summary>
    /// Marks an obstacle that needs a key ability (TDD §4); the map and the reachability test read it.
    /// With a blocker (fake wall) the blocker is removed once the ability is owned; without one the
    /// obstacle is crossed by using the ability (current, microbial mat, low-oxygen water).
    /// </summary>
    public sealed class AbilityGate : MonoBehaviour
    {
        [SerializeField] private AbilityData _required;
        [SerializeField] private GameObject _blocker;
        [Tooltip("Doors (and later cradles, secrets) reachable only past this gate; read by MapData and the reachability test.")]
        [SerializeField] private GameObject[] _behind = Array.Empty<GameObject>();

        private EvolutionService _evolution;
        private EventBus _bus;

        public AbilityData Required => _required;

        public bool Guards(GameObject thing) => Array.IndexOf(_behind, thing) >= 0;

        private void Start()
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
            if (_blocker) _blocker.SetActive(!_evolution.HasAbility(_required.Id));
        }
    }
}

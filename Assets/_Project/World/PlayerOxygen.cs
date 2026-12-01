using Gene.Combat;
using Gene.Core;
using Gene.Evolution;
using UnityEngine;

namespace Gene.World
{
    /// <summary>On the Player: runs OxygenModel while a HypoxicZone touches the player; Mang mở rộng multiplies capacity and period (D22).</summary>
    [RequireComponent(typeof(Health))]
    public sealed class PlayerOxygen : MonoBehaviour
    {
        [SerializeField] private WorldRules _rules;
        [SerializeField] private CombatRules _combat;
        [SerializeField] private AbilityData _gills;

        private readonly OxygenModel _model = new();
        private float _hypoxicUntil = float.NegativeInfinity;
        private Health _health;
        private EvolutionService _evolution;
        private EventBus _bus;

        public OxygenModel Model => _model;
        /// <summary>The HUD ring shows only then (UIUX §2).</summary>
        public bool InHypoxia => Time.fixedTime <= _hypoxicUntil;

        /// <summary>Called by HypoxicZone every physics step it touches the player; lapses one step after leaving or unloading.</summary>
        public void MarkHypoxic() => _hypoxicUntil = Time.fixedTime + Time.fixedDeltaTime;

        private void Awake() => _health = GetComponent<Health>();

        private void Start()
        {
            _evolution = Services.Get<EvolutionService>();
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<Died>(OnDied);
        }

        private void OnDestroy() => _bus?.Unsubscribe<Died>(OnDied);

        private void OnDied(Died e)
        {
            if (e.Target == _health) _model.Refill(); // wake at the cradle with full oxygen
        }

        private void FixedUpdate()
        {
            if (_health.Model == null || _health.IsDead) return;
            var gills = _evolution.HasAbility(_gills.Id) ? _gills.Power : 1f;
            var lost = _model.Tick(Time.fixedDeltaTime, InHypoxia, _rules.OxygenCapacity, _rules.OxygenDrainPeriod, _rules.OxygenRefillTime, gills);
            for (var i = 0; i < lost; i++) _health.TakeDamage(new DamageInfo(_combat.EnvDamage, Vector2.zero));
        }
    }
}

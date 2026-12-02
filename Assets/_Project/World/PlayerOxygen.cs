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
        private int _step, _hypoxicStep = int.MinValue / 2; // step counts, not float times: fixedTime + dt drifts by an ulp
        private Health _health;
        private Rigidbody2D _body;
        private EvolutionService _evolution;
        private EventBus _bus;

        public OxygenModel Model => _model;
        /// <summary>The HUD ring shows only then (UIUX §2).</summary>
        /// <summary>Assist: the oxygen clock never runs (the cold has no clock yet).</summary>
        public bool TimerOff { get; set; }
        public bool InHypoxia => _step - _hypoxicStep <= 1;

        /// <summary>Called by HypoxicZone every physics step it touches the player; lapses one step after leaving or unloading.</summary>
        public void MarkHypoxic() => _hypoxicStep = _step;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _body = GetComponent<Rigidbody2D>();
        }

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
            if (!_body.simulated) return; // room change: hold the breath and the zone flag through the doorway
            _step++;
            if (TimerOff) { _model.Refill(); return; }
            if (_health.Model == null || _health.IsDead) return;
            var gills = _evolution.HasAbility(_gills.Id) ? _gills.Power : 1f;
            var lost = _model.Tick(Time.fixedDeltaTime, InHypoxia, _rules.OxygenCapacity, _rules.OxygenDrainPeriod, _rules.OxygenRefillTime, gills);
            for (var i = 0; i < lost; i++) _health.TakeDamage(new DamageInfo(_combat.EnvDamage, Vector2.zero));
        }
    }
}

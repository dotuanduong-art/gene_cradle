using Gene.Combat;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>H2S mud (trigger): every H2sDamagePeriod seconds inside, one hit of CombatRules.EnvDamage; the first after a full period, not on entry.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ToxicZone : MonoBehaviour
    {
        [SerializeField] private WorldRules _rules;
        [SerializeField] private CombatRules _combat;

        private Hurtbox _player;
        private int _steps; // physics steps inside, not float time: no ulp drift

        private void OnTriggerStay2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (rb && rb.TryGetComponent<PlayerController>(out _) && rb.TryGetComponent(out Hurtbox hurtbox)) _player = hurtbox;
        }

        // Stay callbacks run after FixedUpdate, so a set _player means "was inside during the last step".
        private void FixedUpdate()
        {
            if (!_player || _player.Health.Model == null || _player.Health.IsDead) _steps = 0;
            else if (++_steps >= Mathf.Max(1, Mathf.RoundToInt(_rules.H2sDamagePeriod / Time.fixedDeltaTime)))
            {
                _steps = 0;
                _player.Hit(new DamageInfo(_combat.EnvDamage, Vector2.zero)); // no direction: no push, like suffocation
            }
            _player = null;
        }
    }
}

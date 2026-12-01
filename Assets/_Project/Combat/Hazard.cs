using UnityEngine;

namespace Gene.Combat
{
    /// <summary>Trigger (EnemyAttack layer) that hurts any Hurtbox touching it; the target's invulnerability spaces the hits.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class Hazard : MonoBehaviour
    {
        [SerializeField] private CombatRules _rules;
        private Collider2D _collider;

        private void Awake() => _collider = GetComponent<Collider2D>();

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.TryGetComponent(out Hurtbox hurtbox)) return;
            Vector2 center = other.bounds.center;
            var away = center - _collider.ClosestPoint(center);
            if (away == Vector2.zero) away = center - (Vector2)_collider.bounds.center; // already inside
            hurtbox.Hit(new DamageInfo(_rules.EnvDamage, away));
        }
    }
}

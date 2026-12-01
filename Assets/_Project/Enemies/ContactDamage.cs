using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Trigger (EnemyAttack layer, child of an enemy or boss) that hurts any Hurtbox touching it for EnemyData.ContactDamage; the target's invulnerability spaces the hits.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class ContactDamage : MonoBehaviour
    {
        private EnemyData _data;
        private Collider2D _collider;

        private void Awake()
        {
            _data = GetComponentInParent<Enemy>() is { } enemy ? enemy.Data : GetComponentInParent<Boss>().Data;
            _collider = GetComponent<Collider2D>();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            var damage = _data.ContactDamage;
            if (damage <= 0 || !other.TryGetComponent(out Hurtbox hurtbox)) return;
            Vector2 center = other.bounds.center;
            var away = center - _collider.ClosestPoint(center);
            if (away == Vector2.zero) away = center - (Vector2)_collider.bounds.center; // already inside
            hurtbox.Hit(new DamageInfo(damage, away));
        }
    }
}

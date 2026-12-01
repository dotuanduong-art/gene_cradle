using UnityEngine;

namespace Gene.Combat
{
    /// <summary>Marks a collider (PlayerBody/EnemyBody layer) as damageable; forwards hits to the Health beside it.</summary>
    [RequireComponent(typeof(Health))]
    public sealed class Hurtbox : MonoBehaviour
    {
        private Health _health;

        public Health Health => _health ? _health : _health = GetComponent<Health>();

        public void Hit(DamageInfo info) => Health.TakeDamage(info);
    }
}

using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>A species' melee strike: one Hitbox (EnemyAttack layer, child) placed in front of the enemy. Box position and size are prefab geometry.</summary>
    [RequireComponent(typeof(Enemy))]
    public sealed class MeleeAttack : MonoBehaviour
    {
        [SerializeField] private Hitbox _hitbox;
        [SerializeField] private Vector2 _localCenter; // for an enemy facing right; mirrored when facing left
        [SerializeField] private Vector2 _size;
        private Enemy _enemy;

        /// <summary>How far from the enemy's centre the box reaches sideways.</summary>
        public float Reach => Mathf.Abs(_localCenter.x) + _size.x * 0.5f;

        /// <summary>Would a strike toward a target at this offset (target minus attacker) land? The box mirrors on x, not on y.</summary>
        public bool InReach(Vector2 offset) =>
            Mathf.Abs(offset.x) <= Reach && Mathf.Abs(offset.y - _localCenter.y) <= _size.y * 0.5f;

        public void Strike(Vector2 toward)
        {
            if (!_enemy) _enemy = GetComponent<Enemy>();
            var side = toward.x < 0f ? -1f : 1f;
            _hitbox.Strike(new Vector2(_localCenter.x * side, _localCenter.y), _size, new DamageInfo(_enemy.Data.AttackDamage, toward));
        }
    }
}

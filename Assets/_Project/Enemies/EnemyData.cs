using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>One row of Kẻ địch.csv. No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/Enemy Data")]
    public sealed class EnemyData : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private int _maxHealth;
        [SerializeField] private int _biomassDrop;
        [SerializeField] private int _dnaDrop;
        [SerializeField] private int _contactDamage;
        [SerializeField] private int _attackDamage;
        [SerializeField] private float _speed;
        [SerializeField] private float _detectRange;
        [SerializeField] private float _windup;
        [SerializeField] private float _recovery;
        [SerializeField] private int _stunThreshold;
        [SerializeField] private float _knockbackFactor;

        public string Id => _id;
        /// <summary>Damage scale (D09).</summary>
        public int MaxHealth => _maxHealth;
        public int BiomassDrop => _biomassDrop;
        public int DnaDrop => _dnaDrop;
        /// <summary>Hearts taken by touching the body (0 = harmless to touch).</summary>
        public int ContactDamage => _contactDamage;
        /// <summary>Hearts taken by its attack.</summary>
        public int AttackDamage => _attackDamage;
        /// <summary>unit/s.</summary>
        public float Speed => _speed;
        /// <summary>Tiles (1 tile = 1 unit); 0 = never notices the player.</summary>
        public float DetectRange => _detectRange;
        public float Windup => _windup;
        public float Recovery => _recovery;
        /// <summary>Damage taken before it is stunned; 0 = cannot be stunned.</summary>
        public int StunThreshold => _stunThreshold;
        /// <summary>Multiplies EnemyRules.KnockbackSpeed.</summary>
        public float KnockbackFactor => _knockbackFactor;
    }
}

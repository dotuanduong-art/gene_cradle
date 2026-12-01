using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Shared enemy AI numbers from AI quái.csv (D46). No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/Enemy Rules")]
    public sealed class EnemyRules : ScriptableObject
    {
        [SerializeField] private float _knockbackSpeed;
        [SerializeField] private float _knockbackTime;
        [SerializeField] private float _stunTime;
        [SerializeField] private float _loseTargetTime;
        [SerializeField] private float _isoxysShellTime;
        [SerializeField] private int _wiwaxiaScaleArmor;
        [SerializeField] private float _vauxiaPullSpeed;

        /// <summary>Base push speed, scaled by EnemyData.KnockbackFactor.</summary>
        public float KnockbackSpeed => _knockbackSpeed;
        /// <summary>Seconds an enemy stops steering after a hit so the push shows.</summary>
        public float KnockbackTime => _knockbackTime;
        public float StunTime => _stunTime;
        public float LoseTargetTime => _loseTargetTime;
        /// <summary>Seconds Isoxys stays shut (invulnerable) after being hit.</summary>
        public float IsoxysShellTime => _isoxysShellTime;
        /// <summary>Flat damage reduction of an intact Wiwaxia scale.</summary>
        public int WiwaxiaScaleArmor => _wiwaxiaScaleArmor;
        /// <summary>unit/s a Vauxia drags the player in its detect range.</summary>
        public float VauxiaPullSpeed => _vauxiaPullSpeed;
    }
}

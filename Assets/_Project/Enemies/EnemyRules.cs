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

        /// <summary>Base push speed, scaled by EnemyData.KnockbackFactor.</summary>
        public float KnockbackSpeed => _knockbackSpeed;
        /// <summary>Seconds an enemy stops steering after a hit so the push shows.</summary>
        public float KnockbackTime => _knockbackTime;
        public float StunTime => _stunTime;
        public float LoseTargetTime => _loseTargetTime;
    }
}

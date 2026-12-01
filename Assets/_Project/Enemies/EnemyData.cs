using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>One row of Kẻ địch.csv. No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/Enemy Data")]
    public sealed class EnemyData : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private int _maxHealth;

        public string Id => _id;
        /// <summary>Damage scale (D09).</summary>
        public int MaxHealth => _maxHealth;
    }
}

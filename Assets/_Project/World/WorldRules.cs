using UnityEngine;

namespace Gene.World
{
    /// <summary>Environment numbers. No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/World Rules")]
    public sealed class WorldRules : ScriptableObject
    {
        [SerializeField] private float _currentSpeed;

        /// <summary>unit/s a strong current pushes the player along it; above swim speed, so only a dash crosses.</summary>
        public float CurrentSpeed => _currentSpeed;
    }
}

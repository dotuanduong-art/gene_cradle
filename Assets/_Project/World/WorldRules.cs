using UnityEngine;

namespace Gene.World
{
    /// <summary>Environment numbers. No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/World Rules")]
    public sealed class WorldRules : ScriptableObject
    {
        [SerializeField] private float _currentSpeed;
        [SerializeField] private float _respawnDelay;
        [SerializeField] private float _oxygenCapacity;
        [SerializeField] private float _oxygenDrainPeriod;
        [SerializeField] private float _oxygenRefillTime;
        [SerializeField] private float _darkAmbient;
        [SerializeField] private float _darkVision;

        /// <summary>unit/s a strong current pushes the player along it; above swim speed, so only a dash crosses.</summary>
        public float CurrentSpeed => _currentSpeed;
        /// <summary>Seconds from death to waking at the gene cradle.</summary>
        public float RespawnDelay => _respawnDelay;
        /// <summary>Seconds of breath in low-oxygen water (D22).</summary>
        public float OxygenCapacity => _oxygenCapacity;
        /// <summary>Seconds per heart lost once the breath is gone (D22).</summary>
        public float OxygenDrainPeriod => _oxygenDrainPeriod;
        /// <summary>Seconds to refill from empty in normal water.</summary>
        public float OxygenRefillTime => _oxygenRefillTime;
        /// <summary>Global light intensity inside a DarkZone (0–1).</summary>
        public float DarkAmbient => _darkAmbient;
        /// <summary>Light radius in tiles around the player in the dark without Mắt kép.</summary>
        public float DarkVision => _darkVision;
    }
}

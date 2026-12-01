using UnityEngine;

namespace Gene.Combat
{
    /// <summary>Combat numbers not tied to one creature. No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/Combat Rules")]
    public sealed class CombatRules : ScriptableObject
    {
        [SerializeField] private int _envDamage;
        [SerializeField] private int _hitstopFrames;

        /// <summary>Spikes, toxic mud. Heart cells (player scale).</summary>
        public int EnvDamage => _envDamage;
        /// <summary>60 fps frames of hitstop per hit.</summary>
        public int HitstopFrames => _hitstopFrames;
    }
}

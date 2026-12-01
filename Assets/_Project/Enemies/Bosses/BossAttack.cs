using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>One row of Boss.csv. No defaults (D25); written by the balance importer.</summary>
    public sealed class BossAttack : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private int _phase;
        [SerializeField] private float _fromHealth;
        [SerializeField] private float _windup;
        [SerializeField] private int _damage;

        public string Id => _id;
        public int Phase => _phase;
        /// <summary>Health fraction at which this attack's phase starts; negative = started by an event (Amplectobelua's partner dying).</summary>
        public float FromHealth => _fromHealth;
        public float Windup => _windup;
        /// <summary>Heart cells (D09).</summary>
        public int Damage => _damage;
    }
}

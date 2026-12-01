using UnityEngine;

namespace Gene.Player
{
    /// <summary>Current body form. Numbers have no defaults (D25); the balance importer writes them from Người chơi.csv.</summary>
    [CreateAssetMenu(menuName = "Gene/Body Profile")]
    public sealed class BodyProfile : ScriptableObject
    {
        [SerializeField] private Medium _medium;
        [SerializeField] private float _maxSpeed;
        [SerializeField] private float _acceleration;
        [SerializeField] private float _deceleration;
        [SerializeField] private int _baseHealth;

        public Medium Medium => _medium;
        /// <summary>unit/s</summary>
        public float MaxSpeed => _maxSpeed;
        /// <summary>unit/s²</summary>
        public float Acceleration => _acceleration;
        /// <summary>unit/s², applied when input is released.</summary>
        public float Deceleration => _deceleration;
        /// <summary>In heart cells.</summary>
        public int BaseHealth => _baseHealth;
    }
}

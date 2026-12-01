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
        [SerializeField] private int _biteDamage;
        [SerializeField] private float _biteCooldown;
        [SerializeField] private float _biteRange;
        [SerializeField] private float _hurtInvulnTime;
        [SerializeField] private float _knockbackSpeed;
        [SerializeField] private int _pogoDamage;
        [SerializeField] private float _pogoBounceSpeed;
        [SerializeField] private float _pogoNoDecelTime;

        public Medium Medium => _medium;
        /// <summary>unit/s</summary>
        public float MaxSpeed => _maxSpeed;
        /// <summary>unit/s²</summary>
        public float Acceleration => _acceleration;
        /// <summary>unit/s², applied when input is released.</summary>
        public float Deceleration => _deceleration;
        /// <summary>In heart cells.</summary>
        public int BaseHealth => _baseHealth;
        /// <summary>Damage scale (D09).</summary>
        public int BiteDamage => _biteDamage;
        /// <summary>Seconds between bites.</summary>
        public float BiteCooldown => _biteCooldown;
        /// <summary>Tiles (= units) the bite reaches past the body edge.</summary>
        public float BiteRange => _biteRange;
        /// <summary>Seconds of invulnerability after being hit.</summary>
        public float HurtInvulnTime => _hurtInvulnTime;
        /// <summary>unit/s the player is pushed away when hit.</summary>
        public float KnockbackSpeed => _knockbackSpeed;
        /// <summary>Damage scale; replaces bite damage on a down-bite.</summary>
        public int PogoDamage => _pogoDamage;
        /// <summary>unit/s, set as Y velocity on a pogo (D34).</summary>
        public float PogoBounceSpeed => _pogoBounceSpeed;
        /// <summary>Seconds after a pogo with no swim slowdown (D34).</summary>
        public float PogoNoDecelTime => _pogoNoDecelTime;
    }
}

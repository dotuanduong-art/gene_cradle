using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Boss numbers from the "AI quái" sheet. No defaults (D25).</summary>
    public sealed class BossRules : ScriptableObject
    {
        [SerializeField] private float _chargeSpeedFactor;
        [SerializeField] private float _grabHoldTime;
        [SerializeField] private int _grabEscapePresses;
        [SerializeField] private int _hurdiaPebbleCount;
        [SerializeField] private float _hurdiaPebbleSpeed;
        [SerializeField] private float _amplectobeluaEnrageSpeed;
        [SerializeField] private float _anomalocarisOxygenTime;
        [SerializeField] private float _approachTimeout;
        [SerializeField] private float _hurdiaPebbleSpread;

        public float ChargeSpeedFactor => _chargeSpeedFactor;
        public float GrabHoldTime => _grabHoldTime;
        public int GrabEscapePresses => _grabEscapePresses;
        public int HurdiaPebbleCount => _hurdiaPebbleCount;
        public float HurdiaPebbleSpeed => _hurdiaPebbleSpeed;
        public float AmplectobeluaEnrageSpeed => _amplectobeluaEnrageSpeed;
        public float AnomalocarisOxygenTime => _anomalocarisOxygenTime;
        public float ApproachTimeout => _approachTimeout;
        /// <summary>Half-angle of the pebble fan, degrees.</summary>
        public float HurdiaPebbleSpread => _hurdiaPebbleSpread;
    }
}

using UnityEngine;

namespace Gene.Core
{
    /// <summary>Numbers behind the assist options (UIUX section 4). No defaults: the asset is built with the values from the doc.</summary>
    [CreateAssetMenu(menuName = "Gene/Assist Rules")]
    public sealed class AssistRules : ScriptableObject
    {
        [SerializeField] private float _damageTakenScale;
        [SerializeField] private float _slowGameScale;

        /// <summary>Multiplier on damage the player takes while the assist is on.</summary>
        public float DamageTakenScale => _damageTakenScale;
        /// <summary>Base Time.timeScale while the slow-down assist is on.</summary>
        public float SlowGameScale => _slowGameScale;
    }
}

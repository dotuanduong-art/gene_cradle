using UnityEngine;

namespace Gene.Combat
{
    /// <summary>Player settings for hit feedback (D30). Not balance numbers: defaults are the shipped settings. No UI yet.</summary>
    [CreateAssetMenu(menuName = "Gene/Feedback Settings")]
    public sealed class FeedbackSettings : ScriptableObject
    {
        [SerializeField] private bool _hitstopEnabled = true;
        [SerializeField] private bool _flashEnabled = true;
        [SerializeField] private bool _shakeEnabled = true;
        [SerializeField, Range(0f, 1f)] private float _shakeStrength = 1f;

        public bool HitstopEnabled { get => _hitstopEnabled; set => _hitstopEnabled = value; }
        public bool FlashEnabled { get => _flashEnabled; set => _flashEnabled = value; }
        public bool ShakeEnabled { get => _shakeEnabled; set => _shakeEnabled = value; }
        /// <summary>0–1 (0–100% in the UI/UX doc).</summary>
        public float ShakeStrength { get => _shakeStrength; set => _shakeStrength = Mathf.Clamp01(value); }
    }
}

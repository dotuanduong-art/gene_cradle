using UnityEngine;

namespace Gene.Evolution
{
    /// <summary>One ability's numbers. Values are written by the balance importer from Docs/Balance/Năng lực.csv.</summary>
    [CreateAssetMenu(menuName = "Gene/Ability")]
    public sealed class AbilityData : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private float _power;
        [SerializeField] private float _duration;
        [SerializeField] private float _cooldown;

        public string Id => _id;
        /// <summary>Meaning depends on the ability; see "Đơn vị công suất" in the sheet.</summary>
        public float Power => _power;
        public float Duration => _duration;
        public float Cooldown => _cooldown;
    }
}

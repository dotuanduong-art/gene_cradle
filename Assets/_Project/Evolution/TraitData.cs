using UnityEngine;

namespace Gene.Evolution
{
    /// <summary>One row of Đặc điểm.csv. No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/Trait")]
    public sealed class TraitData : ScriptableObject
    {
        [SerializeField] private string _id;
        [SerializeField] private TraitSlot _slot;
        [SerializeField] private string _chapterId;
        [SerializeField] private int _dnaCost;
        [SerializeField] private float _swimSpeedMultiplier;
        [SerializeField] private int _armor;
        [SerializeField] private int _biteDamage;
        [SerializeField] private float _dashInvulnBonus;
        [SerializeField] private float _lightRadius;
        [SerializeField] private int _biomassLeech;
        [SerializeField] private int _spineDamage;

        public string Id => _id;
        public TraitSlot Slot => _slot;
        /// <summary>Era rule: only equippable in this chapter (EvolutionService.CanEquip).</summary>
        public string ChapterId => _chapterId;
        public int DnaCost => _dnaCost;
        /// <summary>1 = unchanged.</summary>
        public float SwimSpeedMultiplier => _swimSpeedMultiplier;
        /// <summary>Flat damage reduction per hit.</summary>
        public int Armor => _armor;
        /// <summary>Replaces the profile's bite damage; 0 = unchanged.</summary>
        public int BiteDamage => _biteDamage;
        /// <summary>Seconds of extra dash invulnerability.</summary>
        public float DashInvulnBonus => _dashInvulnBonus;
        /// <summary>Cells.</summary>
        public float LightRadius => _lightRadius;
        public int BiomassLeech => _biomassLeech;
        public int SpineDamage => _spineDamage;
    }
}

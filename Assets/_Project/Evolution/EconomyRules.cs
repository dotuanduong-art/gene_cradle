using System;
using UnityEngine;

namespace Gene.Evolution
{
    /// <summary>Biomass, hearts and gene-legacy numbers. No defaults (D25); written by the balance importer.</summary>
    [CreateAssetMenu(menuName = "Gene/Economy Rules")]
    public sealed class EconomyRules : ScriptableObject
    {
        [SerializeField] private int _biomassPerHeart;
        [SerializeField] private int _biomassPerHit;
        [SerializeField] private float _legacyFactor;
        [SerializeField] private string[] _regionIds;
        [SerializeField] private int[] _regionExtraHearts;

        public int BiomassPerHeart => _biomassPerHeart;
        public int BiomassPerHit => _biomassPerHit;
        /// <summary>Share of an old chapter's trait stats kept in a new chapter (TDD §5).</summary>
        public float LegacyFactor => _legacyFactor;

        /// <summary>Hearts biomass may add in a region (Kinh tế vùng.csv); an unknown region gives 0.</summary>
        public int CapFor(string region)
        {
            var index = _regionIds == null ? -1 : Array.IndexOf(_regionIds, region);
            return index < 0 ? 0 : _regionExtraHearts[index];
        }
    }
}

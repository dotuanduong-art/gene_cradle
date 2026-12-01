using System.Collections.Generic;
using UnityEngine;

namespace Gene.Evolution
{
    /// <summary>Summed effect of the traits in force. Pure C#; EvolutionService caches one.</summary>
    public sealed class TraitStats
    {
        public float SwimSpeedMultiplier { get; private set; } = 1f;
        public int Armor { get; private set; }
        /// <summary>0 = keep the body profile's bite damage.</summary>
        public int BiteDamage { get; private set; }
        public float DashInvulnBonus { get; private set; }
        public float LightRadius { get; private set; }
        public int BiomassLeech { get; private set; }
        public int SpineDamage { get; private set; }

        /// <summary>
        /// <paramref name="weight"/> is 1 for an equipped trait of this chapter, the legacy factor for an older one.
        /// Bite damage only counts at full weight: legacy never changes the bite, only the stats.
        /// </summary>
        public static TraitStats From(IEnumerable<(TraitData trait, float weight)> items)
        {
            var stats = new TraitStats();
            float armor = 0f, leech = 0f, spine = 0f;
            foreach (var (trait, weight) in items)
            {
                stats.SwimSpeedMultiplier *= 1f + (trait.SwimSpeedMultiplier - 1f) * weight;
                armor += trait.Armor * weight;
                leech += trait.BiomassLeech * weight;
                spine += trait.SpineDamage * weight;
                stats.DashInvulnBonus += trait.DashInvulnBonus * weight;
                stats.LightRadius += trait.LightRadius * weight;
                if (weight >= 1f) stats.BiteDamage = Mathf.Max(stats.BiteDamage, trait.BiteDamage);
            }
            stats.Armor = Mathf.FloorToInt(armor);
            stats.BiomassLeech = Mathf.FloorToInt(leech);
            stats.SpineDamage = Mathf.FloorToInt(spine);
            return stats;
        }
    }
}

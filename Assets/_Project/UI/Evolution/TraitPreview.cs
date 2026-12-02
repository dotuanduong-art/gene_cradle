using System.Collections.Generic;
using Gene.Evolution;
using UnityEngine;

namespace Gene.UI
{
    /// <summary>One line of the "before to after" list; Key is the suffix of the string key evo.stat.&lt;Key&gt;.</summary>
    public readonly struct StatChange
    {
        public readonly string Key;
        public readonly float Before;
        public readonly float After;

        public StatChange(string key, float before, float after)
        {
            Key = key;
            Before = before;
            After = after;
        }

        /// <summary>Every stat is better when higher.</summary>
        public bool Better => After > Before;
    }

    public enum TraitAction { Equipped, Equip, Buy, NeedDna }

    /// <summary>What the evolution menu shows for a highlighted trait. Pure.</summary>
    public static class TraitPreview
    {
        /// <summary>Only the stats that differ. <paramref name="baseBite"/> is the body profile's bite, shown while no trait replaces it.</summary>
        public static List<StatChange> Changes(TraitStats before, TraitStats after, int baseBite)
        {
            var list = new List<StatChange>();
            Add(list, "swim", before.SwimSpeedMultiplier, after.SwimSpeedMultiplier);
            Add(list, "armor", before.Armor, after.Armor);
            Add(list, "bite", before.BiteDamage > 0 ? before.BiteDamage : baseBite, after.BiteDamage > 0 ? after.BiteDamage : baseBite);
            Add(list, "dash", before.DashInvulnBonus, after.DashInvulnBonus);
            Add(list, "light", before.LightRadius, after.LightRadius);
            Add(list, "leech", before.BiomassLeech, after.BiomassLeech);
            Add(list, "spine", before.SpineDamage, after.SpineDamage);
            return list;
        }

        public static TraitAction ActionFor(EvolutionService evolution, TraitData trait)
        {
            if (evolution.IsEquipped(trait.Id)) return TraitAction.Equipped;
            if (evolution.Owns(trait.Id)) return TraitAction.Equip;
            return evolution.Dna >= trait.DnaCost ? TraitAction.Buy : TraitAction.NeedDna;
        }

        /// <summary>Only Equip and Buy can be confirmed.</summary>
        public static bool CanConfirm(TraitAction action) => action == TraitAction.Equip || action == TraitAction.Buy;

        private static void Add(List<StatChange> list, string key, float before, float after)
        {
            if (!Mathf.Approximately(before, after)) list.Add(new StatChange(key, before, after));
        }
    }
}

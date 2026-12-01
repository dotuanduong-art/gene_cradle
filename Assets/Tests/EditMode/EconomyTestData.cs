using System.Reflection;
using Gene.Evolution;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    /// <summary>In-memory TraitData / EconomyRules for pure-logic tests (the real ones are imported assets).</summary>
    public static class EconomyTestData
    {
        public static EconomyRules Rules()
        {
            var rules = ScriptableObject.CreateInstance<EconomyRules>();
            Set(rules, "_biomassPerHeart", 30);
            Set(rules, "_biomassPerHit", 1);
            Set(rules, "_legacyFactor", 0.25f);
            Set(rules, "_regionIds", new[] { "v1", "v2", "v5" });
            Set(rules, "_regionExtraHearts", new[] { 2, 2, 0 });
            return rules;
        }

        public static TraitData Trait(string id, TraitSlot slot, string chapter = "ch1", int cost = 4, float swim = 1f,
            int armor = 0, int bite = 0, float dash = 0f)
        {
            var trait = ScriptableObject.CreateInstance<TraitData>();
            Set(trait, "_id", id);
            Set(trait, "_slot", slot);
            Set(trait, "_chapterId", chapter);
            Set(trait, "_dnaCost", cost);
            Set(trait, "_swimSpeedMultiplier", swim);
            Set(trait, "_armor", armor);
            Set(trait, "_biteDamage", bite);
            Set(trait, "_dashInvulnBonus", dash);
            return trait;
        }

        public static TraitData MineralShell(string chapter = "ch1") => Trait("mineral_shell", TraitSlot.Defense, chapter, swim: 0.85f, armor: 1);
        public static TraitData SoftBody(string chapter = "ch1") => Trait("soft_body", TraitSlot.Defense, chapter, swim: 1.2f, dash: 0.1f);
        public static TraitData JawTeeth(string chapter = "ch1") => Trait("jaw_teeth", TraitSlot.Weapon, chapter, bite: 8);

        private static void Set(object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using Gene.Core;

namespace Gene.Evolution
{
    /// <summary>
    /// What the player has evolved, stored straight in the current SaveData so saving needs no mapping.
    /// Pure C#; registered in Services by the Boot scene's GameSession.
    /// </summary>
    public sealed class EvolutionService
    {
        private readonly EventBus _bus;
        private readonly IReadOnlyList<TraitData> _traits;
        private TraitStats _stats;

        public EvolutionService(EventBus bus, SaveData data, IReadOnlyList<TraitData> traits, EconomyRules rules)
        {
            _bus = bus;
            Data = data;
            _traits = traits ?? Array.Empty<TraitData>();
            Rules = rules;
        }

        public SaveData Data { get; private set; }
        public EconomyRules Rules { get; }

        public int Biomass => Data.Biomass;
        public int Dna => Data.Dna;
        public int MaxHealth => Data.MaxHealth;

        /// <summary>Unlocked key-ability Ids (AbilityData.Id).</summary>
        public IReadOnlyCollection<string> Abilities => Data.Abilities;

        public bool HasAbility(string id) => Data.Abilities.Contains(id);

        /// <summary>Raises AbilityUnlocked the first time only.</summary>
        public void UnlockAbility(string id)
        {
            if (HasAbility(id)) return;
            Data.Abilities.Add(id);
            _bus.Raise(new AbilityUnlocked(id));
        }

        /// <summary>A save was started or loaded: everything may have changed.</summary>
        public void Bind(SaveData data)
        {
            Data = data;
            _stats = null;
            _bus.Raise(new GameLoaded());
        }

        public void AddDna(int amount)
        {
            if (amount <= 0) return;
            Data.Dna += amount;
            _bus.Raise(new DnaChanged());
        }

        /// <summary>
        /// Adds biomass found in <paramref name="region"/>. Every BiomassPerHeart buys a heart cell until the region's cap;
        /// a capped region leaves the bar full instead (GDD 4.4). Returns the hearts gained.
        /// </summary>
        public int AddBiomass(int amount, string region)
        {
            if (amount <= 0) return 0;
            var perHeart = Rules.BiomassPerHeart;
            var cap = Rules.CapFor(region);
            var hearts = RegionHearts(region);
            var gained = 0;

            Data.Biomass += amount;
            while (perHeart > 0 && Data.Biomass >= perHeart && hearts < cap)
            {
                Data.Biomass -= perHeart;
                Data.MaxHealth++;
                hearts++;
                gained++;
                _bus.Raise(new HeartGained(Data.MaxHealth));
            }
            if (gained > 0) SetRegionHearts(region, hearts);
            if (hearts >= cap && Data.Biomass > perHeart) Data.Biomass = perHeart;
            _bus.Raise(new BiomassChanged());
            return gained;
        }

        public bool IsRegionCapped(string region) => RegionHearts(region) >= Rules.CapFor(region);

        /// <summary>Era rule: a trait is only usable in its own chapter. Never skip this.</summary>
        public bool CanEquip(TraitData trait) => trait.ChapterId == Data.ChapterId;

        public bool Owns(string id) => Data.OwnedTraits.Contains(id);

        public bool IsEquipped(string id) => Data.EquippedTraits.Contains(id);

        public bool Buy(TraitData trait)
        {
            if (!CanEquip(trait) || Owns(trait.Id) || Data.Dna < trait.DnaCost) return false;
            Data.Dna -= trait.DnaCost;
            Data.OwnedTraits.Add(trait.Id);
            _bus.Raise(new DnaChanged());
            ChangedTraits();
            return true;
        }

        /// <summary>Replaces whatever sits in the trait's slot.</summary>
        public bool Equip(TraitData trait)
        {
            if (!CanEquip(trait) || !Owns(trait.Id)) return false;
            Data.EquippedTraits.RemoveAll(id => Find(id)?.Slot == trait.Slot);
            Data.EquippedTraits.Add(trait.Id);
            ChangedTraits();
            return true;
        }

        public void Unequip(string id)
        {
            if (Data.EquippedTraits.Remove(id)) ChangedTraits();
        }

        /// <summary>
        /// Equipped traits of this chapter at full strength, owned traits of older chapters at LegacyFactor (TDD §5).
        /// Cached; rebuilt when traits change or a save is bound.
        /// </summary>
        public TraitStats Stats => _stats ??= TraitStats.From(StatSources());

        /// <summary>The stats the player would have with <paramref name="trait"/> equipped in its slot (menu preview; changes nothing).</summary>
        public TraitStats StatsIf(TraitData trait)
        {
            if (!CanEquip(trait)) return Stats;
            var kept = StatSources().Where(s => !CanEquip(s.Item1) || s.Item1.Slot != trait.Slot);
            return TraitStats.From(kept.Append((trait, 1f)));
        }

        private IEnumerable<(TraitData, float)> StatSources()
        {
            foreach (var id in Data.EquippedTraits)
                if (Find(id) is { } trait && CanEquip(trait)) yield return (trait, 1f);
            foreach (var id in Data.OwnedTraits)
                if (Find(id) is { } trait && !CanEquip(trait)) yield return (trait, Rules.LegacyFactor);
        }

        private TraitData Find(string id) => _traits.FirstOrDefault(t => t.Id == id);

        private void ChangedTraits()
        {
            _stats = null;
            _bus.Raise(new TraitsChanged());
        }

        // "v1:2" = 2 hearts gained in region v1.
        private int RegionHearts(string region)
        {
            var entry = Data.RegionHearts.Find(e => e.StartsWith(region + ":", StringComparison.Ordinal));
            return entry == null ? 0 : int.Parse(entry.Substring(region.Length + 1));
        }

        private void SetRegionHearts(string region, int hearts)
        {
            Data.RegionHearts.RemoveAll(e => e.StartsWith(region + ":", StringComparison.Ordinal));
            Data.RegionHearts.Add($"{region}:{hearts}");
        }
    }
}

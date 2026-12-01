namespace Gene.Evolution
{
    public readonly struct AbilityUnlocked
    {
        public readonly string Id;

        public AbilityUnlocked(string id) => Id = id;
    }

    /// <summary>EvolutionService was bound to a new or loaded save.</summary>
    public readonly struct GameLoaded { }

    /// <summary>A trait was bought, equipped or unequipped: Stats changed.</summary>
    public readonly struct TraitsChanged { }

    /// <summary>Biomass bought a heart cell; <see cref="NewMax"/> is the new max health.</summary>
    public readonly struct HeartGained
    {
        public readonly int NewMax;

        public HeartGained(int newMax) => NewMax = newMax;
    }

    public readonly struct BiomassChanged { }

    public readonly struct DnaChanged { }
}

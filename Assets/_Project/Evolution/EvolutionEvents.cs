namespace Gene.Evolution
{
    public readonly struct AbilityUnlocked
    {
        public readonly string Id;

        public AbilityUnlocked(string id) => Id = id;
    }

    /// <summary>EvolutionService was bound to a new or loaded save.</summary>
    public readonly struct GameLoaded { }
}

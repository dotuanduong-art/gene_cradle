using System.Collections.Generic;
using Gene.Core;

namespace Gene.Evolution
{
    /// <summary>What the player has evolved. Pure C#; registered in Services by the Boot scene's GameSession.</summary>
    public sealed class EvolutionService
    {
        private readonly EventBus _bus;
        private readonly HashSet<string> _abilities = new();

        public EvolutionService(EventBus bus) => _bus = bus;

        /// <summary>Unlocked key-ability Ids (AbilityData.Id); saved as strings.</summary>
        public IReadOnlyCollection<string> Abilities => _abilities;

        public bool HasAbility(string id) => _abilities.Contains(id);

        /// <summary>Raises AbilityUnlocked the first time only.</summary>
        public void UnlockAbility(string id)
        {
            if (_abilities.Add(id)) _bus.Raise(new AbilityUnlocked(id));
        }
    }
}

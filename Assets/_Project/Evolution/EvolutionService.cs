using System.Collections.Generic;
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

        public EvolutionService(EventBus bus, SaveData data)
        {
            _bus = bus;
            Data = data;
        }

        public SaveData Data { get; private set; }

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
            _bus.Raise(new GameLoaded());
        }
    }
}

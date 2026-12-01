using Gene.Evolution;
using UnityEngine;

namespace Gene.Player
{
    /// <summary>
    /// A key ability (TDD §4): one component on the Player plus one AbilityData asset.
    /// PlayerAbilities keeps it disabled until EvolutionService says it is unlocked.
    /// </summary>
    public abstract class Ability : MonoBehaviour
    {
        [SerializeField] private AbilityData _data;

        public AbilityData Data => _data;
        protected PlayerController Player { get; private set; }

        public void Init(PlayerController player) => Player = player;
    }
}

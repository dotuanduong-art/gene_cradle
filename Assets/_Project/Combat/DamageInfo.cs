using UnityEngine;

namespace Gene.Combat
{
    /// <summary>One hit. Amount is on the target's scale (D09): damage scale for enemies, heart cells for the player.</summary>
    public readonly struct DamageInfo
    {
        public readonly int Amount;
        /// <summary>From attacker towards target; used for knockback.</summary>
        public readonly Vector2 Direction;

        public DamageInfo(int amount, Vector2 direction)
        {
            Amount = amount;
            Direction = direction;
        }
    }
}

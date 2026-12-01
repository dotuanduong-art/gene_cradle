using Gene.Combat;
using UnityEngine;

namespace Gene.Player
{
    /// <summary>What locomotion and abilities may touch on the player. Grows as systems arrive (TDD §4).</summary>
    public sealed class PlayerContext
    {
        public PlayerContext(BodyProfile profile, Rigidbody2D rb, Health health)
        {
            Profile = profile;
            Rb = rb;
            Health = health;
        }

        public BodyProfile Profile { get; }
        public Rigidbody2D Rb { get; }
        public Health Health { get; }
        /// <summary>Game time until which swimming leaves the velocity alone (a dash sets it).</summary>
        public float LocomotionPausedUntil { get; set; } = float.NegativeInfinity;
        public float DashingUntil { get; set; } = float.NegativeInfinity;
        /// <summary>Inside a microbial mat (Burrow): hidden from enemy senses.</summary>
        public bool IsBurrowed { get; set; }
        /// <summary>Trait effects, set by PlayerTraits. 1 / 0 / 0 = no effect.</summary>
        public float SpeedMultiplier { get; set; } = 1f;
        /// <summary>Replaces the profile bite damage when above 0.</summary>
        public int BiteDamageOverride { get; set; }
        /// <summary>Seconds added to dash invulnerability (not to the dash itself).</summary>
        public float DashInvulnBonus { get; set; }
    }
}

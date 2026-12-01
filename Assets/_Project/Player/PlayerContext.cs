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
    }
}

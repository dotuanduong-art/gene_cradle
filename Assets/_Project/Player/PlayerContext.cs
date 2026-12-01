using UnityEngine;

namespace Gene.Player
{
    /// <summary>What locomotion and abilities may touch on the player. Grows as systems arrive (TDD §4).</summary>
    public sealed class PlayerContext
    {
        public PlayerContext(BodyProfile profile, Rigidbody2D rb)
        {
            Profile = profile;
            Rb = rb;
        }

        public BodyProfile Profile { get; }
        public Rigidbody2D Rb { get; }
    }
}

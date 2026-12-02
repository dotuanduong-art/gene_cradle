using UnityEngine;

namespace Gene.Core
{
    // Raised by gameplay code so audio and visual effects can react without gameplay knowing about them (EventBus, D37).

    /// <summary>The player bit. <see cref="Hit"/>: the bite box touched something that can be hurt.</summary>
    public readonly struct PlayerBit
    {
        public readonly Vector2 Position, Direction;
        public readonly bool Hit;

        public PlayerBit(Vector2 position, Vector2 direction, bool hit)
        {
            Position = position;
            Direction = direction;
            Hit = hit;
        }
    }

    public readonly struct PlayerDashed
    {
        public readonly Vector2 Position, Direction;

        public PlayerDashed(Vector2 position, Vector2 direction)
        {
            Position = position;
            Direction = direction;
        }
    }

    /// <summary>The V1 background shadow started its pass.</summary>
    public readonly struct ShadowPassed { }

    /// <summary>A DNA spark flown from a dead enemy reached the player (the real DNA pickup is not a world object yet).</summary>
    public readonly struct DnaSparkArrived { }
}

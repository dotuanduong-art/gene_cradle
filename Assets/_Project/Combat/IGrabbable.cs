using UnityEngine;

namespace Gene.Combat
{
    /// <summary>
    /// Something a boss can seize and hold at its mouth (the player). Lives in Combat so bosses (Enemies) and the player (Player) need not know each other.
    /// </summary>
    public interface IGrabbable
    {
        bool IsHeld { get; }

        /// <summary>Starts a hold at <paramref name="mouth"/>; false when it cannot be caught now (dead, burrowed, dashing, already held).</summary>
        bool TryGrab(Transform mouth, int escapePresses);

        void Release();
    }
}

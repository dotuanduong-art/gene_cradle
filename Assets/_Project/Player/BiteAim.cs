using UnityEngine;

namespace Gene.Player
{
    /// <summary>D14: bite follows facing; holding up or down (even diagonally) bites up or down.</summary>
    public static class BiteAim
    {
        public static Vector2 Direction(Vector2 input, int facing) =>
            input.y > 0f ? Vector2.up : input.y < 0f ? Vector2.down : new Vector2(facing, 0f);
    }
}

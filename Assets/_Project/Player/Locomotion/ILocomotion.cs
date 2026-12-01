using UnityEngine;

namespace Gene.Player
{
    public interface ILocomotion
    {
        void Tick(PlayerContext ctx, Vector2 input, float dt);
    }
}

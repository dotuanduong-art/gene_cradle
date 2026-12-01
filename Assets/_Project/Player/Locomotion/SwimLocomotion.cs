using UnityEngine;

namespace Gene.Player
{
    public sealed class SwimLocomotion : ILocomotion
    {
        // Numbers are read from the profile every tick, so editing the asset during Play applies at once.
        public void Tick(PlayerContext ctx, Vector2 input, float dt)
        {
            var p = ctx.Profile;
            ctx.Rb.linearVelocity = SwimMotor.Step(ctx.Rb.linearVelocity, input, p.MaxSpeed * ctx.SpeedMultiplier, p.Acceleration, p.Deceleration, dt);
        }
    }
}

using UnityEngine;

namespace Gene.Player
{
    /// <summary>D34: no gravity in water, so the bounce sets Y outright and the velocity is held briefly before swimming resumes.</summary>
    public static class Pogo
    {
        public static Vector2 Bounce(Vector2 velocity, float bounceSpeed) => new(velocity.x, bounceSpeed);

        /// <summary>True while locomotion must leave the bounce velocity untouched.</summary>
        public static bool HoldsVelocity(float secondsSinceBounce, float noDecelTime) => secondsSinceBounce < noDecelTime;
    }
}

using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Hit and still alive: shuts its shell for IsoxysShellTime (invulnerable, standing still).</summary>
    public sealed class Isoxys : Enemy
    {
        private float _shutUntil;

        protected override void OnHit()
        {
            _shutUntil = Time.time + Rules.IsoxysShellTime;
            Health.GrantInvulnerability(Rules.IsoxysShellTime);
        }

        protected override void Steer(Vector2 desiredVelocity) => base.Steer(Time.time < _shutUntil ? Vector2.zero : desiredVelocity);
    }
}

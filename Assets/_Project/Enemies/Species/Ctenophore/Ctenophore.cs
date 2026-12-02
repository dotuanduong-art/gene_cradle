using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Comb jelly. Never attacks; the player can lead it (light puzzle, LDD_Ch1 6.3): within the lure radius it drifts towards the player and stops at the keep distance.</summary>
    public sealed class Ctenophore : Enemy
    {
        private readonly Senses _senses = new();

        protected override void TickPatrol()
        {
            if (!_senses.TryFindPlayer(Body.position, Rules.CtenophoreLureRadius, out var player))
            {
                base.TickPatrol();
                return;
            }
            Home = Body.position; // after the lure the patrol continues from here instead of snapping back
            var to = (Vector2)player.transform.position - Body.position;
            Steer(to.magnitude <= Rules.CtenophoreLureKeep ? Vector2.zero : to.normalized * Speed);
        }
    }
}

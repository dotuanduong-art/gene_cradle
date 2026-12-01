using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Spines on the back: blocks hits from above, and stabs upwards when the player is over it.</summary>
    public sealed class Hallucigenia : BottomCrawler
    {
        private const float FromAbove = -0.5f; // Direction.y below this = the hit comes down

        protected override void OnInit() => Health.Blocks = info => info.Direction.y < FromAbove;

        // The strike box sits above the body, so Reach is its half width.
        protected override bool InAttackRange(Hurtbox target) =>
            Melee && target.transform.position.y > Body.position.y && Mathf.Abs(target.transform.position.x - Body.position.x) <= Melee.Reach;
    }
}

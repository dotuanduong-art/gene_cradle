using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Base of the species that walk the sea floor: gravity on the prefab, steering only along x so gravity keeps the y velocity.</summary>
    public abstract class BottomCrawler : Enemy
    {
        protected override void Steer(Vector2 desiredVelocity) => base.Steer(new Vector2(desiredVelocity.x, Body.linearVelocity.y));
    }
}

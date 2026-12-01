using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Never chases: when it sees the player it curls up and only a hit from above (the pogo) gets through.</summary>
    public sealed class Trilobite : BottomCrawler
    {
        private const float FromAbove = -0.5f; // Direction.y at or below this = the hit comes down

        public bool IsCurled => State == EnemyState.Chase;

        protected override void OnInit() => Health.Blocks = info => IsCurled && info.Direction.y > FromAbove;

        protected override void TickChase() => Steer(Vector2.zero);
    }
}

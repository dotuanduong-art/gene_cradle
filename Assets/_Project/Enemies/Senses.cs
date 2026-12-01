using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>What an enemy can see: the nearest living, not hidden (Đào bùn) player body in range with no terrain in between.</summary>
    public sealed class Senses
    {
        private readonly Collider2D[] _hits = new Collider2D[16];
        private readonly RaycastHit2D[] _blocker = new RaycastHit2D[1];
        private ContactFilter2D _bodies;
        private ContactFilter2D _terrain;
        private bool _ready;

        public bool TryFindPlayer(Vector2 from, float range, out Hurtbox target)
        {
            target = null;
            if (range <= 0f) return false;
            if (!_ready) // layers are looked up on first use, not in a field initialiser (may run off the main thread)
            {
                _bodies.SetLayerMask(LayerMask.GetMask("PlayerBody"));
                _terrain.SetLayerMask(LayerMask.GetMask("Default"));
                _ready = true;
            }

            var count = Physics2D.OverlapCircle(from, range, _bodies, _hits);
            var best = float.MaxValue;
            for (var i = 0; i < count; i++)
            {
                if (!_hits[i].TryGetComponent(out Hurtbox hurtbox) || hurtbox.Hidden || hurtbox.Health.IsDead) continue;
                Vector2 at = _hits[i].bounds.center;
                var distance = (at - from).sqrMagnitude;
                if (distance >= best || Physics2D.Linecast(from, at, _terrain, _blocker) > 0) continue;
                best = distance;
                target = hurtbox;
            }
            return target;
        }
    }
}

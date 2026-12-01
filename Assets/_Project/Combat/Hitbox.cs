using System.Collections.Generic;
using UnityEngine;

namespace Gene.Combat
{
    /// <summary>
    /// Trigger box on an attack layer. <see cref="Strike"/> hits everything overlapping right now, once per target,
    /// so an attack never double-hits and needs no active window. What it can touch follows the layer collision matrix.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Hitbox : MonoBehaviour
    {
        private readonly List<Collider2D> _touched = new();
        private readonly HashSet<Health> _struck = new();
        private BoxCollider2D _box;

        /// <summary>Places the box (size via local scale; the collider is 1×1), damages every Hurtbox in it, returns all colliders touched.</summary>
        public IReadOnlyList<Collider2D> Strike(Vector2 localCenter, Vector2 size, DamageInfo info)
        {
            Touch(localCenter, size);
            _struck.Clear();
            foreach (var c in _touched)
                if (c.TryGetComponent(out Hurtbox hurtbox) && _struck.Add(hurtbox.Health))
                    hurtbox.Hit(info);
            return _touched;
        }

        /// <summary>Places the box like <see cref="Strike"/> and returns what it overlaps, without damaging anything (a grab).</summary>
        public IReadOnlyList<Collider2D> Touch(Vector2 localCenter, Vector2 size)
        {
            if (!_box) _box = GetComponent<BoxCollider2D>();
            transform.localPosition = localCenter;
            transform.localScale = new Vector3(size.x, size.y, 1f);
            Physics2D.SyncTransforms(); // the box moved this frame; physics must see it before the query

            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
            _box.Overlap(filter, _touched);
            return _touched;
        }
    }
}

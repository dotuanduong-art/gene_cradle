using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>A straight-flying shot (EnemyAttack layer): hurts the first Hurtbox it touches, breaks on terrain.</summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
    public sealed class Projectile : MonoBehaviour
    {
        private const float MaxTravel = 30f; // geometry: more than any arena is wide
        private Rigidbody2D _body;
        private Vector2 _start;
        private int _damage;
        private int _wallMask;

        public static Projectile Spawn(Vector2 at, Vector2 velocity, int damage, Sprite sprite, float radius)
        {
            var go = new GameObject("Projectile", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(CircleCollider2D), typeof(Projectile))
            {
                layer = LayerMask.NameToLayer("EnemyAttack"),
            };
            go.transform.position = at;
            go.GetComponent<SpriteRenderer>().sprite = sprite;
            var circle = go.GetComponent<CircleCollider2D>();
            circle.isTrigger = true;
            circle.radius = radius;
            var shot = go.GetComponent<Projectile>();
            shot._start = at; // Awake ran inside the constructor, before the move
            shot._damage = damage;
            shot._body.gravityScale = 0f;
            shot._body.linearVelocity = velocity;
            return shot;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            _wallMask = LayerMask.GetMask("Default");
        }

        private void FixedUpdate()
        {
            var step = _body.linearVelocity * Time.fixedDeltaTime;
            if (Physics2D.Raycast(_body.position, step.normalized, step.magnitude, _wallMask) || (_body.position - _start).magnitude > MaxTravel)
                Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent(out Hurtbox hurtbox)) return;
            hurtbox.Hit(new DamageInfo(_damage, _body.linearVelocity));
            Destroy(gameObject);
        }
    }
}

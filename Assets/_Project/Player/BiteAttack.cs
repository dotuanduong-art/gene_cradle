using Gene.Combat;
using Gene.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.Player
{
    /// <summary>Basic bite (T10). Numbers come from the BodyProfile each bite, so they can be tuned during Play.</summary>
    [RequireComponent(typeof(PlayerController))]
    public sealed class BiteAttack : MonoBehaviour
    {
        private const string BounceableTag = "Bounceable";

        [SerializeField] private InputActionReference _bite;
        [SerializeField] private Hitbox _hitbox;
        [SerializeField] private SpriteRenderer _visual;

        private PlayerController _controller;
        private CapsuleCollider2D _body;
        private float _readyAt;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _body = GetComponent<CapsuleCollider2D>();
        }

        private void OnEnable() => _bite.action.Enable();
        private void OnDisable() => _bite.action.Disable();

        private void Update()
        {
            if (_bite.action.WasPressedThisFrame())
                TryBite(BiteAim.Direction(_controller.MoveInput, _controller.Facing));
            _visual.enabled = Time.time < _readyAt; // placeholder: the bite box stays visible until the next bite is ready
        }

        private int BiteDamage(BodyProfile p) =>
            _controller.Context.BiteDamageOverride > 0 ? _controller.Context.BiteDamageOverride : p.BiteDamage;

        /// <summary>Bites in <paramref name="direction"/> (a unit axis). False while on cooldown.</summary>
        public bool TryBite(Vector2 direction)
        {
            if (Time.time < _readyAt) return false;
            var p = _controller.Profile;
            _readyAt = Time.time + p.BiteCooldown;

            // A range×range box just outside the body edge, on the bite side.
            var halfBody = Vector2.Scale(_body.size * 0.5f, new Vector2(Mathf.Abs(direction.x), Mathf.Abs(direction.y)));
            var center = _body.offset + direction * (halfBody.magnitude + p.BiteRange * 0.5f);
            var down = direction == Vector2.down;
            var touched = _hitbox.Strike(center, Vector2.one * p.BiteRange, new DamageInfo(down ? p.PogoDamage : BiteDamage(p), direction));

            var hit = false;
            foreach (var c in touched)
                if (c.TryGetComponent<Hurtbox>(out _)) hit = true;
            Services.Get<EventBus>().Raise(new PlayerBit(transform.TransformPoint(center), direction, hit));

            if (down)
                foreach (var c in touched)
                    if (c.CompareTag(BounceableTag) || c.TryGetComponent<Hurtbox>(out _))
                    {
                        _controller.Bounce();
                        break;
                    }
            return true;
        }
    }
}

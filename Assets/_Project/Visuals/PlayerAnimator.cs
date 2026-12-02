using Gene.Combat;
using Gene.Core;
using Gene.Player;
using UnityEngine;

namespace Gene.Visuals
{
    /// <summary>Picks the player's flipbook clip from gameplay state, tints on hurt and blinks while invulnerable. Never touches flipX (PlayerController owns it).</summary>
    public sealed class PlayerAnimator : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private SpriteFlipbook _book;
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private float _swimSpeed;
        [SerializeField] private float _hurtTime;
        [SerializeField] private float _biteTime;
        [SerializeField] private float _blinkHz;
        [SerializeField] private float _blinkAlpha;
        [SerializeField] private Color _hurtTint;

        private EventBus _bus;
        private Health _health;
        private float _hurtUntil = float.NegativeInfinity;
        private float _biteUntil = float.NegativeInfinity;
        private string _restart; // clip that must restart even if it is already the current one (a new hit during a Hurt clip)

        /// <summary>Priority: Die, Hurt, Bite, Dash, Swim, Idle.</summary>
        public static string Choose(bool dead, bool hurt, bool bite, bool dashing, bool moving)
        {
            if (dead) return "Die";
            if (hurt) return "Hurt";
            if (bite) return "Bite";
            if (dashing) return "Dash";
            return moving ? "Swim" : "Idle";
        }

        private void Start() // after Bootstrapper.Awake registered the bus
        {
            _bus = Services.Get<EventBus>();
            _health = _player.Context.Health;
            _bus.Subscribe<Damaged>(OnDamaged);
            _bus.Subscribe<PlayerBit>(OnBit);
        }

        private void OnDestroy()
        {
            _bus?.Unsubscribe<Damaged>(OnDamaged);
            _bus?.Unsubscribe<PlayerBit>(OnBit);
        }

        private void OnDamaged(Damaged e)
        {
            if (e.Target != _health) return;
            _hurtUntil = Time.time + _hurtTime;
            _restart = "Hurt";
        }

        private void OnBit(PlayerBit e)
        {
            _biteUntil = Time.time + _biteTime;
            _restart = "Bite";
        }

        private void Update()
        {
            var now = Time.time;
            var dead = _health.IsDead;
            var hurt = now < _hurtUntil;
            var moving = _player.Velocity.sqrMagnitude > _swimSpeed * _swimSpeed || _player.MoveInput != Vector2.zero;

            var clip = Choose(dead, hurt, now < _biteUntil, _player.IsDashing, moving);
            _book.Play(clip, clip == _restart);
            if (clip == _restart) _restart = null;

            var color = hurt && !dead ? _hurtTint : Color.white;
            if (!dead && _health.Model.IsInvulnerable(now) && Mathf.FloorToInt(Time.unscaledTime * _blinkHz * 2f) % 2 == 1)
                color.a = _blinkAlpha;
            _renderer.color = color;
        }
    }
}

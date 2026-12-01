using Gene.Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Health))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private BodyProfile _profile;
        [SerializeField] private InputActionReference _move;
        [SerializeField] private SpriteRenderer _sprite;

        private PlayerContext _ctx;
        private float _bouncedAt = float.NegativeInfinity;
        private readonly ILocomotion _locomotion = new SwimLocomotion(); // only Medium.Water exists in chapter 1

        public BodyProfile Profile => _profile;
        public PlayerContext Context => _ctx;
        public bool IsDashing => Time.time < _ctx.DashingUntil;
        public Vector2 Velocity => _ctx?.Rb.linearVelocity ?? Vector2.zero;
        /// <summary>Move value after the Input System's stick deadzone.</summary>
        public Vector2 MoveInput { get; private set; }
        /// <summary>+1 right, -1 left.</summary>
        public int Facing => _sprite.flipX ? -1 : 1;

        private void Awake()
        {
            var health = GetComponent<Health>();
            _ctx = new PlayerContext(_profile, GetComponent<Rigidbody2D>(), health);
            health.Init(_profile.BaseHealth, _profile.HurtInvulnTime, _profile.KnockbackSpeed);
        }
        private void OnEnable() => _move.action.Enable();
        private void OnDisable() => _move.action.Disable();

        private void Update()
        {
            MoveInput = _move.action.ReadValue<Vector2>();
            if (MoveInput.x != 0f) _sprite.flipX = MoveInput.x < 0f; // PH_Player faces right
        }

        private void FixedUpdate()
        {
            if (Pogo.HoldsVelocity(Time.time - _bouncedAt, _profile.PogoNoDecelTime)) return;
            if (Time.time < _ctx.LocomotionPausedUntil) return;
            _locomotion.Tick(_ctx, MoveInput, Time.fixedDeltaTime);
        }

        /// <summary>Pogo (T13): Y velocity set to the bounce speed, then held for PogoNoDecelTime.</summary>
        public void Bounce()
        {
            _ctx.Rb.linearVelocity = Pogo.Bounce(_ctx.Rb.linearVelocity, _profile.PogoBounceSpeed);
            _bouncedAt = Time.time;
        }
    }
}

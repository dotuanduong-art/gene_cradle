using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        [SerializeField] private BodyProfile _profile;
        [SerializeField] private InputActionReference _move;
        [SerializeField] private SpriteRenderer _sprite;

        private PlayerContext _ctx;
        private readonly ILocomotion _locomotion = new SwimLocomotion(); // only Medium.Water exists in chapter 1

        public BodyProfile Profile => _profile;
        public Vector2 Velocity => _ctx?.Rb.linearVelocity ?? Vector2.zero;
        /// <summary>Move value after the Input System's stick deadzone.</summary>
        public Vector2 MoveInput { get; private set; }

        private void Awake() => _ctx = new PlayerContext(_profile, GetComponent<Rigidbody2D>());
        private void OnEnable() => _move.action.Enable();
        private void OnDisable() => _move.action.Disable();

        private void Update()
        {
            MoveInput = _move.action.ReadValue<Vector2>();
            if (MoveInput.x != 0f) _sprite.flipX = MoveInput.x < 0f; // PH_Player faces right
        }

        private void FixedUpdate() => _locomotion.Tick(_ctx, MoveInput, Time.fixedDeltaTime);
    }
}

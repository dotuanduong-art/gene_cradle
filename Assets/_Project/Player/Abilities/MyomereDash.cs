using Gene.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Gene.Player
{
    /// <summary>Bứt cơ: dash at Power unit/s for Duration seconds, invulnerable meanwhile (D23, D24); Cooldown counts from the start.</summary>
    public sealed class MyomereDash : Ability
    {
        [SerializeField] private InputActionReference _dash;
        private float _readyAt;

        private void OnEnable() => _dash.action.Enable();
        private void OnDisable() => _dash.action.Disable();

        private void Update()
        {
            if (_dash.action.WasPressedThisFrame()) TryDash();
        }

        /// <summary>Dashes along the move input, or facing when there is none. False while on cooldown.</summary>
        public bool TryDash()
        {
            if (Time.time < _readyAt) return false;
            var input = Player.MoveInput;
            var direction = input == Vector2.zero ? new Vector2(Player.Facing, 0f) : input.normalized;

            var ctx = Player.Context;
            var until = Time.time + Data.Duration;
            ctx.Rb.linearVelocity = direction * Data.Power;
            ctx.DashingUntil = until;
            ctx.LocomotionPausedUntil = until;
            ctx.Health.GrantInvulnerability(Data.Duration + ctx.DashInvulnBonus);
            _readyAt = Time.time + Data.Cooldown;
            Services.Get<EventBus>().Raise(new PlayerDashed(transform.position, direction));
            return true;
        }
    }
}

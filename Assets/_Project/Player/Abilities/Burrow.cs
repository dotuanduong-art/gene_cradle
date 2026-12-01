using System.Collections.Generic;
using Gene.Combat;
using UnityEngine;

namespace Gene.Player
{
    /// <summary>
    /// Đào bùn: pushing into an IBurrowable collider lets the player pass through it at most Power unit/s,
    /// hidden while inside. Cooldown counts from leaving the mat.
    /// </summary>
    [DefaultExecutionOrder(100)] // the speed cap runs after PlayerController's swim step
    public sealed class Burrow : Ability
    {
        private const float IntoSurface = 0.5f; // input must point at least ~60° into the mat
        private const float ExitGap = 0.1f;     // units clear of the mat before collision comes back

        private readonly List<Collider2D> _mats = new();
        private Collider2D _body;
        private Hurtbox _hurtbox;
        private float _readyAt;

        private void Awake()
        {
            _body = GetComponent<CapsuleCollider2D>();
            _hurtbox = GetComponent<Hurtbox>();
        }

        private void OnCollisionStay2D(Collision2D collision) // sent to disabled components too
        {
            if (!enabled || Time.time < _readyAt || !collision.collider.TryGetComponent<IBurrowable>(out _)) return;
            var into = -collision.GetContact(0).normal;
            if (Vector2.Dot(Player.MoveInput.normalized, into) < IntoSurface) return;

            Physics2D.IgnoreCollision(_body, collision.collider, true);
            _mats.Add(collision.collider);
            SetBurrowed(true);
        }

        private void FixedUpdate()
        {
            for (var i = _mats.Count - 1; i >= 0; i--)
            {
                if (_mats[i] && Physics2D.Distance(_body, _mats[i]).distance < ExitGap) continue;
                Release(_mats[i]);
                _mats.RemoveAt(i);
                if (_mats.Count == 0) _readyAt = Time.time + Data.Cooldown;
            }
            SetBurrowed(_mats.Count > 0);

            var rb = Player.Context.Rb;
            if (_mats.Count > 0) rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, Data.Power);
        }

        private void OnDisable()
        {
            foreach (var mat in _mats) Release(mat);
            _mats.Clear();
            if (Player) SetBurrowed(false);
        }

        private void SetBurrowed(bool burrowed)
        {
            Player.Context.IsBurrowed = burrowed;
            if (_hurtbox) _hurtbox.Hidden = burrowed; // enemies stop seeing the player
        }

        private void Release(Collider2D mat)
        {
            if (mat) Physics2D.IgnoreCollision(_body, mat, false);
        }
    }
}

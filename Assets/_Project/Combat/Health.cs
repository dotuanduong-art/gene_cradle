using Gene.Core;
using UnityEngine;

namespace Gene.Combat
{
    /// <summary>Thin wrapper over <see cref="HealthModel"/>: knockback and Damaged/Died events. The owner calls Init with its data.</summary>
    public sealed class Health : MonoBehaviour
    {
        private Rigidbody2D _body;
        private float _knockbackSpeed;

        public HealthModel Model { get; private set; }
        public int Current => Model.Current;
        public int Max => Model.Max;
        public bool IsDead => Model.IsDead;
        /// <summary>When set and it returns true for a hit, the hit is stopped completely: no damage, no push, no Damaged (Blocked is raised).</summary>
        public System.Func<DamageInfo, bool> Blocks { get; set; }
        /// <summary>Multiplier on incoming damage; 1 = off (identity). The assist option sets it on the player only.</summary>
        public float DamageScale { get; set; } = 1f;

        public void Init(int max, float invulnTime, float knockbackSpeed)
        {
            Model = new HealthModel(max, invulnTime);
            _knockbackSpeed = knockbackSpeed;
            TryGetComponent(out _body);
        }

        public void GrantInvulnerability(float seconds) => Model.GrantInvulnerability(Time.time + seconds);

        public void RaiseMax(int by) => Model.RaiseMax(by);

        public void TakeDamage(DamageInfo info)
        {
            if (Blocks != null && Blocks(info))
            {
                Services.Get<EventBus>().Raise(new Blocked(this, info));
                return;
            }

            var result = Model.TakeDamage(DamageScale < 1f ? HealthModel.Scale(info.Amount, DamageScale) : info.Amount, Time.time);
            if (result == HitResult.Ignored) return;

            if (_body && _knockbackSpeed > 0f && info.Direction != Vector2.zero && _body.bodyType == RigidbodyType2D.Dynamic) // no direction (suffocation): no push
                _body.linearVelocity = info.Direction.normalized * _knockbackSpeed;

            var bus = Services.Get<EventBus>();
            bus.Raise(new Damaged(this, info));
            if (result == HitResult.Killed) bus.Raise(new Died(this));
        }
    }
}

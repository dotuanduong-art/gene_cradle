using UnityEngine;

namespace Gene.Combat
{
    public enum HitResult { Ignored, Damaged, Killed }

    /// <summary>Pure health rules: damage, armor (never below 1), invulnerability after a hit, death once.</summary>
    public sealed class HealthModel
    {
        private readonly float _invulnTime;

        public HealthModel(int max, float invulnTime)
        {
            Max = max;
            Current = max;
            _invulnTime = invulnTime;
        }

        public int Max { get; private set; }
        public int Current { get; private set; }
        /// <summary>Flat reduction, e.g. the Vỏ khoáng trait.</summary>
        public int Armor { get; set; }
        public float InvulnerableUntil { get; private set; } = float.NegativeInfinity;
        public bool IsDead => Current <= 0;

        /// <summary>Damage after an assist multiplier: rounded up, never below 1 (a hit always hurts).</summary>
        public static int Scale(int amount, float scale) => Mathf.Max(1, Mathf.CeilToInt(amount * scale));

        public bool IsInvulnerable(float now) => now < InvulnerableUntil;

        /// <summary>A heart cell was gained: the new cell comes filled. A dead model stays dead.</summary>
        public void RaiseMax(int by)
        {
            Max += by;
            if (!IsDead) Current += by;
        }

        /// <summary>E.g. a dash. Never shortens invulnerability already running.</summary>
        public void GrantInvulnerability(float until) => InvulnerableUntil = Mathf.Max(InvulnerableUntil, until);

        public HitResult TakeDamage(int amount, float now)
        {
            if (IsDead || IsInvulnerable(now)) return HitResult.Ignored;
            Current = Mathf.Max(0, Current - Mathf.Max(1, amount - Armor));
            InvulnerableUntil = now + _invulnTime;
            return IsDead ? HitResult.Killed : HitResult.Damaged;
        }
    }
}

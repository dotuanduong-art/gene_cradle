using System.Collections;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>
    /// Mini-boss V1 (LDD §6): head-shield charges across a flat arena, alternating with digging up a spray of pebbles.
    /// Below half health the charge comes twice, the second straight back (dash against it).
    /// </summary>
    public sealed class Hurdia : Boss
    {
        private const float SpreadDegrees = 25f; // geometry: pebble fan half-angle

        [SerializeField] private float _arenaWidth;   // geometry: the longest charge
        [SerializeField] private Sprite _pebbleSprite;
        [SerializeField] private float _pebbleRadius; // geometry

        private bool _digNext;

        protected override IEnumerator Act()
        {
            if (_digNext) yield return Dig();
            else if (Phase >= 2) yield return DoubleCharge();
            else yield return ChargeOnce(Attack("hurdia_charge"));
            _digNext = !_digNext;
        }

        private IEnumerator ChargeOnce(BossAttack attack)
        {
            yield return Telegraph(attack);
            yield return Charge(new Vector2(Mathf.Sign(ToTarget.x), 0f), attack, _arenaWidth);
        }

        private IEnumerator DoubleCharge()
        {
            var attack = Attack("hurdia_double_charge");
            yield return ChargeOnce(attack);
            yield return ChargeOnce(attack);
        }

        private IEnumerator Dig()
        {
            var attack = Attack("hurdia_dig");
            yield return Telegraph(attack);
            var count = BossRules.HurdiaPebbleCount;
            var aim = ToTarget.normalized;
            for (var i = 0; i < count; i++)
            {
                var t = count == 1 ? 0f : Mathf.Lerp(-SpreadDegrees, SpreadDegrees, i / (count - 1f));
                var dir = (Vector2)(Quaternion.Euler(0f, 0f, t) * aim);
                Projectile.Spawn(Body.position, dir * BossRules.HurdiaPebbleSpeed, attack.Damage, _pebbleSprite, _pebbleRadius);
            }
        }
    }
}

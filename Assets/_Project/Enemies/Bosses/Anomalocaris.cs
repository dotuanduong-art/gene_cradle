using System.Collections;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>
    /// Chapter 1 boss (LDD §7), three phases that each alternate two patterns:
    /// 1 hunts (charge across the arena / claw sweep); 2 darkens the arena (strike from the dark / grab to the mouth);
    /// 3 is desperate (three charges, lost while the player is burrowed / chase down into the low-oxygen zone, where it tires
    /// after BossRules.AnomalocarisOxygenTime and is stunned).
    /// </summary>
    public sealed class Anomalocaris : Boss
    {
        [SerializeField] private float _arenaWidth;     // geometry: the longest charge
        [SerializeField] private Transform _mouth;
        [SerializeField] private Vector2 _clawCenter;   // geometry, facing right
        [SerializeField] private Vector2 _clawSize;
        [SerializeField] private Vector2 _grabCenter;
        [SerializeField] private Vector2 _grabSize;
        [SerializeField] private GameObject _darkness;  // scene reference: the arena's dark zone, on in phase 2
        [SerializeField] private Transform _hypoxiaLine; // scene reference: below its y is the low-oxygen zone

        private bool _second;

        protected override void OnPhase(int phase)
        {
            if (_darkness) _darkness.SetActive(phase == 2); // the mud settles in phase 3 so burrowing and the chase can be seen
        }

        protected override IEnumerator Act()
        {
            var second = _second;
            _second = !_second; // before the pattern: a stun cuts the pattern short and must not make it repeat
            switch (Phase)
            {
                case 1: yield return second ? Claw(Attack("anomalocaris_claw_sweep")) : ChargeAcross(Attack("anomalocaris_charge")); break;
                case 2:
                    if (second) yield return Claw(Attack("anomalocaris_dark_strike"));
                    else
                    {
                        var grab = Attack("anomalocaris_grab");
                        yield return Approach(_grabCenter.x, BossRules.ApproachTimeout, Data.Speed);
                        yield return Telegraph(grab);
                        yield return Grab(grab, _grabCenter, _grabSize, _mouth);
                    }
                    break;
                default: yield return second ? OxygenChase() : TripleCharge(); break;
            }
        }

        private IEnumerator ChargeAcross(BossAttack attack)
        {
            yield return Telegraph(attack);
            yield return Charge(ToTarget, attack, _arenaWidth);
        }

        private IEnumerator Claw(BossAttack attack)
        {
            yield return Approach(_clawCenter.x, BossRules.ApproachTimeout, Data.Speed);
            yield return Telegraph(attack);
            Strike(attack, _clawCenter, _clawSize);
        }

        private IEnumerator TripleCharge()
        {
            var attack = Attack("anomalocaris_triple_charge");
            for (var i = 0; i < 3; i++)
            {
                if (Target.Hidden) yield break; // lost the burrowed player: stands still searching (the loop's Recovery pause)
                yield return ChargeAcross(attack);
            }
        }

        private IEnumerator OxygenChase()
        {
            var limit = BossRules.AnomalocarisOxygenTime;
            float below = 0f, above = 0f;
            while (above < limit) // gives up once it has chased that long without following the player down
            {
                if (Target.Hidden) Halt();
                else
                {
                    Face(ToTarget.x);
                    Body.linearVelocity = ToTarget.normalized * Data.Speed;
                }
                yield return new WaitForFixedUpdate();
                if (!_hypoxiaLine || Body.position.y >= _hypoxiaLine.position.y) above += Time.fixedDeltaTime;
                else if ((below += Time.fixedDeltaTime) >= limit)
                {
                    Stun(Rules.StunTime); // exhausted; restarts the loop, ending this coroutine
                    yield break;
                }
            }
            Halt();
        }
    }
}

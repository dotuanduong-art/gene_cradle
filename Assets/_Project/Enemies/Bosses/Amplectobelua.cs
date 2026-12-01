using System.Collections;
using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>
    /// Mini-boss pair V4, Rạn Tối (LDD §6): each one charges straight at the player, so the two cross from both sides.
    /// When its partner dies the survivor is enraged: shorter windup (Boss.csv "amplectobelua_enrage") and faster charges.
    /// </summary>
    public sealed class Amplectobelua : Boss
    {
        [SerializeField] private Amplectobelua _partner; // scene reference: the other one in the arena
        [SerializeField] private float _arenaWidth;      // geometry: the longest charge

        private Health _partnerHealth;

        private bool Enraged => _partnerHealth && _partnerHealth.IsDead;

        protected override void Awake()
        {
            base.Awake();
            if (_partner) _partnerHealth = _partner.GetComponent<Health>();
        }

        protected override IEnumerator Act()
        {
            var attack = Attack(Enraged ? "amplectobelua_enrage" : "amplectobelua_cross");
            yield return Telegraph(attack);
            yield return Charge(ToTarget, attack, _arenaWidth, Enraged ? BossRules.AmplectobeluaEnrageSpeed : 1f);
        }
    }
}

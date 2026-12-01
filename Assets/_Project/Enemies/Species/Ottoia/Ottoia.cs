using Gene.Combat;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Lies hidden in the mud. Player in range: mud bubbles (windup), then it shows itself and bites downwards (a pull); hidden again afterwards.</summary>
    public sealed class Ottoia : Enemy
    {
        [SerializeField] private GameObject _bubbles;
        private SpriteRenderer _sprite;
        private Collider2D _body;

        public bool IsHidden { get; private set; }

        protected override void OnInit()
        {
            _sprite = GetComponent<SpriteRenderer>();
            _body = GetComponent<Collider2D>();
            Show(false);
        }

        protected override void OnEnterState(EnemyState state)
        {
            if (state == EnemyState.Windup) _bubbles.SetActive(true);
            else if (state == EnemyState.Attack) Show(true);
            else if (state != EnemyState.Recover) Show(false);
        }

        // Detect range is the trigger range, so seeing the player is enough.
        protected override bool InAttackRange(Hurtbox target) => true;

        protected override void PerformAttack() => Melee.Strike(Vector2.down);

        private void Show(bool visible)
        {
            IsHidden = !visible;
            _sprite.enabled = visible;
            _body.enabled = visible;
            _bubbles.SetActive(false);
        }
    }
}

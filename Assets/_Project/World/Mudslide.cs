using System.Collections.Generic;
using Gene.Combat;
using Gene.Core;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    public readonly struct MudslideStarted { }

    public readonly struct MudslideEnded { }

    /// <summary>
    /// V3 escape: the player entering this trigger sets the mud front (<c>_wall</c>, a trigger box on the EnemyAttack layer) moving along
    /// <c>_direction</c> at MudslideSpeed until its local x reaches <c>_endX</c>. The front hurts (CombatRules.EnvDamage) and pushes along the direction;
    /// the player's invulnerability spaces repeated hits. Runs once per room load.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class Mudslide : MonoBehaviour
    {
        [SerializeField] private WorldRules _rules;
        [SerializeField] private CombatRules _combat;
        [SerializeField] private Transform _wall;
        [SerializeField] private float _endX; // geometry: x in this transform's local space where the front stops
        [SerializeField] private Vector2 _direction; // geometry: unit, usually (1,0)

        private readonly List<Collider2D> _touching = new();
        private Collider2D _wallCollider;
        private bool _running, _done;

        private void Awake() => _wallCollider = _wall.GetComponent<Collider2D>();

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (_running || _done || !rb || !rb.TryGetComponent<PlayerController>(out _)) return;
            _running = true;
            Services.Get<EventBus>().Raise(new MudslideStarted());
        }

        private void FixedUpdate()
        {
            if (!_running) return;
            var position = _wall.localPosition + (Vector3)(_direction * (_rules.MudslideSpeed * Time.fixedDeltaTime));
            var finished = _direction.x >= 0f ? position.x >= _endX : position.x <= _endX;
            if (finished) position.x = _endX;
            _wall.localPosition = position;
            Hurt();
            if (!finished) return;
            _running = false;
            _done = true;
            Services.Get<EventBus>().Raise(new MudslideEnded());
        }

        private void Hurt()
        {
            _wallCollider.Overlap(new ContactFilter2D { useTriggers = true }, _touching);
            foreach (var c in _touching)
                if (c.attachedRigidbody is { } rb && rb.TryGetComponent<PlayerController>(out _) && rb.TryGetComponent(out Hurtbox hurtbox))
                    hurtbox.Hit(new DamageInfo(_combat.EnvDamage, _direction));
        }
    }
}

using Gene.Combat;
using Gene.Core;
using UnityEngine;

namespace Gene.Enemies
{
    public enum EnemyState { Idle, Patrol, Chase, Windup, Attack, Recover, Stunned, Dead }

    /// <summary>
    /// Base of every species (D46): an enum state machine with virtual hooks. Numbers come from EnemyData and EnemyRules.
    /// Windup and Recover never steer; a hit stops steering for KnockbackTime so the push shows.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(Hurtbox))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData _data;
        [SerializeField] private EnemyRules _rules;
        [SerializeField] private float _patrolRadius; // prefab geometry: how far from Home the default patrol goes; 0 = stand still

        private readonly Senses _senses = new();
        private Health _health;
        private MeleeAttack _melee;
        private SpriteRenderer _sprite;
        private FlockAgent _flock;
        private EventBus _bus;
        private Vector2 _lastSeenAt;
        private float _lastSeenTime;
        private float _stateUntil;
        private float _knockUntil;
        private float _patrolSide = 1f;
        private int _dazed;

        public EnemyState State { get; private set; }
        public EnemyData Data => _data;
        /// <summary>The player body last seen; cleared LoseTargetTime after it was lost.</summary>
        public Hurtbox Target { get; private set; }
        public Vector2 Home { get; private set; }
        protected Rigidbody2D Body { get; private set; }
        protected float Speed => _data.Speed;
        protected EnemyRules Rules => _rules;
        protected Health Health => _health;
        protected MeleeAttack Melee => _melee;

        private EnemyState Rest => _patrolRadius > 0f || _flock ? EnemyState.Patrol : EnemyState.Idle;

        private void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            _health = GetComponent<Health>();
            TryGetComponent(out _melee);
            TryGetComponent(out _sprite);
            TryGetComponent(out _flock);
            _health.Init(_data.MaxHealth, 0f, _rules.KnockbackSpeed * _data.KnockbackFactor);
            Home = Body.position;
            State = Rest;
            OnInit();
        }

        private void OnEnable()
        {
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<Damaged>(OnDamaged);
            _bus.Subscribe<Died>(OnDied);
        }

        private void OnDisable()
        {
            _bus?.Unsubscribe<Damaged>(OnDamaged);
            _bus?.Unsubscribe<Died>(OnDied);
        }

        private void OnDamaged(Damaged e)
        {
            if (e.Target != _health || State == EnemyState.Dead) return;
            _knockUntil = Time.time + _rules.KnockbackTime;
            OnHit();
            if (_data.StunThreshold <= 0 || State == EnemyState.Stunned) return; // no stun-lock: hits while stunned don't count (D46)
            _dazed += e.Info.Amount;
            if (_dazed < _data.StunThreshold) return;
            _dazed = 0;
            Enter(EnemyState.Stunned);
        }

        private void OnDied(Died e)
        {
            if (e.Target != _health || State == EnemyState.Dead) return;
            Enter(EnemyState.Dead);
            _bus.Raise(new EnemyKilled(_data));
            gameObject.SetActive(false);
        }

        private void FixedUpdate()
        {
            if (State == EnemyState.Dead) return;
            if (State == EnemyState.Stunned)
            {
                Steer(Vector2.zero);
                if (Time.time >= _stateUntil) Enter(Resume());
                return;
            }

            var seen = _senses.TryFindPlayer(Body.position, _data.DetectRange, out var found);
            if (seen)
            {
                Target = found;
                _lastSeenAt = found.transform.position;
                _lastSeenTime = Time.time;
            }
            else if (Target && Time.time - _lastSeenTime > _rules.LoseTargetTime) Target = null;

            switch (State)
            {
                case EnemyState.Idle:
                case EnemyState.Patrol:
                    if (seen) Enter(EnemyState.Chase);
                    else Drive(false);
                    break;
                case EnemyState.Chase:
                    if (!Target) Enter(Rest);
                    else if (seen && InAttackRange(Target)) Enter(EnemyState.Windup);
                    else Drive(seen);
                    break;
                case EnemyState.Windup:
                    Steer(Vector2.zero);
                    if (Time.time < _stateUntil) break;
                    Enter(EnemyState.Attack);
                    PerformAttack();
                    break;
                case EnemyState.Attack:
                    Enter(EnemyState.Recover);
                    break;
                case EnemyState.Recover:
                    Steer(Vector2.zero);
                    if (Time.time >= _stateUntil) Enter(Resume());
                    break;
            }
            if (_sprite && Mathf.Abs(Body.linearVelocity.x) > 0.01f) _sprite.flipX = Body.linearVelocity.x < 0f;
        }

        private EnemyState Resume() => Target ? EnemyState.Chase : Rest;

        private void Enter(EnemyState next)
        {
            State = next;
            if (next == EnemyState.Windup) _stateUntil = Time.time + _data.Windup;
            else if (next == EnemyState.Recover) _stateUntil = Time.time + _data.Recovery;
            else if (next == EnemyState.Stunned) _stateUntil = Time.time + _rules.StunTime;
            OnEnterState(next);
        }

        // A flock member follows its flock heading; with nobody to react to (or no flock) the species hook steers.
        private void Drive(bool seen)
        {
            if (_flock && _flock.TrySteer(seen, _lastSeenAt, out var heading))
            {
                Steer(heading.normalized * Speed);
                return;
            }
            if (State == EnemyState.Idle) TickIdle();
            else if (State == EnemyState.Patrol) TickPatrol();
            else TickChase();
        }

        /// <summary>Sets the velocity, except while the last hit is still pushing the enemy.</summary>
        protected virtual void Steer(Vector2 desiredVelocity)
        {
            if (Time.time < _knockUntil) return;
            Body.linearVelocity = desiredVelocity;
        }

        /// <summary>End of Awake: Health is ready, so a species can set Health.Blocks, armor and so on.</summary>
        protected virtual void OnInit() { }

        /// <summary>A hit that damaged this enemy (it may still be alive).</summary>
        protected virtual void OnHit() { }

        protected virtual void OnEnterState(EnemyState state) { }

        protected virtual void TickIdle() => Steer(Vector2.zero);

        /// <summary>Default: swim back and forth along x within the patrol radius of Home.</summary>
        protected virtual void TickPatrol()
        {
            if (_patrolRadius <= 0f)
            {
                Steer(Vector2.zero);
                return;
            }
            var offset = Body.position.x - Home.x;
            if (Mathf.Abs(offset) >= _patrolRadius) _patrolSide = -Mathf.Sign(offset);
            Steer(new Vector2(_patrolSide * Speed, 0f));
        }

        protected virtual void TickChase()
        {
            var to = _lastSeenAt - Body.position;
            // Within one step of the last seen spot: wait there instead of jittering across it.
            Steer(to.magnitude <= Speed * Time.fixedDeltaTime ? Vector2.zero : to.normalized * Speed);
        }

        /// <summary>Default: the target is within the reach of the species' MeleeAttack (false without one).</summary>
        protected virtual bool InAttackRange(Hurtbox target) => _melee && Vector2.Distance(Body.position, target.transform.position) <= _melee.Reach;

        /// <summary>Default: strike with the species' MeleeAttack, if it has one.</summary>
        protected virtual void PerformAttack()
        {
            if (_melee) _melee.Strike((_lastSeenAt - Body.position).normalized);
        }
    }
}

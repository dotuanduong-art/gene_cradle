using System.Collections;
using System.Linq;
using Gene.Combat;
using Gene.Core;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>
    /// Base of the bosses (TDD §6, D48): a coroutine loop of attack patterns. Each pattern is a Boss.csv row (windup, damage);
    /// the phase rises as health falls past the rows' "Từ % máu". A BossArena engages the boss; dying raises EnemyKilled for the drops.
    /// Stun (EnemyData threshold, EnemyRules time) interrupts the current pattern.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Health), typeof(Hurtbox))]
    public abstract class Boss : MonoBehaviour
    {
        private static readonly Color Danger = new(0.851f, 0.263f, 0.294f); // #D9434B, the shared "attack coming" colour (Art Bible §3)

        [SerializeField] private EnemyData _data;
        [SerializeField] private EnemyRules _rules;
        [SerializeField] private BossRules _bossRules;
        [SerializeField] private BossAttack[] _attacks;
        [SerializeField] private Hitbox _hitbox;   // EnemyAttack child used by every strike, charge and grab
        [SerializeField] private Vector2 _bodySize; // prefab geometry: the box a charge hits with

        private SpriteRenderer _sprite;
        private Color _baseColor;
        private EventBus _bus;
        private Coroutine _running;
        private IGrabbable _held;
        private float _stunnedUntil;
        private int _dazed;
        private int _wallMask;

        public EnemyData Data => _data;
        public Hurtbox Target { get; private set; }
        public int Phase { get; private set; } = 1;
        public bool IsEngaged => _running != null;
        /// <summary>For the HUD boss bar.</summary>
        public Health Vitals => Health;
        public bool IsStunned => Time.time < _stunnedUntil;
        protected Rigidbody2D Body { get; private set; }
        protected Health Health { get; private set; }
        protected EnemyRules Rules => _rules;
        protected BossRules BossRules => _bossRules;
        protected Vector2 ToTarget => Target ? (Vector2)Target.transform.position - Body.position : Vector2.zero;
        protected float FacingSign => _sprite && _sprite.flipX ? -1f : 1f;

        protected virtual void Awake()
        {
            Body = GetComponent<Rigidbody2D>();
            Health = GetComponent<Health>();
            TryGetComponent(out _sprite);
            if (_sprite) _baseColor = _sprite.color;
            Health.Init(_data.MaxHealth, 0f, _rules.KnockbackSpeed * _data.KnockbackFactor);
            _wallMask = LayerMask.GetMask("Default");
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
            ReleaseHeld();
            _running = null; // disabling stopped the loop: a later Engage restarts it
        }

        /// <summary>Starts the fight (BossArena); later calls only update the target.</summary>
        public void Engage(Hurtbox target)
        {
            Target = target;
            if (_running != null) return;
            _running = StartCoroutine(Run());
            _bus.Raise(new BossEngaged(this));
        }

        /// <summary>Health fractions where a later phase starts (event-started phases, negative, are left out); the HUD draws a tick at each.</summary>
        public float[] PhaseThresholds() => _attacks.Where(a => a.FromHealth > 0f && a.FromHealth < 1f).Select(a => a.FromHealth).Distinct().ToArray();

        private IEnumerator Run()
        {
            while (true)
            {
                while (IsStunned)
                {
                    Halt();
                    yield return new WaitForFixedUpdate();
                }
                yield return Act();
                yield return Pause(_data.Recovery);
            }
        }

        /// <summary>One attack pattern of the current phase, windup included.</summary>
        protected abstract IEnumerator Act();

        /// <summary>The health fell into a new phase (Boss.csv "Từ % máu").</summary>
        protected virtual void OnPhase(int phase) { }

        private void OnDamaged(Damaged e)
        {
            if (e.Target != Health || Health.IsDead) return;
            var fraction = (float)Health.Current / Health.Max;
            var phase = _attacks.Where(a => a.FromHealth >= fraction).Select(a => a.Phase).DefaultIfEmpty(1).Max();
            if (phase > Phase)
            {
                Phase = phase;
                OnPhase(phase);
            }
            if (_data.StunThreshold <= 0 || IsStunned) return; // no stun-lock (D46)
            _dazed += e.Info.Amount;
            if (_dazed < _data.StunThreshold) return;
            _dazed = 0;
            Stun(_rules.StunTime);
        }

        /// <summary>Interrupts the current pattern; the loop resumes after <paramref name="seconds"/>.</summary>
        protected void Stun(float seconds)
        {
            _stunnedUntil = Time.time + seconds;
            Interrupt();
            if (_running != null) _running = StartCoroutine(Run());
        }

        private void Interrupt()
        {
            if (_running != null) StopCoroutine(_running);
            ReleaseHeld();
            if (_sprite) _sprite.color = _baseColor;
            Halt();
        }

        private void OnDied(Died e)
        {
            if (e.Target != Health) return;
            Interrupt();
            _running = null;
            _bus.Raise(new EnemyKilled(_data));
            gameObject.SetActive(false);
        }

        protected BossAttack Attack(string id) => _attacks.First(a => a.Id == id);

        protected void Halt() => Body.linearVelocity = new Vector2(0f, Body.gravityScale > 0f ? Body.linearVelocity.y : 0f);

        protected void Face(float x)
        {
            if (_sprite && x != 0f) _sprite.flipX = x < 0f;
        }

        protected IEnumerator Pause(float seconds)
        {
            var end = Time.time + seconds;
            while (Time.time < end)
            {
                Halt();
                yield return new WaitForFixedUpdate();
            }
        }

        /// <summary>Stops and glows the danger colour for the attack's windup.</summary>
        protected IEnumerator Telegraph(BossAttack attack)
        {
            Face(ToTarget.x);
            if (_sprite) _sprite.color = Danger;
            yield return Pause(attack.Windup);
            if (_sprite) _sprite.color = _baseColor;
        }

        /// <summary>Swims toward the target until within <paramref name="distance"/> or <paramref name="timeout"/>.</summary>
        protected IEnumerator Approach(float distance, float timeout, float speed)
        {
            var end = Time.time + timeout;
            while (Target && ToTarget.magnitude > distance && Time.time < end)
            {
                Face(ToTarget.x);
                Body.linearVelocity = ToTarget.normalized * speed;
                yield return new WaitForFixedUpdate();
            }
            Halt();
        }

        /// <summary>Rushes along <paramref name="direction"/> hitting with the body box, until a wall or <paramref name="maxDistance"/>.</summary>
        protected IEnumerator Charge(Vector2 direction, BossAttack attack, float maxDistance, float speedMultiplier = 1f)
        {
            if (direction == Vector2.zero) direction = new Vector2(FacingSign, 0f); // target exactly on top: charge ahead
            direction.Normalize();
            Face(direction.x);
            var speed = _data.Speed * _bossRules.ChargeSpeedFactor * speedMultiplier;
            var start = Body.position;
            while ((Body.position - start).magnitude < maxDistance)
            {
                Body.linearVelocity = direction * speed;
                _hitbox.Strike(Vector2.zero, _bodySize, new DamageInfo(attack.Damage, direction));
                var before = Body.position;
                yield return new WaitForFixedUpdate();
                if (Physics2D.Raycast(Body.position, direction, _bodySize.magnitude * 0.5f + 0.1f, _wallMask)) break;
                if ((Body.position - before).magnitude < speed * Time.fixedDeltaTime * 0.1f) break; // blocked by something the ray missed
            }
            Halt();
        }

        /// <summary>One strike with a box in front (x mirrored to the facing side).</summary>
        protected void Strike(BossAttack attack, Vector2 frontCenter, Vector2 size)
        {
            var side = FacingSign;
            _hitbox.Strike(new Vector2(frontCenter.x * side, frontCenter.y), size, new DamageInfo(attack.Damage, new Vector2(side, 0f)));
        }

        /// <summary>
        /// Seizes the target with a box in front and holds it at <paramref name="mouth"/> for GrabHoldTime; if it has not mashed free
        /// by then it takes the attack's damage and is let go.
        /// </summary>
        protected IEnumerator Grab(BossAttack attack, Vector2 frontCenter, Vector2 size, Transform mouth)
        {
            var side = FacingSign;
            foreach (var c in _hitbox.Touch(new Vector2(frontCenter.x * side, frontCenter.y), size))
                if (c.TryGetComponent(out IGrabbable g) && g.TryGrab(mouth, _bossRules.GrabEscapePresses))
                {
                    _held = g;
                    break;
                }
            if (_held == null) yield break;
            if (IsStunned || Health.IsDead) // spines stunned or killed it while grabbing: this pattern is already over
            {
                ReleaseHeld();
                yield break;
            }

            var end = Time.time + _bossRules.GrabHoldTime;
            while (_held.IsHeld && Time.time < end)
            {
                Halt();
                yield return new WaitForFixedUpdate();
            }
            if (_held.IsHeld && Target) Target.Hit(new DamageInfo(attack.Damage, new Vector2(side, 0f)));
            ReleaseHeld();
        }

        private void ReleaseHeld()
        {
            _held?.Release();
            _held = null;
        }
    }
}

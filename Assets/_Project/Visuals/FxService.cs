using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace Gene.Visuals
{
    /// <summary>Lives in Boot. Spawns sprite particles in reaction to EventBus events and for ambience (dust, swim bubbles, sand).</summary>
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public sealed class FxService : MonoBehaviour
    {
        [Header("Wiring")]
        [SerializeField] private SpriteParticles _particles;
        [SerializeField] private Transform _player;
        [SerializeField] private CinemachineImpulseSource _impulse;
        [Header("Sprites")]
        [SerializeField] private Sprite[] _smearRight;
        [SerializeField] private Sprite[] _smearUp;
        [SerializeField] private Sprite[] _smearDown;
        [SerializeField] private Sprite[] _bubbles;
        [SerializeField] private Sprite _pixel;
        [SerializeField] private Sprite _dna;
        [Header("Shared")]
        [SerializeField] private int _fxOrder;
        [SerializeField] private int _dustOrder;
        [SerializeField] private float _drag;
        [Header("Bite")]
        [SerializeField] private float _biteShake;
        [SerializeField] private float _smearFps;
        [SerializeField] private float _smearOffset;
        [SerializeField] private int _debrisCount;
        [SerializeField] private float _debrisSpeed;
        [SerializeField] private float _debrisLife;
        [SerializeField] private float _debrisGravity;
        [SerializeField] private Color _debrisColor;
        [Header("Bubbles (dash trail and swimming)")]
        [SerializeField] private int _dashBubbles;
        [SerializeField] private float _dashBubbleSpacing;
        [SerializeField] private float _bubbleRise;
        [SerializeField] private float _bubbleLife;
        [SerializeField] private Color _bubbleColor;
        [SerializeField] private float _swimBubbleInterval;
        [SerializeField] private float _swimBubbleSpeed;
        [Header("Enemy death")]
        [SerializeField] private int _deathBurst;
        [SerializeField] private float _deathSpeed;
        [SerializeField] private float _deathLife;
        [SerializeField] private Color _deathColor;
        [SerializeField] private int _dnaSparks;
        [SerializeField] private float _dnaBurstSpeed;
        [SerializeField] private float _dnaBurstTime;
        [SerializeField] private float _dnaFlySpeed;
        [Header("Ambient dust")]
        [SerializeField] private Vector2 _dustArea;
        [SerializeField] private float _dustInterval;
        [SerializeField] private float _dustSpeed;
        [SerializeField] private float _dustLife;
        [SerializeField] private Color _dustColor;
        [Header("Sand puffs")]
        [SerializeField] private LayerMask _floorMask;
        [SerializeField] private float _floorProbe;
        [SerializeField] private float _sandInterval;
        [SerializeField] private float _sandSpeed;
        [SerializeField] private int _sandCount;
        [SerializeField] private float _sandPuffSpeed;
        [SerializeField] private float _sandLife;
        [SerializeField] private float _sandGravity;
        [SerializeField] private Color _sandColor;

        private EventBus _bus;
        private GamePause _pause;
        private PlayerController _playerBody;
        private Camera _camera;
        private System.Action _onSparkArrived;
        private float _nextDust, _nextBubble, _nextSand;

        private void Awake() => Services.Register(this);

        private void Start() // after Bootstrapper.Awake registered the bus
        {
            _bus = Services.Get<EventBus>();
            _pause = Services.Get<GamePause>();
            _camera = Camera.main;
            _playerBody = _player.GetComponent<PlayerController>();
            _onSparkArrived = () => _bus.Raise(new DnaSparkArrived());

            _bus.Subscribe<PlayerBit>(OnBit);
            _bus.Subscribe<PlayerDashed>(OnDashed);
            _bus.Subscribe<Died>(OnDied);
        }

        private void OnDestroy()
        {
            _bus?.Unsubscribe<PlayerBit>(OnBit);
            _bus?.Unsubscribe<PlayerDashed>(OnDashed);
            _bus?.Unsubscribe<Died>(OnDied);
        }

        private void OnBit(PlayerBit e)
        {
            var dir = e.Direction.normalized;
            var pos = e.Position + dir * _smearOffset;
            if (Mathf.Abs(dir.x) >= Mathf.Abs(dir.y))
                _particles.EmitAnimated(_smearRight, _smearFps, pos, dir.x < 0f, _fxOrder);
            else
                _particles.EmitAnimated(dir.y > 0f ? _smearUp : _smearDown, _smearFps, pos, false, _fxOrder);

            if (!e.Hit) return;
            for (var i = 0; i < _debrisCount; i++)
                _particles.Emit(_pixel, pos, RandomDirection() * (_debrisSpeed * Random.Range(0.5f, 1f)), _debrisLife, _debrisGravity, _drag, _debrisColor, _fxOrder, true);
            if (_biteShake > 0f) _impulse.GenerateImpulseWithForce(_biteShake);
        }

        private void OnDashed(PlayerDashed e)
        {
            for (var i = 0; i < _dashBubbles; i++)
                EmitBubble(e.Position - e.Direction.normalized * (_dashBubbleSpacing * i));
        }

        private void OnDied(Died e)
        {
            if (e.Target.GetComponent<Enemy>() == null) return;
            Vector2 pos = e.Target.transform.position;
            for (var i = 0; i < _deathBurst; i++)
                _particles.Emit(_pixel, pos, RandomDirection() * (_deathSpeed * Random.Range(0.5f, 1f)), _deathLife, 0f, _drag, _deathColor, _fxOrder, true);
            for (var i = 0; i < _dnaSparks; i++)
                _particles.EmitHoming(_dna, pos, RandomDirection() * _dnaBurstSpeed, _player, _dnaBurstTime, _dnaFlySpeed, _onSparkArrived, _fxOrder);
        }

        private void Update()
        {
            if (_pause == null || _pause.IsPaused) return;
            var now = Time.time;

            if (now >= _nextDust)
            {
                _nextDust = now + _dustInterval;
                if (_camera == null) _camera = Camera.main;
                if (_camera != null) EmitDust(_camera.transform.position);
            }

            var speed = _playerBody.Velocity.magnitude;
            if (speed > _swimBubbleSpeed && now >= _nextBubble)
            {
                _nextBubble = now + _swimBubbleInterval;
                EmitBubble(_player.position);
            }

            if (speed > _sandSpeed && now >= _nextSand)
            {
                var hit = Physics2D.Raycast(_player.position, Vector2.down, _floorProbe, _floorMask);
                if (hit.collider == null) return;
                _nextSand = now + _sandInterval;
                for (var i = 0; i < _sandCount; i++)
                    _particles.Emit(_pixel, hit.point, new Vector2(Random.Range(-1f, 1f), Random.value) * _sandPuffSpeed, _sandLife, _sandGravity, _drag, _sandColor, _fxOrder, true);
            }
        }

        private void EmitBubble(Vector2 pos) =>
            _particles.Emit(_bubbles[Random.Range(0, _bubbles.Length)], pos, new Vector2(0f, _bubbleRise * Random.Range(0.5f, 1f)), _bubbleLife, 0f, 0f, _bubbleColor, _fxOrder, true);

        private void EmitDust(Vector2 center)
        {
            var pos = center + new Vector2(Random.Range(-0.5f, 0.5f) * _dustArea.x, Random.Range(-0.5f, 0.5f) * _dustArea.y);
            _particles.Emit(_pixel, pos, new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)) * _dustSpeed, _dustLife, 0f, 0f, _dustColor, _dustOrder, true);
        }

        private static Vector2 RandomDirection() => Random.insideUnitCircle.normalized;
    }
}

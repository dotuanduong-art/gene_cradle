using System.Collections.Generic;
using Gene.Core;
using Unity.Cinemachine;
using UnityEngine;

namespace Gene.Combat
{
    /// <summary>Lives in Boot. On every Damaged: hitstop, camera impulse, white flash; each switchable in FeedbackSettings.</summary>
    [RequireComponent(typeof(CinemachineImpulseSource))]
    public sealed class HitFeedback : MonoBehaviour
    {
        private static readonly int FlashId = Shader.PropertyToID("_FlashAmount");

        [SerializeField] private CombatRules _rules;
        [SerializeField] private FeedbackSettings _settings;

        private readonly Hitstop _hitstop = new();
        private readonly List<(SpriteRenderer renderer, float until)> _flashes = new();
        private MaterialPropertyBlock _block;
        private CinemachineImpulseSource _impulse;
        private EventBus _bus;
        private GamePause _pause;

        public FeedbackSettings Settings => _settings;

        private void Awake()
        {
            _impulse = GetComponent<CinemachineImpulseSource>();
            _block = new MaterialPropertyBlock();
        }

        private void Start() // after Bootstrapper.Awake registered the bus
        {
            _bus = Services.Get<EventBus>();
            _pause = Services.Get<GamePause>();
            _bus.Subscribe<Damaged>(OnDamaged);
            CinemachineImpulseManager.Instance.IgnoreTimeScale = true; // shake plays during the freeze, not after it
        }

        private void OnDestroy()
        {
            _bus?.Unsubscribe<Damaged>(OnDamaged);
            if (_hitstop.TryEnd(float.PositiveInfinity, out var scale)) Time.timeScale = _pause.Resolve(scale); // never leave time frozen
        }

        private void OnDamaged(Damaged e)
        {
            var now = Time.unscaledTime;
            var duration = Hitstop.FramesToSeconds(_rules.HitstopFrames);

            if (_settings.HitstopEnabled && !_pause.IsPaused) Time.timeScale = _hitstop.Begin(now, duration, Time.timeScale);
            if (_settings.ShakeEnabled && _settings.ShakeStrength > 0f) _impulse.GenerateImpulseWithForce(_settings.ShakeStrength);
            if (_settings.FlashEnabled && e.Target.TryGetComponent(out SpriteRenderer sr)) Flash(sr, now + duration);
        }

        private void Update()
        {
            var now = Time.unscaledTime;
            if (_hitstop.TryEnd(now, out var scale)) Time.timeScale = _pause.Resolve(scale); // a pause that began mid-hitstop stays 0

            for (var i = _flashes.Count - 1; i >= 0; i--)
            {
                if (now < _flashes[i].until) continue;
                if (_flashes[i].renderer) SetFlash(_flashes[i].renderer, 0f);
                _flashes.RemoveAt(i);
            }
        }

        // Flash lasts as long as the hitstop (hitstop_frames); no separate number in Balance.
        private void Flash(SpriteRenderer sr, float until)
        {
            _flashes.RemoveAll(f => f.renderer == sr);
            _flashes.Add((sr, until));
            SetFlash(sr, 1f);
        }

        private void SetFlash(SpriteRenderer sr, float amount)
        {
            sr.GetPropertyBlock(_block);
            _block.SetFloat(FlashId, amount);
            sr.SetPropertyBlock(_block);
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Player;
using UnityEngine;
using UnityEngine.Audio;

namespace Gene.Audio
{
    /// <summary>Lives in Boot. Plays the ambience and music loops, and one-shot sounds in reaction to EventBus events.</summary>
    public sealed class AudioService : MonoBehaviour
    {
        private const int PoolSize = 8;

        [SerializeField] private AudioBank _bank;
        [SerializeField] private PlayerController _player;

        private readonly AudioSource[] _pool = new AudioSource[PoolSize];
        private readonly float[] _startedAt = new float[PoolSize];
        private readonly Dictionary<string, int> _previous = new();
        private readonly HashSet<string> _warned = new();
        private readonly System.Random _rng = new();
        private EventBus _bus;
        private GamePause _pause;
        private float _nextSwim;

        private void Awake() => Services.Register(this);

        private void Start() // after Bootstrapper.Awake registered the bus
        {
            _bus = Services.Get<EventBus>();
            _pause = Services.Get<GamePause>();

            StartLoop("Ambience", _bank.Ambience, _bank.AmbienceLoop, _bank.AmbienceVolume);
            StartLoop("Music", _bank.Music, _bank.MusicLoop, _bank.MusicVolume);
            for (var i = 0; i < PoolSize; i++) _pool[i] = NewSource($"Sfx{i}", _bank.Sfx);

            _bus.Subscribe<PlayerBit>(OnBit);
            _bus.Subscribe<PlayerDashed>(OnDashed);
            _bus.Subscribe<Damaged>(OnDamaged);
            _bus.Subscribe<Died>(OnDied);
            _bus.Subscribe<ShadowPassed>(OnShadow);
            _bus.Subscribe<DnaSparkArrived>(OnDnaSpark);
        }

        private void OnDestroy()
        {
            _bus?.Unsubscribe<PlayerBit>(OnBit);
            _bus?.Unsubscribe<PlayerDashed>(OnDashed);
            _bus?.Unsubscribe<Damaged>(OnDamaged);
            _bus?.Unsubscribe<Died>(OnDied);
            _bus?.Unsubscribe<ShadowPassed>(OnShadow);
            _bus?.Unsubscribe<DnaSparkArrived>(OnDnaSpark);
        }

        private void Update()
        {
            if (_pause == null || _pause.IsPaused || _player == null) return;
            if (_player.Velocity.magnitude < _bank.SwimMinSpeed || Time.unscaledTime < _nextSwim) return;
            _nextSwim = Time.unscaledTime + _bank.SwimInterval;
            Play("swim");
        }

        /// <summary>Plays a random variant of the bank entry <paramref name="id"/> on the next free pooled source (steals the oldest if all are busy).</summary>
        public void Play(string id)
        {
            if (!_bank.TryGet(id, out var entry) || entry.Clips == null || entry.Clips.Length == 0)
            {
                if (_warned.Add(id)) Debug.LogWarning($"AudioService: no clips for id '{id}'.");
                return;
            }

            var prev = _previous.TryGetValue(id, out var p) ? p : -1;
            var index = VariantPicker.Next(entry.Clips.Length, prev, _rng);
            _previous[id] = index;

            var slot = FreeSlot();
            var source = _pool[slot];
            source.clip = entry.Clips[index];
            source.volume = entry.Volume;
            source.pitch = VariantPicker.Pitch(entry.PitchJitter, _rng);
            source.Play();
            _startedAt[slot] = Time.unscaledTime;
        }

        private int FreeSlot()
        {
            var oldest = 0;
            for (var i = 0; i < PoolSize; i++)
            {
                if (!_pool[i].isPlaying) return i;
                if (_startedAt[i] < _startedAt[oldest]) oldest = i;
            }

            return oldest;
        }

        private AudioSource NewSource(string childName, AudioMixerGroup group)
        {
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.outputAudioMixerGroup = group;
            s.spatialBlend = 0f;
            s.playOnAwake = false;
            return s;
        }

        private void StartLoop(string childName, AudioMixerGroup group, AudioClip clip, float volume)
        {
            if (clip == null) return;
            var s = NewSource(childName, group);
            s.clip = clip;
            s.loop = true;
            s.volume = 0f;
            s.Play();
            StartCoroutine(FadeIn(s, volume, _bank.FadeInTime));
        }

        private static IEnumerator FadeIn(AudioSource s, float target, float time)
        {
            for (var t = 0f; t < time; t += Time.unscaledDeltaTime)
            {
                s.volume = target * (t / time);
                yield return null;
            }

            s.volume = target;
        }

        private void OnBit(PlayerBit e) => Play(e.Hit ? "bite_hit" : "bite_miss");
        private void OnDashed(PlayerDashed e) => Play("dash");
        private void OnShadow(ShadowPassed e) => Play("shadow_pass");
        private void OnDnaSpark(DnaSparkArrived e) => Play("dna_pickup");

        private void OnDamaged(Damaged e)
        {
            if (e.Target.GetComponent<PlayerController>() != null) Play("player_hurt");
        }

        private void OnDied(Died e)
        {
            if (e.Target.GetComponent<Enemy>() != null) Play("creep_die");
        }
    }
}

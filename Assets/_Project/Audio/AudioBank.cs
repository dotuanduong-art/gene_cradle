using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Gene.Audio
{
    /// <summary>All clips and tuning of the audio runtime. Values live in the asset, not in code.</summary>
    [CreateAssetMenu(menuName = "Gene/Audio Bank")]
    public sealed class AudioBank : ScriptableObject
    {
        /// <summary>One sound: a set of variants played under one id.</summary>
        [Serializable]
        public sealed class Entry
        {
            public string Id;
            public AudioClip[] Clips;
            public float Volume;
            public float PitchJitter;
        }

        [SerializeField] private AudioMixerGroup _sfx;
        [SerializeField] private AudioMixerGroup _ambience;
        [SerializeField] private AudioMixerGroup _music;
        [SerializeField] private Entry[] _entries;
        [SerializeField] private AudioClip _ambienceLoop;
        [SerializeField] private AudioClip _musicLoop;
        [SerializeField] private float _ambienceVolume;
        [SerializeField] private float _musicVolume;
        [SerializeField] private float _swimMinSpeed;
        [SerializeField] private float _swimInterval;
        [SerializeField] private float _fadeInTime;

        public AudioMixerGroup Sfx => _sfx;
        public AudioMixerGroup Ambience => _ambience;
        public AudioMixerGroup Music => _music;
        public AudioClip AmbienceLoop => _ambienceLoop;
        public AudioClip MusicLoop => _musicLoop;
        public float AmbienceVolume => _ambienceVolume;
        public float MusicVolume => _musicVolume;
        public float SwimMinSpeed => _swimMinSpeed;
        public float SwimInterval => _swimInterval;
        public float FadeInTime => _fadeInTime;

        public bool TryGet(string id, out Entry e)
        {
            if (_entries != null)
            {
                foreach (var entry in _entries)
                {
                    if (entry.Id != id) continue;
                    e = entry;
                    return true;
                }
            }

            e = null;
            return false;
        }
    }
}

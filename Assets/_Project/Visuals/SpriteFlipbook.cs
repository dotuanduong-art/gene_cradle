using UnityEngine;

namespace Gene.Visuals
{
    /// <summary>Frame-swaps a SpriteRenderer. Only touches .sprite (flipX and the material belong to gameplay and HitFeedback). Uses Time.time, so hitstop pauses it.</summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class SpriteFlipbook : MonoBehaviour
    {
        [SerializeField] private SpriteClip[] _clips;
        [SerializeField] private float _startOffsetMax; // > 0: the first clip starts at a random offset (0..max seconds) so groups do not move in lockstep

        private SpriteRenderer _renderer;
        private SpriteClip _clip;
        private float _startedAt;
        private bool _played;

        public string Current => _clip?.Name;
        public bool IsFinished => _clip != null && !_clip.Loop && FlipbookMath.IsFinished(Time.time - _startedAt, _clip.Fps, _clip.Frames.Length);

        private void Awake() => _renderer = GetComponent<SpriteRenderer>();

        /// <summary>Plays the clip called <paramref name="clipName"/>. No-op when it is already playing and <paramref name="restart"/> is false.</summary>
        public void Play(string clipName, bool restart = false)
        {
            if (!restart && _clip != null && _clip.Name == clipName) return;

            var next = Find(clipName);
            if (next == null)
            {
                Debug.LogWarning($"SpriteFlipbook: no clip '{clipName}' on {name}.", this);
                return;
            }

            var offset = !_played && _startOffsetMax > 0f ? Random.value * _startOffsetMax : 0f;
            _played = true;
            _clip = next;
            _startedAt = Time.time - offset;
            Apply();
        }

        private void Update()
        {
            if (_clip == null && _clips != null && _clips.Length > 0) Play(_clips[0].Name); // nothing asked for a clip: default to the first
            Apply();
        }

        private void Apply()
        {
            if (_clip == null || _clip.Frames == null || _clip.Frames.Length == 0) return;
            _renderer.sprite = _clip.Frames[FlipbookMath.FrameAt(Time.time - _startedAt, _clip.Fps, _clip.Frames.Length, _clip.Loop)];
        }

        private SpriteClip Find(string clipName)
        {
            if (_clips == null) return null;
            foreach (var c in _clips)
                if (c.Name == clipName) return c;
            return null;
        }
    }
}

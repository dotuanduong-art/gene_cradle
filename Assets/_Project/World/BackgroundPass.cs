using System.Collections;
using Gene.Core;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>
    /// V1 background show: the first time the player enters this trigger, a big shadow glides from <c>_from</c> to <c>_to</c> and the flock members in
    /// <c>_eaten</c> vanish as it passes. Pure show; replays on each room load (the flag is not saved). The shadow sprite sits at sorting order -250.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class BackgroundPass : MonoBehaviour
    {
        [SerializeField] private Transform _shadow;
        [SerializeField] private Vector2 _from, _to; // geometry: local to the shadow's parent
        [SerializeField] private float _duration; // geometry: seconds the pass takes (visual timing)
        [SerializeField] private GameObject[] _eaten;

        private bool _played;

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (_played || !rb || !rb.TryGetComponent<PlayerController>(out _)) return;
            _played = true;
            Services.Get<EventBus>().Raise(new ShadowPassed());
            StartCoroutine(Glide());
        }

        private IEnumerator Glide()
        {
            var rightwards = _to.x >= _from.x;
            for (var t = 0f; t < _duration; t += Time.deltaTime)
            {
                _shadow.localPosition = Vector2.Lerp(_from, _to, t / _duration);
                Eat(rightwards);
                yield return null;
            }
            _shadow.localPosition = _to;
            Eat(rightwards);
        }

        private void Eat(bool rightwards)
        {
            var x = _shadow.position.x;
            foreach (var victim in _eaten)
                if (victim && victim.activeSelf && (rightwards ? x >= victim.transform.position.x : x <= victim.transform.position.x))
                    victim.SetActive(false);
        }
    }
}

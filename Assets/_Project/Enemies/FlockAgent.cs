using System.Collections.Generic;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>One member of a flock. Enemy asks it for a heading instead of steering itself; extra members beyond the room cap switch off.</summary>
    [RequireComponent(typeof(Enemy), typeof(Rigidbody2D))]
    public sealed class FlockAgent : MonoBehaviour
    {
        private static readonly List<FlockAgent> Active = new(); // domain reload is off: reset below

        [SerializeField] private FlockSettings _settings;
        [SerializeField] private bool _fleesPlayer; // false: when it sees the player it leaves steering to the species (chase)
        private readonly List<FlockMath.Neighbor> _neighbors = new();
        private Enemy _enemy;
        private Rigidbody2D _body;

        public static int ActiveCount => Active.Count;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void ResetStatics() => Active.Clear();

        private void Awake()
        {
            _enemy = GetComponent<Enemy>();
            _body = GetComponent<Rigidbody2D>();
        }

        private void OnEnable() => Active.Add(this);

        private void OnDisable() => Active.Remove(this);

        private void Start() // not OnEnable: a GameObject should not switch itself off while it is being switched on
        {
            var earlier = 0;
            foreach (var other in Active)
            {
                if (other == this) break;
                if (other.gameObject.scene == gameObject.scene) earlier++;
            }
            if (earlier < _settings.MaxPerRoom) return;
            Debug.LogWarning($"Flock cap {_settings.MaxPerRoom} reached in scene '{gameObject.scene.name}': switching off {name}.", this);
            gameObject.SetActive(false);
        }

        /// <summary>Heading from the neighbours and, when <paramref name="hasThreat"/>, away from <paramref name="threat"/>; false when there is nothing to react to.</summary>
        public bool TrySteer(bool hasThreat, Vector2 threat, out Vector2 direction)
        {
            if (hasThreat && !_fleesPlayer)
            {
                direction = Vector2.zero;
                return false;
            }

            var position = _body.position;
            var radiusSqr = _settings.NeighborRadius * _settings.NeighborRadius;
            _neighbors.Clear();
            foreach (var other in Active)
                if (other != this && other._enemy.Data == _enemy.Data && (other._body.position - position).sqrMagnitude <= radiusSqr)
                    _neighbors.Add(new FlockMath.Neighbor(other._body.position, other._body.linearVelocity));

            direction = FlockMath.Steer(position, _neighbors, hasThreat, threat, _settings);
            return direction != Vector2.zero;
        }
    }
}

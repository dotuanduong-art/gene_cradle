using System.Collections.Generic;
using Gene.Enemies;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Trigger plate, lit while a comb jelly (Ctenophore) rests on it. Polls its overlap each physics step: a resting jelly's body may sleep and send no Stay callbacks.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class LightPlate : MonoBehaviour
    {
        private const string JellyId = "ctenophore"; // EnemyData.Id of the comb jelly (Kẻ địch.csv)

        private readonly List<Collider2D> _touching = new();
        private Collider2D _collider;

        public bool IsLit { get; private set; }

        private void Awake() => _collider = GetComponent<Collider2D>();

        private void FixedUpdate()
        {
            IsLit = false;
            _collider.Overlap(new ContactFilter2D { useTriggers = true }, _touching);
            foreach (var c in _touching)
                if (c.attachedRigidbody is { } rb && rb.TryGetComponent(out Enemy enemy) && enemy.Data.Id == JellyId) IsLit = true;
        }
    }
}

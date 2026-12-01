using Gene.Combat;
using Gene.Core;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Sandbox target: health from its EnemyData, no invulnerability, no knockback; disappears when killed.</summary>
    [RequireComponent(typeof(Health))]
    public sealed class TrainingDummy : MonoBehaviour
    {
        [SerializeField] private EnemyData _data;
        private Health _health;

        private void Awake()
        {
            _health = GetComponent<Health>();
            _health.Init(_data.MaxHealth, 0f, 0f);
        }

        private void Update()
        {
            if (!_health.IsDead) return;
            Services.Get<EventBus>().Raise(new EnemyKilled(_data));
            gameObject.SetActive(false);
        }
    }
}

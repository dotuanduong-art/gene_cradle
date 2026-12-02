using Gene.Core;
using Gene.Evolution;
using UnityEngine;

namespace Gene.World
{
    /// <summary>A blocker that disappears once a boss is beaten (at once on Start if it already was).</summary>
    public sealed class ShortcutDoor : MonoBehaviour
    {
        [SerializeField] private string _bossId;
        [SerializeField] private GameObject _blocker;

        private EventBus _bus;

        public string BossId => _bossId;

        private void Start()
        {
            if (Services.Get<EvolutionService>().Data.DefeatedBosses.Contains(_bossId)) _blocker.SetActive(false);
        }

        private void OnEnable()
        {
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<BossDefeated>(OnBossDefeated);
        }

        private void OnDisable() => _bus?.Unsubscribe<BossDefeated>(OnBossDefeated);

        private void OnBossDefeated(BossDefeated e)
        {
            if (e.BossId == _bossId) _blocker.SetActive(false);
        }
    }
}

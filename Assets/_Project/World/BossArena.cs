using System.Linq;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Evolution;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>A boss fight ended in victory; <see cref="BossId"/> is the arena's save key.</summary>
    public readonly struct BossDefeated
    {
        public readonly string BossId;

        public BossDefeated(string bossId) => BossId = bossId;
    }

    /// <summary>The chapter's final boss is beaten (LDD §7 "Kết thúc"); the end screen and the way on listen for it.</summary>
    public readonly struct ChapterCompleted
    {
        public readonly string ChapterId;

        public ChapterCompleted(string chapterId) => ChapterId = chapterId;
    }

    /// <summary>
    /// Trigger around a boss room: the player entering engages the bosses and closes the gates; when every boss is dead the gates open,
    /// the win is saved (SaveData.DefeatedBosses) and the reward ability unlocked. A beaten arena stays empty.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class BossArena : MonoBehaviour
    {
        [SerializeField] private string _bossId;
        [SerializeField] private Boss[] _bosses;
        [SerializeField] private AbilityData _reward; // none for Amplectobelua (opens a shortcut) and Anomalocaris (ends the chapter)
        [SerializeField] private GameObject[] _gates;
        [SerializeField] private bool _endsChapter; // Anomalocaris

        private EventBus _bus;
        private bool _fighting;

        private SaveData Save => Services.Get<EvolutionService>().Data;
        public bool IsDefeated => Save.DefeatedBosses.Contains(_bossId);

        private void Start()
        {
            SetGates(false);
            if (IsDefeated)
                foreach (var boss in _bosses) boss.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            _bus = Services.Get<EventBus>();
            _bus.Subscribe<Died>(OnDied);
        }

        private void OnDisable() => _bus?.Unsubscribe<Died>(OnDied);

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (_fighting || IsDefeated || !rb || !rb.TryGetComponent<PlayerController>(out _) || !rb.TryGetComponent(out Hurtbox player)) return;
            _fighting = true;
            SetGates(true);
            foreach (var boss in _bosses) boss.Engage(player);
        }

        private void OnDied(Died e)
        {
            if (!_fighting || _bosses.Any(b => !b.GetComponent<Health>().IsDead)) return;
            _fighting = false;
            Save.DefeatedBosses.Add(_bossId);
            if (_reward) Services.Get<EvolutionService>().UnlockAbility(_reward.Id);
            SetGates(false);
            _bus.Raise(new BossDefeated(_bossId));
            if (_endsChapter) _bus.Raise(new ChapterCompleted(Save.ChapterId));
            Services.Get<GameSession>().Save(); // no-op until a slot is being played
        }

        private void SetGates(bool closed)
        {
            foreach (var gate in _gates) gate.SetActive(closed);
        }
    }
}

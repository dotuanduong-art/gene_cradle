using Gene.Core;
using Gene.Evolution;
using Gene.Player;
using UnityEngine;

namespace Gene.World
{
    /// <summary>A hidden DNA cache was picked up; <see cref="Id"/> is its save key.</summary>
    public readonly struct SecretFound
    {
        public readonly string Id;

        public SecretFound(string id) => Id = id;
    }

    /// <summary>Hidden DNA pickup (trigger). Gives WorldRules.DnaCacheAmount once; the id goes into SaveData.CollectedSecrets and the cache stays gone.</summary>
    [RequireComponent(typeof(Collider2D))]
    public sealed class DnaCache : MonoBehaviour
    {
        [SerializeField] private string _id; // unique per chapter
        [SerializeField] private WorldRules _rules;

        public string Id => _id;

        private void Start()
        {
            if (Services.Get<EvolutionService>().Data.CollectedSecrets.Contains(_id)) gameObject.SetActive(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var rb = other.attachedRigidbody;
            if (!rb || !rb.TryGetComponent<PlayerController>(out _)) return;
            var evolution = Services.Get<EvolutionService>();
            if (evolution.Data.CollectedSecrets.Contains(_id)) return;
            evolution.AddDna(_rules.DnaCacheAmount);
            evolution.Data.CollectedSecrets.Add(_id);
            gameObject.SetActive(false);
            Services.Get<EventBus>().Raise(new SecretFound(_id));
            Services.Get<GameSession>().Save();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Evolution;
using Gene.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gene.World
{
    /// <summary>
    /// Lives in Boot. Owns the current save: starts or continues a slot, rests at gene cradles (respawn point + save),
    /// and on death drops the gene shell and respawns at the last cradle (GDD 4.5). Runs after Bootstrapper.
    /// </summary>
    [DefaultExecutionOrder(-900)]
    public sealed class GameSession : MonoBehaviour
    {
        private const string ChapterId = "ch1";

        [SerializeField] private WorldRules _rules;
        [SerializeField] private PlayerController _player;
        [SerializeField] private Sprite _shellSprite;
        [SerializeField] private TraitData[] _traits;
        [SerializeField] private EconomyRules _economy;

        private EventBus _bus;
        private EvolutionService _evolution;
        private SaveStore _store;
        private bool _respawning;
        private string _region;

        public SaveData Data => _evolution.Data;
        public int Slot { get; private set; } = -1;
        public bool IsPlaying => Slot >= 0;
        /// <summary>The traits of every chapter, for the evolution menu.</summary>
        public IReadOnlyList<TraitData> Traits => _traits;
        public PlayerController Player => _player;
        /// <summary>Between death (or loading) and waking at the cradle.</summary>
        public bool IsRespawning => _respawning;
        /// <summary>Folder of the save slots; tests point it elsewhere before starting.</summary>
        public string SaveDirectory
        {
            get => _saveDirectory;
            set
            {
                _saveDirectory = value;
                _store = null; // the next read opens the new folder (the title may have peeked at the old one)
            }
        }

        private string _saveDirectory;

        private void Awake()
        {
            _bus = Services.Get<EventBus>();
            _evolution = new EvolutionService(_bus, new SaveData(), _traits, _economy);
            Services.Register(_evolution);
            Services.Register(this);
            SaveDirectory = Path.Combine(Application.persistentDataPath, "saves");
            _bus.Subscribe<Died>(OnDied);
            _bus.Subscribe<RoomEntered>(OnRoomEntered);
            _bus.Subscribe<Damaged>(OnDamaged);
            _bus.Subscribe<EnemyKilled>(OnEnemyKilled);
            _bus.Subscribe<HeartGained>(OnHeartGained);
        }

        private void OnDestroy()
        {
            _bus.Unsubscribe<Died>(OnDied);
            _bus.Unsubscribe<RoomEntered>(OnRoomEntered);
            _bus.Unsubscribe<Damaged>(OnDamaged);
            _bus.Unsubscribe<EnemyKilled>(OnEnemyKilled);
            _bus.Unsubscribe<HeartGained>(OnHeartGained);
        }

        private void Update()
        {
            if (IsPlaying) Data.PlayTimeSeconds += Time.unscaledDeltaTime;
        }

        private SaveStore Store => _store ??= new SaveStore(SaveDirectory);

        public bool SlotExists(int slot) => Store.Exists(slot);

        /// <summary>Reads a slot (or its backup) without starting it; for the slot list.</summary>
        public bool TryPeek(int slot, out SaveData data) => Store.TryLoad(slot, out data);

        /// <summary>The slot saved last, or -1 when there is none.</summary>
        public int MostRecentSlot() => Store.MostRecentSlot();

        /// <summary>New game in <paramref name="slot"/>, waking at a cradle; overwrites the slot.</summary>
        public Coroutine StartNew(int slot, string cradleRoom, string cradleId) =>
            Begin(slot, new SaveData { ChapterId = ChapterId, CradleRoom = cradleRoom, CradleId = cradleId, MaxHealth = _player.Profile.BaseHealth });

        /// <summary>Loads the slot (or its backup) and wakes at its last cradle. Null when neither can be read.</summary>
        public Coroutine Continue(int slot) => Store.TryLoad(slot, out var data) ? Begin(slot, data) : null;

        private Coroutine Begin(int slot, SaveData data)
        {
            _store = null; // SaveDirectory may have changed
            Slot = slot;
            _evolution.Bind(data);
            return StartCoroutine(WakeAtCradle(false));
        }

        public void Save()
        {
            if (IsPlaying) Store.Save(Slot, Data);
        }

        /// <summary>Saves and leaves the slot (back to the title); the room is unloaded by RoomService.Leave.</summary>
        public void EndSession()
        {
            Save();
            Slot = -1;
        }

        public void RestAt(GeneCradle cradle)
        {
            if (!IsPlaying || _respawning) return;
            Data.CradleRoom = cradle.gameObject.scene.name;
            Data.CradleId = cradle.Id;
            RestoreHealth();
            Save();
        }

        public void CollectShell()
        {
            if (!Data.HasShell) return;
            Data.HasShell = false;
            _evolution.AddBiomass(Data.Shell.Biomass, _region); // may fill a heart; raises the bar events
            _evolution.AddDna(Data.Shell.Dna);
        }

        private void OnDied(Died e)
        {
            if (!IsPlaying || _respawning || e.Target.gameObject != _player.gameObject) return;
            Data.Deaths++;
            // Unfilled biomass and unspent DNA stay behind; an older shell is lost (GDD 4.5).
            Data.HasShell = Data.Biomass > 0 || Data.Dna > 0;
            Data.Shell = new GeneShellData
            {
                Room = SceneManager.GetActiveScene().name,
                Position = _player.GetComponent<Rigidbody2D>().position, // the transform lags until the next physics step
                Biomass = Data.Biomass,
                Dna = Data.Dna,
            };
            Data.Biomass = 0;
            Data.Dna = 0;
            // Dead body stays put and touches nothing (doors, shells) until RoomService wakes it at the cradle.
            var body = _player.GetComponent<Rigidbody2D>();
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
            StartCoroutine(WakeAtCradle(true));
        }

        private IEnumerator WakeAtCradle(bool afterDeath)
        {
            _respawning = true;
            if (afterDeath) yield return new WaitForSeconds(_rules.RespawnDelay);
            var rooms = Services.Get<RoomService>();
            yield return rooms.Enter(Data.CradleRoom, room => room.FindAll<GeneCradle>().First(c => c.Id == Data.CradleId).transform.position, true);
            _player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            RestoreHealth();
            _respawning = false;
            Save();
        }

        private void RestoreHealth()
        {
            var p = _player.Profile;
            _player.GetComponent<Health>().Init(Data.MaxHealth, p.HurtInvulnTime, p.KnockbackSpeed);
            _bus.Raise(new TraitsChanged()); // Init built a fresh health model: PlayerTraits re-applies armor
        }

        private void OnRoomEntered(RoomEntered e)
        {
            _region = e.Region;
            if (!IsPlaying) return;
            if (!Data.ExploredRooms.Contains(e.RoomId)) Data.ExploredRooms.Add(e.RoomId);
            if (Data.HasShell && Data.Shell.Room == e.RoomId) SpawnShell();
        }

        // Biomass per landed hit and the drops of a kill (GDD 4.4); the region decides whether it still buys hearts.
        private void OnDamaged(Damaged e)
        {
            if (!IsPlaying || e.Target.gameObject == _player.gameObject || e.Info.Amount <= 0) return;
            _evolution.AddBiomass(_economy.BiomassPerHit, _region);
        }

        private void OnEnemyKilled(EnemyKilled e)
        {
            if (!IsPlaying) return;
            SpeciesLog.RecordKill(Data, e.Data.Id);
            _evolution.AddBiomass(e.Data.BiomassDrop, _region);
            _evolution.AddDna(e.Data.DnaDrop);
        }

        private void OnHeartGained(HeartGained e) => _player.GetComponent<Health>().RaiseMax(1);

        private void SpawnShell()
        {
            var shell = new GameObject("GeneShell", typeof(SpriteRenderer), typeof(CircleCollider2D), typeof(GeneShell));
            shell.transform.position = Data.Shell.Position;
            shell.GetComponent<SpriteRenderer>().sprite = _shellSprite;
            shell.GetComponent<CircleCollider2D>().isTrigger = true;
            SceneManager.MoveGameObjectToScene(shell, SceneManager.GetActiveScene()); // unloads with the room
        }
    }
}

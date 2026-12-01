using System.Collections;
using System.IO;
using System.Reflection;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Evolution;
using Gene.Player;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 1 task 4: hits and kills feed biomass/DNA, hearts raise max health, an equipped trait changes the player.
    // Needs GameSession in Boot to have _traits and _economy assigned (the imported Data/Traits and Data/Evolution assets).
    public class EconomyPlayTests
    {
        private GameSession _session;
        private EvolutionService _evolution;
        private PlayerController _player;
        private Health _health;
        private Rigidbody2D _rb;
        private TestKeys _keys;
        private string _dir;

        [UnitySetUp]
        public IEnumerator StartNewGame()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
#if UNITY_EDITOR
            Services.Get<RoomService>().Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Scenes/Dev/Rooms/Map_Test.asset");
#endif
            _session = Services.Get<GameSession>();
            _evolution = Services.Get<EvolutionService>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneEconomyTest_" + System.Guid.NewGuid().ToString("N"));
            _session.SaveDirectory = _dir;
            _player = Object.FindAnyObjectByType<PlayerController>();
            _health = _player.GetComponent<Health>();
            _rb = _player.GetComponent<Rigidbody2D>();
            _keys = new TestKeys();
            yield return _session.StartNew(0, "Room_Test_01", "C1");
        }

        [TearDown]
        public void Cleanup()
        {
            _keys.Remove();
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        private static T Load<T>(string path) where T : Object
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
#else
            return null;
#endif
        }

        private static void SetField(object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);

        private static Health NewTarget(int hp)
        {
            var health = new GameObject("Target").AddComponent<Health>();
            health.Init(hp, 0f, 0f);
            return health;
        }

        [UnityTest]
        public IEnumerator EachHitOnAnEnemy_GivesBiomassPerHit()
        {
            var target = NewTarget(15);
            var perHit = _evolution.Rules.BiomassPerHit;

            for (var i = 0; i < 3; i++) target.TakeDamage(new DamageInfo(5, Vector2.right));

            Assert.IsTrue(target.IsDead);
            Assert.AreEqual(3 * perHit, _evolution.Biomass);
            Object.Destroy(target.gameObject);
            yield break;
        }

        [UnityTest]
        public IEnumerator HitsOnThePlayer_GiveNoBiomass()
        {
            _health.TakeDamage(new DamageInfo(1, Vector2.right));

            Assert.AreEqual(0, _evolution.Biomass);
            yield break;
        }

        [UnityTest]
        public IEnumerator KillingAnEnemy_AddsItsBiomassAndDnaDrops()
        {
            var enemy = ScriptableObject.CreateInstance<EnemyData>();
            SetField(enemy, "_biomassDrop", 4);
            SetField(enemy, "_dnaDrop", 2);

            Services.Get<EventBus>().Raise(new EnemyKilled(enemy));

            Assert.AreEqual(4, _evolution.Biomass);
            Assert.AreEqual(2, _evolution.Dna);
            yield break;
        }

        [UnityTest]
        public IEnumerator HeartFromBiomass_RaisesPlayerMaxHealthAndKeepsDamage()
        {
            _health.TakeDamage(new DamageInfo(2, Vector2.right));
            var before = _health.Max;

            Assert.AreEqual(1, _evolution.AddBiomass(_evolution.Rules.BiomassPerHeart, "v1"));

            Assert.AreEqual(before + 1, _health.Max);
            Assert.AreEqual(before - 2 + 1, _health.Current);
            Assert.AreEqual(before + 1, _evolution.MaxHealth);
            yield break;
        }

        [UnityTest]
        public IEnumerator MineralShell_SlowsSwimmingBy15Percent_AndCutsHitsByOne()
        {
            var shell = Load<TraitData>("Assets/_Project/Data/Traits/Trait_MineralShell.asset");
            Assert.IsNotNull(shell, "run Gene > Import Balance");
            _evolution.Data.Dna = shell.DnaCost;
            Assert.IsTrue(_evolution.Buy(shell));
            Assert.IsTrue(_evolution.Equip(shell));

            _health.TakeDamage(new DamageInfo(2, Vector2.right));
            Assert.AreEqual(_health.Max - 1, _health.Current, "2 damage - 1 armor");

            _player.transform.position = new Vector2(100f, 50f); // open water, away from currents
            _rb.position = new Vector2(100f, 50f);
            _rb.linearVelocity = Vector2.zero;
            _keys.Hold(Key.D);
            yield return new WaitForSeconds(1f);

            Assert.AreEqual(_player.Profile.MaxSpeed * 0.85f, _rb.linearVelocity.magnitude, 0.1f);
        }

        [UnityTest]
        public IEnumerator Armor_SurvivesRespawn()
        {
            var shell = Load<TraitData>("Assets/_Project/Data/Traits/Trait_MineralShell.asset");
            _evolution.Data.Dna = shell.DnaCost;
            _evolution.Buy(shell);
            _evolution.Equip(shell);

            _health.TakeDamage(new DamageInfo(999, Vector2.right));
            yield return null;
            while (_session.IsRespawning) yield return null;

            Assert.AreEqual(1, _health.Model.Armor, "Health.Init built a new model; PlayerTraits re-applied armor");
        }
    }
}

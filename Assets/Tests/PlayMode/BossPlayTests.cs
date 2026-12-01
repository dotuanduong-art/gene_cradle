using System.Collections;
using System.Collections.Generic;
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
    // Phase 3 task 8: the boss loop (telegraph → attack → recover), phases by health, charge, pebbles, grab and mash, stun, the arena.
    public class BossPlayTests
    {
        private static readonly Vector2 Far = new(300f, 0f);
        private PlayerController _player;
        private Rigidbody2D _playerBody;
        private Health _playerHealth;
        private EnemyRules _rules;
        private BossRules _bossRules;
        private readonly List<Object> _spawned = new();

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            _player = Object.FindAnyObjectByType<PlayerController>();
            _playerHealth = _player.GetComponent<Health>();
            _playerBody = _player.GetComponent<Rigidbody2D>();
            _playerBody.position = Far;
            _playerBody.linearVelocity = Vector2.zero;
            yield return new WaitForFixedUpdate();

            _rules = Make<EnemyRules>(("_knockbackSpeed", 0f), ("_knockbackTime", 0f), ("_stunTime", 1f), ("_loseTargetTime", 1f));
            _bossRules = Make<BossRules>(("_chargeSpeedFactor", 2.5f), ("_grabHoldTime", 0.6f), ("_grabEscapePresses", 3),
                ("_hurdiaPebbleCount", 3), ("_hurdiaPebbleSpeed", 7f), ("_amplectobeluaEnrageSpeed", 1.3f), ("_anomalocarisOxygenTime", 8f),
                ("_approachTimeout", 3f), ("_hurdiaPebbleSpread", 25f));
        }

        [TearDown]
        public void Cleanup()
        {
            foreach (var o in _spawned) if (o) Object.Destroy(o);
            _spawned.Clear();
        }

        private static void Fill(object target, params (string field, object value)[] values)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
                foreach (var (field, value) in values)
                    type.GetField(field, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)?.SetValue(target, value);
        }

        private T Make<T>(params (string field, object value)[] values) where T : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<T>();
            Fill(asset, values);
            _spawned.Add(asset);
            return asset;
        }

        private EnemyData Data(int health = 100, float speed = 4f, float recovery = 0.2f, int stun = 0) =>
            Make<EnemyData>(("_id", "boss_test"), ("_maxHealth", health), ("_speed", speed), ("_recovery", recovery), ("_stunThreshold", stun), ("_knockbackFactor", 0f));

        private BossAttack Attack(string id, int phase = 1, float from = 1f, float windup = 0.1f, int damage = 1) =>
            Make<BossAttack>(("_id", id), ("_phase", phase), ("_fromHealth", from), ("_windup", windup), ("_damage", damage));

        private T SpawnBoss<T>(EnemyData data, Vector2 at, BossAttack[] attacks, params (string field, object value)[] extra) where T : Boss
        {
            var go = new GameObject(typeof(T).Name) { layer = LayerMask.NameToLayer("EnemyBody") };
            go.SetActive(false);
            go.transform.position = at;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            go.AddComponent<BoxCollider2D>().size = new Vector2(2f, 1f);
            var hit = new GameObject("Hitbox", typeof(BoxCollider2D), typeof(Hitbox)) { layer = LayerMask.NameToLayer("EnemyAttack") };
            hit.transform.SetParent(go.transform, false);
            hit.GetComponent<BoxCollider2D>().isTrigger = true;
            var boss = go.AddComponent<T>();
            Fill(boss, ("_data", data), ("_rules", _rules), ("_bossRules", _bossRules), ("_attacks", attacks),
                ("_hitbox", hit.GetComponent<Hitbox>()), ("_bodySize", new Vector2(2f, 1f)));
            Fill(boss, extra);
            _spawned.Add(go);
            go.SetActive(true);
            return boss;
        }

        private Opabinia SpawnOpabinia(EnemyData data, Vector2 at, params BossAttack[] extra)
        {
            var mouth = new GameObject("Mouth").transform;
            _spawned.Add(mouth.gameObject);
            var attacks = new List<BossAttack> { Attack("opabinia_grab", damage: 2), Attack("opabinia_sweep") };
            attacks.AddRange(extra);
            var boss = SpawnBoss<Opabinia>(data, at, attacks.ToArray(),
                ("_mouth", mouth), ("_grabCenter", new Vector2(1.5f, 0f)), ("_grabSize", new Vector2(3f, 1.5f)),
                ("_sweepCenter", new Vector2(1.5f, 0.5f)), ("_sweepSize", new Vector2(3f, 2f)));
            mouth.SetParent(boss.transform, false);
            mouth.localPosition = new Vector2(1f, 0f);
            return boss;
        }

        private Hurdia SpawnHurdia(EnemyData data, Vector2 at) =>
            SpawnBoss<Hurdia>(data, at, new[] { Attack("hurdia_charge"), Attack("hurdia_dig"), Attack("hurdia_double_charge", phase: 2, from: 0.5f) },
                ("_arenaWidth", 20f), ("_pebbleRadius", 0.2f));

        private Hurtbox PlayerHurtbox => _player.GetComponent<Hurtbox>();
        private PlayerGrab Grab => _player.GetComponent<PlayerGrab>();

        [UnityTest]
        public IEnumerator Hurdia_ChargeHitsThePlayer_AndStopsAtAWall()
        {
            var wall = new GameObject("Wall", typeof(BoxCollider2D));
            wall.transform.position = Far + new Vector2(4f, 0f);
            wall.GetComponent<BoxCollider2D>().size = new Vector2(1f, 10f);
            _spawned.Add(wall);
            var hurdia = SpawnHurdia(Data(), Far + new Vector2(-6f, 0f));
            hurdia.Engage(PlayerHurtbox);

            yield return new WaitForSeconds(1.5f);
            Assert.Less(_playerHealth.Current, _playerHealth.Max, "the charge landed");
            Assert.Less(hurdia.transform.position.x, wall.transform.position.x, "stopped at the wall");
        }

        [UnityTest]
        public IEnumerator Hurdia_DigsPebbles_AfterACharge()
        {
            var hurdia = SpawnHurdia(Data(recovery: 0f), Far + new Vector2(-6f, 3f));
            hurdia.Engage(PlayerHurtbox);
            var seen = false;
            for (var t = 0f; t < 4f && !seen; t += Time.deltaTime) // a full charge first (20 units at 10 u/s)
            {
                seen = Object.FindAnyObjectByType<Projectile>();
                yield return null;
            }
            Assert.IsTrue(seen, "pebbles fired");
        }

        [UnityTest]
        public IEnumerator Hurdia_ChargeBlockedBelowItsCentreLine_EndsInsteadOfPushingForever()
        {
            var step = new GameObject("Low step", typeof(BoxCollider2D)); // Default layer, under the wall ray
            step.transform.position = Far + new Vector2(-4.5f, 2.6f);
            step.GetComponent<BoxCollider2D>().size = new Vector2(1f, 0.6f);
            _spawned.Add(step);
            var hurdia = SpawnHurdia(Data(recovery: 0f), Far + new Vector2(-6f, 3f));
            hurdia.Engage(PlayerHurtbox);
            var seen = false;
            for (var t = 0f; t < 1f && !seen; t += Time.deltaTime) // an unblocked charge would take 2 s
            {
                seen = Object.FindAnyObjectByType<Projectile>();
                yield return null;
            }
            Assert.IsTrue(seen, "the stalled charge ended and the dig followed");
        }

        [UnityTest]
        public IEnumerator Phase_RisesWhenHealthFallsPastTheThreshold()
        {
            var hurdia = SpawnHurdia(Data(health: 100), Far + new Vector2(-6f, 3f));
            yield return null;
            var health = hurdia.GetComponent<Health>();
            health.TakeDamage(new DamageInfo(40, Vector2.right));
            Assert.AreEqual(1, hurdia.Phase, "60% left");
            health.TakeDamage(new DamageInfo(15, Vector2.right));
            Assert.AreEqual(2, hurdia.Phase, "45% left");
        }

        [UnityTest]
        public IEnumerator Opabinia_DyingWhileHolding_LetsThePlayerGo()
        {
            var boss = SpawnOpabinia(Data(), Far + new Vector2(-2f, 0f));
            boss.Engage(PlayerHurtbox);
            for (var t = 0f; t < 1f && !Grab.IsHeld; t += Time.fixedDeltaTime) yield return new WaitForFixedUpdate();
            Assert.IsTrue(Grab.IsHeld, "seized");

            boss.GetComponent<Health>().TakeDamage(new DamageInfo(999, Vector2.right));
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(Grab.IsHeld);
            Assert.IsFalse(boss.IsEngaged);
            Assert.AreEqual(_playerHealth.Max, _playerHealth.Current);
        }

        [UnityTest]
        public IEnumerator Opabinia_Grab_HoldsThenBites_AndLetsGo()
        {
            var boss = SpawnOpabinia(Data(), Far + new Vector2(-2f, 0f));
            boss.Engage(PlayerHurtbox);
            var held = false;
            for (var t = 0f; t < 1f && !held; t += Time.fixedDeltaTime)
            {
                yield return new WaitForFixedUpdate();
                held = Grab.IsHeld;
            }
            Assert.IsTrue(held, "seized");
            Assert.AreEqual(_playerHealth.Max, _playerHealth.Current);

            yield return new WaitForSeconds(_bossRules.GrabHoldTime + 0.1f);
            Assert.IsFalse(Grab.IsHeld, "let go");
            Assert.AreEqual(_playerHealth.Max - 2, _playerHealth.Current, "bitten for the grab's damage");
        }

        [UnityTest]
        public IEnumerator Opabinia_Grab_MashingBiteBreaksFree_Unhurt()
        {
            var keys = new TestKeys();
            try
            {
                var boss = SpawnOpabinia(Data(recovery: 5f), Far + new Vector2(-2f, 0f)); // no follow-up attack inside the test
                boss.Engage(PlayerHurtbox);
                while (!Grab.IsHeld) yield return new WaitForFixedUpdate();
                for (var i = 0; i < _bossRules.GrabEscapePresses; i++)
                {
                    keys.Queue(Key.J);
                    yield return null;
                    keys.Queue();
                    yield return null;
                }
                Assert.IsFalse(Grab.IsHeld, "broke free");
                yield return new WaitForSeconds(_bossRules.GrabHoldTime);
                Assert.AreEqual(_playerHealth.Max, _playerHealth.Current);
            }
            finally { keys.Remove(); }
        }

        [UnityTest]
        public IEnumerator Grab_MissesADashingPlayer()
        {
            yield return null;
            _player.Context.DashingUntil = Time.time + 1f;
            Assert.IsFalse(Grab.TryGrab(_player.transform, 3));
            _player.Context.DashingUntil = float.NegativeInfinity;
            Assert.IsTrue(Grab.TryGrab(_player.transform, 3));
            Grab.Release();
        }

        [UnityTest]
        public IEnumerator Stun_InterruptsTheGrab_AndReleasesThePlayer()
        {
            var boss = SpawnOpabinia(Data(stun: 5), Far + new Vector2(-2f, 0f));
            boss.Engage(PlayerHurtbox);
            while (!Grab.IsHeld) yield return new WaitForFixedUpdate();

            boss.GetComponent<Health>().TakeDamage(new DamageInfo(5, Vector2.left));
            Assert.IsTrue(boss.IsStunned);
            yield return new WaitForFixedUpdate();
            Assert.IsFalse(Grab.IsHeld);
        }

        [UnityTest]
        public IEnumerator Arena_EngagesAndClosesGates_WinSavesUnlocksAndOpens()
        {
            var hurdia = SpawnHurdia(Data(health: 10), Far + new Vector2(-8f, 6f));
            var gate = new GameObject("Gate");
            _spawned.Add(gate);
#if UNITY_EDITOR
            var reward = UnityEditor.AssetDatabase.LoadAssetAtPath<AbilityData>("Assets/_Project/Data/Abilities/Ability_MyomereDash.asset");
#else
            AbilityData reward = null;
#endif
            var arenaGo = new GameObject("Arena", typeof(BoxCollider2D));
            arenaGo.SetActive(false);
            arenaGo.transform.position = Far + new Vector2(0f, 20f);
            var box = arenaGo.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(4f, 4f);
            var arena = arenaGo.AddComponent<BossArena>();
            Fill(arena, ("_bossId", "hurdia"), ("_bosses", new Boss[] { hurdia }), ("_reward", reward), ("_gates", new[] { gate }));
            _spawned.Add(arenaGo);
            arenaGo.SetActive(true);
            var defeated = new List<string>();
            void Record(BossDefeated e) => defeated.Add(e.BossId);
            Services.Get<EventBus>().Subscribe<BossDefeated>(Record);
            try
            {
                yield return null;
                Assert.IsFalse(gate.activeSelf, "open before the fight");
                Assert.IsFalse(hurdia.IsEngaged);

                _playerBody.position = arenaGo.transform.position;
                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                Assert.IsTrue(gate.activeSelf, "closed during the fight");
                Assert.IsTrue(hurdia.IsEngaged);

                hurdia.GetComponent<Health>().TakeDamage(new DamageInfo(10, Vector2.right));
                yield return null;
                Assert.IsFalse(gate.activeSelf, "open after the win");
                CollectionAssert.Contains(Services.Get<EvolutionService>().Data.DefeatedBosses, "hurdia");
                Assert.IsTrue(Services.Get<EvolutionService>().HasAbility(reward.Id), "reward");
                CollectionAssert.AreEqual(new[] { "hurdia" }, defeated);
            }
            finally { Services.Get<EventBus>().Unsubscribe<BossDefeated>(Record); }
        }
    }
}

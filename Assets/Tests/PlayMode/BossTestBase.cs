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
    /// <summary>Shared rig for boss PlayMode tests: Boot loaded, the player parked far away, bosses built from code with test data.</summary>
    public abstract class BossTestBase
    {
        protected static readonly Vector2 Far = new(300f, 0f);
        protected PlayerController _player;
        protected Rigidbody2D _playerBody;
        protected Health _playerHealth;
        protected EnemyRules _rules;
        protected BossRules _bossRules;
        protected readonly List<Object> _spawned = new();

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

        protected static void Fill(object target, params (string field, object value)[] values)
        {
            for (var type = target.GetType(); type != null; type = type.BaseType)
                foreach (var (field, value) in values)
                    type.GetField(field, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly)?.SetValue(target, value);
        }

        protected T Make<T>(params (string field, object value)[] values) where T : ScriptableObject
        {
            var asset = ScriptableObject.CreateInstance<T>();
            Fill(asset, values);
            _spawned.Add(asset);
            return asset;
        }

        protected EnemyData Data(int health = 100, float speed = 4f, float recovery = 0.2f, int stun = 0) =>
            Make<EnemyData>(("_id", "boss_test"), ("_maxHealth", health), ("_speed", speed), ("_recovery", recovery), ("_stunThreshold", stun), ("_knockbackFactor", 0f));

        protected BossAttack Attack(string id, int phase = 1, float from = 1f, float windup = 0.1f, int damage = 1) =>
            Make<BossAttack>(("_id", id), ("_phase", phase), ("_fromHealth", from), ("_windup", windup), ("_damage", damage));

        protected T SpawnBoss<T>(EnemyData data, Vector2 at, BossAttack[] attacks, params (string field, object value)[] extra) where T : Boss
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

        protected Opabinia SpawnOpabinia(EnemyData data, Vector2 at, params BossAttack[] extra)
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

        protected Hurdia SpawnHurdia(EnemyData data, Vector2 at) =>
            SpawnBoss<Hurdia>(data, at, new[] { Attack("hurdia_charge"), Attack("hurdia_dig"), Attack("hurdia_double_charge", phase: 2, from: 0.5f) },
                ("_arenaWidth", 20f), ("_pebbleRadius", 0.2f));

        protected Hurtbox PlayerHurtbox => _player.GetComponent<Hurtbox>();
        protected PlayerGrab Grab => _player.GetComponent<PlayerGrab>();
    }
}

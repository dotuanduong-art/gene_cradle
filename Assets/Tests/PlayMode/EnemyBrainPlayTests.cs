using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 1 task 6 (D46): the enemy state machine, senses, contact damage, melee and flock cap. Test data and rules are built here.
    public class EnemyBrainPlayTests
    {
        private sealed class MeleeTestEnemy : Enemy
        {
            public readonly List<EnemyState> Entered = new();

            protected override void OnEnterState(EnemyState state) => Entered.Add(state);

            protected override bool InAttackRange(Hurtbox target) => Vector2.Distance(Body.position, target.transform.position) < 2f;
        }

        private static readonly Vector2 Far = new(300f, 0f);
        private PlayerController _player;
        private Health _playerHealth;
        private Hurtbox _playerHurtbox;
        private EnemyRules _rules;
        private readonly List<Object> _spawned = new();

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            _player = Object.FindAnyObjectByType<PlayerController>();
            _playerHealth = _player.GetComponent<Health>();
            _playerHurtbox = _player.GetComponent<Hurtbox>();
            var body = _player.GetComponent<Rigidbody2D>();
            body.position = Far;
            body.linearVelocity = Vector2.zero;
            yield return new WaitForFixedUpdate();

            _rules = Make<EnemyRules>(("_knockbackSpeed", 6f), ("_knockbackTime", 0.1f), ("_stunTime", 0.4f), ("_loseTargetTime", 0.5f));
        }

        [TearDown]
        public void Cleanup()
        {
            _playerHurtbox.Hidden = false;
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

        private EnemyData Data(int health = 100, int contact = 0, int attack = 0, float speed = 2f, float detect = 6f,
            float windup = 0f, float recovery = 0f, int stun = 0) =>
            Make<EnemyData>(("_id", "test"), ("_maxHealth", health), ("_contactDamage", contact), ("_attackDamage", attack), ("_speed", speed),
                ("_detectRange", detect), ("_windup", windup), ("_recovery", recovery), ("_stunThreshold", stun), ("_knockbackFactor", 1f));

        // Built inactive so the fields are set before Awake runs.
        private GameObject Blank(Vector2 at)
        {
            var go = new GameObject("TestEnemy") { layer = LayerMask.NameToLayer("EnemyBody") };
            go.SetActive(false);
            go.transform.position = at;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            go.AddComponent<CircleCollider2D>().radius = 0.4f;
            _spawned.Add(go);
            return go;
        }

        private T Spawn<T>(EnemyData data, Vector2 at, float patrolRadius = 0f) where T : Enemy
        {
            var go = Blank(at);
            var enemy = go.AddComponent<T>();
            Fill(enemy, ("_data", data), ("_rules", _rules), ("_patrolRadius", patrolRadius));
            go.SetActive(true);
            return enemy;
        }

        private static IEnumerator Steps(int count)
        {
            for (var i = 0; i < count; i++) yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator PlayerInRange_Chases_AndCloses()
        {
            var enemy = Spawn<Enemy>(Data(), Far + new Vector2(4f, 0f));
            yield return Steps(3);
            Assert.AreEqual(EnemyState.Chase, enemy.State);

            var before = Vector2.Distance(enemy.transform.position, Far);
            yield return new WaitForSeconds(0.5f);
            Assert.Less(Vector2.Distance(enemy.transform.position, Far), before - 0.5f);
        }

        [UnityTest]
        public IEnumerator PlayerOutOfRange_StaysIdle()
        {
            var enemy = Spawn<Enemy>(Data(detect: 3f), Far + new Vector2(5f, 0f));
            yield return Steps(10);

            Assert.AreEqual(EnemyState.Idle, enemy.State);
            Assert.IsNull(enemy.Target);
        }

        [UnityTest]
        public IEnumerator WallBetween_BlocksSight()
        {
            var wall = new GameObject("Wall", typeof(BoxCollider2D));
            _spawned.Add(wall);
            wall.transform.position = Far + new Vector2(2f, 0f);
            wall.GetComponent<BoxCollider2D>().size = new Vector2(0.5f, 6f);
            var enemy = Spawn<Enemy>(Data(), Far + new Vector2(4f, 0f));

            yield return Steps(10);

            Assert.IsNull(enemy.Target);
            Assert.AreEqual(EnemyState.Idle, enemy.State);
        }

        [UnityTest]
        public IEnumerator HiddenPlayer_IsNotSeen_AndTargetIsForgottenAfterLoseTime()
        {
            var enemy = Spawn<Enemy>(Data(), Far + new Vector2(3f, 0f), patrolRadius: 1f);
            yield return Steps(3);
            Assert.AreEqual(EnemyState.Chase, enemy.State);

            _playerHurtbox.Hidden = true;
            yield return new WaitForSeconds(_rules.LoseTargetTime * 0.4f);
            Assert.AreEqual(EnemyState.Chase, enemy.State, "still remembers the target");

            yield return new WaitForSeconds(_rules.LoseTargetTime + 0.3f);
            Assert.AreEqual(EnemyState.Patrol, enemy.State);
            Assert.IsNull(enemy.Target);
        }

        [UnityTest]
        public IEnumerator EnoughDamage_Stuns_ThenRecovers()
        {
            var enemy = Spawn<Enemy>(Data(stun: 10, detect: 0f), Far + new Vector2(0f, 5f));
            var health = enemy.GetComponent<Health>();
            yield return Steps(2);

            health.TakeDamage(new DamageInfo(6, Vector2.right));
            Assert.AreNotEqual(EnemyState.Stunned, enemy.State, "6 < 10");
            health.TakeDamage(new DamageInfo(6, Vector2.right));
            Assert.AreEqual(EnemyState.Stunned, enemy.State, "12 >= 10");

            yield return new WaitForSeconds(_rules.StunTime * 0.5f);
            health.TakeDamage(new DamageInfo(12, Vector2.right)); // would re-stun and restart the timer if it counted
            yield return new WaitForSeconds(_rules.StunTime * 0.5f + 0.2f);
            Assert.AreNotEqual(EnemyState.Stunned, enemy.State, "no stun-lock");
            health.TakeDamage(new DamageInfo(6, Vector2.right));
            Assert.AreNotEqual(EnemyState.Stunned, enemy.State, "hits taken while stunned did not count");
        }

        [UnityTest]
        public IEnumerator Death_RaisesEnemyKilledOnce_AndSwitchesOff()
        {
            var enemy = Spawn<Enemy>(Data(health: 10), Far + new Vector2(0f, 5f));
            var bus = Services.Get<EventBus>();
            var kills = 0;
            void Count(EnemyKilled e) => kills++;
            bus.Subscribe<EnemyKilled>(Count);
            try
            {
                yield return Steps(2);
                enemy.GetComponent<Health>().TakeDamage(new DamageInfo(10, Vector2.right));
                yield return Steps(3);

                Assert.AreEqual(1, kills);
                Assert.IsFalse(enemy.gameObject.activeSelf);
            }
            finally { bus.Unsubscribe<EnemyKilled>(Count); }
        }

        [UnityTest]
        public IEnumerator ContactDamage_HurtsThePlayer()
        {
            var go = Blank(Far);
            var touch = new GameObject("Touch", typeof(CircleCollider2D)) { layer = LayerMask.NameToLayer("EnemyAttack") };
            touch.transform.SetParent(go.transform, false);
            touch.GetComponent<CircleCollider2D>().isTrigger = true;
            touch.AddComponent<ContactDamage>();
            var enemy = go.AddComponent<Enemy>();
            Fill(enemy, ("_data", Data(contact: 1, detect: 0f)), ("_rules", _rules));
            var before = _playerHealth.Current;

            go.SetActive(true);
            yield return new WaitForSeconds(0.3f);

            Assert.Less(_playerHealth.Current, before);
        }

        [UnityTest]
        public IEnumerator Melee_WindsUp_StrikesThePlayer_ThenRecovers()
        {
            var go = Blank(Far + new Vector2(-1f, 0f));
            var box = new GameObject("Hitbox", typeof(BoxCollider2D), typeof(Hitbox)) { layer = LayerMask.NameToLayer("EnemyAttack") };
            box.transform.SetParent(go.transform, false);
            box.GetComponent<BoxCollider2D>().isTrigger = true;
            var enemy = go.AddComponent<MeleeTestEnemy>(); // before MeleeAttack, which requires an Enemy
            var melee = go.AddComponent<MeleeAttack>();
            Fill(melee, ("_hitbox", box.GetComponent<Hitbox>()), ("_localCenter", new Vector2(0.8f, 0f)), ("_size", Vector2.one));
            Fill(enemy, ("_data", Data(attack: 1, windup: 0.2f, recovery: 0.3f)), ("_rules", _rules));
            var before = _playerHealth.Current;

            go.SetActive(true);
            yield return new WaitForSeconds(1f);

            var entered = enemy.Entered;
            var windup = entered.IndexOf(EnemyState.Windup);
            Assert.GreaterOrEqual(windup, 0);
            Assert.Greater(entered.IndexOf(EnemyState.Attack), windup);
            Assert.Greater(entered.IndexOf(EnemyState.Recover), entered.IndexOf(EnemyState.Attack));
            Assert.Less(_playerHealth.Current, before);
        }

        [UnityTest]
        public IEnumerator FlockBeyondRoomCap_SwitchesTheExtraOneOff()
        {
            var settings = Make<FlockSettings>(("_neighborRadius", 2f), ("_separationDistance", 1f), ("_maxPerRoom", 2));
            var data = Data(detect: 0f);
            var members = new List<GameObject>();
            for (var i = 0; i < 3; i++)
            {
                var go = Blank(Far + new Vector2(0f, 5f + i * 3f));
                var enemy = go.AddComponent<Enemy>();
                Fill(enemy, ("_data", data), ("_rules", _rules));
                Fill(go.AddComponent<FlockAgent>(), ("_settings", settings));
                members.Add(go);
            }
            LogAssert.Expect(LogType.Warning, new Regex("Flock cap 2"));

            foreach (var m in members) m.SetActive(true);
            yield return Steps(3);

            Assert.IsTrue(members[0].activeSelf);
            Assert.IsTrue(members[1].activeSelf);
            Assert.IsFalse(members[2].activeSelf, "the third member is over the cap");
        }
    }
}

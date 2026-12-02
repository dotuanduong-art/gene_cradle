using System.Collections;
using System.Collections.Generic;
using System.Reflection;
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
    // Phase 1 task 7 (D47): behaviour of the chapter 1 species. Data, rules and bodies are built here, not loaded from prefabs.
    public class SpeciesPlayTests
    {
        private static readonly Vector2 Far = new(300f, 0f);
        private Rigidbody2D _playerBody;
        private Health _playerHealth;
        private EnemyRules _rules;
        private readonly List<Object> _spawned = new();

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            var player = Object.FindAnyObjectByType<PlayerController>();
            _playerHealth = player.GetComponent<Health>();
            _playerBody = player.GetComponent<Rigidbody2D>();
            _playerBody.position = Far;
            _playerBody.linearVelocity = Vector2.zero;
            yield return new WaitForFixedUpdate();

            _rules = Make<EnemyRules>(("_knockbackSpeed", 6f), ("_knockbackTime", 0.1f), ("_stunTime", 0.4f), ("_loseTargetTime", 0.5f),
                ("_isoxysShellTime", 0.5f), ("_wiwaxiaScaleArmor", 3), ("_vauxiaPullSpeed", 2f), ("_ctenophoreLureRadius", 5f), ("_ctenophoreLureKeep", 1.5f));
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

        private EnemyData Data(int health = 100, int attack = 0, float speed = 2f, float detect = 6f, float windup = 0f, float recovery = 0f, int stun = 0) =>
            Make<EnemyData>(("_id", "test"), ("_maxHealth", health), ("_attackDamage", attack), ("_speed", speed), ("_detectRange", detect),
                ("_windup", windup), ("_recovery", recovery), ("_stunThreshold", stun), ("_knockbackFactor", 1f));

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

        private Hitbox AddHitbox(GameObject go)
        {
            var box = new GameObject("Hitbox", typeof(BoxCollider2D), typeof(Hitbox)) { layer = LayerMask.NameToLayer("EnemyAttack") };
            box.transform.SetParent(go.transform, false);
            box.GetComponent<BoxCollider2D>().isTrigger = true;
            return box.GetComponent<Hitbox>();
        }

        // The Enemy must already be on the object: MeleeAttack requires it.
        private void AddMelee(GameObject go, Vector2 center, Vector2 size) =>
            Fill(go.AddComponent<MeleeAttack>(), ("_hitbox", AddHitbox(go)), ("_localCenter", center), ("_size", size));

        private static IEnumerator Steps(int count)
        {
            for (var i = 0; i < count; i++) yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator Isoxys_ShutsAfterAHit_ThenOpensAgain()
        {
            var enemy = Spawn<Isoxys>(Data(detect: 0f), Far + new Vector2(0f, 5f), patrolRadius: 1f);
            var health = enemy.GetComponent<Health>();
            yield return Steps(2);

            health.TakeDamage(new DamageInfo(5, Vector2.up));
            health.TakeDamage(new DamageInfo(5, Vector2.up));
            Assert.AreEqual(95, health.Current, "the second hit met the shell");

            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual(0f, enemy.GetComponent<Rigidbody2D>().linearVelocity.magnitude, 0.01f, "stands still while shut");

            yield return new WaitForSeconds(_rules.IsoxysShellTime);
            health.TakeDamage(new DamageInfo(5, Vector2.up));
            Assert.AreEqual(90, health.Current, "shell open again");
        }

        [UnityTest]
        public IEnumerator Trilobite_CurlsWhenPlayerIsNear_OnlyAHitFromAboveGetsThrough()
        {
            var enemy = Spawn<Trilobite>(Data(), Far + new Vector2(3f, 0f));
            var health = enemy.GetComponent<Health>();
            yield return Steps(3);
            Assert.IsTrue(enemy.IsCurled);

            health.TakeDamage(new DamageInfo(5, Vector2.right));
            Assert.AreEqual(100, health.Current, "a side hit bounces off");
            health.TakeDamage(new DamageInfo(5, Vector2.down));
            Assert.AreEqual(95, health.Current, "the pogo lands");
        }

        [UnityTest]
        public IEnumerator Trilobite_NotCurledWithoutPlayer_TakesSideHits()
        {
            var enemy = Spawn<Trilobite>(Data(detect: 0f), Far + new Vector2(0f, 5f));
            yield return Steps(3);

            Assert.IsFalse(enemy.IsCurled);
            enemy.GetComponent<Health>().TakeDamage(new DamageInfo(5, Vector2.right));
            Assert.AreEqual(95, enemy.GetComponent<Health>().Current);
        }

        [UnityTest]
        public IEnumerator Crawler_SteersOnlyAlongX_KeepsVerticalVelocity()
        {
            var enemy = Spawn<Trilobite>(Data(detect: 0f), Far + new Vector2(0f, 5f), patrolRadius: 3f);
            var rb = enemy.GetComponent<Rigidbody2D>();
            yield return Steps(1);

            rb.linearVelocity = new Vector2(0f, 3f);
            yield return Steps(3);

            Assert.AreEqual(3f, rb.linearVelocity.y, 0.01f);
            Assert.AreNotEqual(0f, rb.linearVelocity.x);
        }

        [UnityTest]
        public IEnumerator Hallucigenia_BlocksHitsFromAbove_SideHitsLand()
        {
            var enemy = Spawn<Hallucigenia>(Data(detect: 0f), Far + new Vector2(0f, 5f));
            var health = enemy.GetComponent<Health>();
            yield return Steps(2);

            health.TakeDamage(new DamageInfo(5, Vector2.down));
            Assert.AreEqual(100, health.Current, "spines on the back");
            health.TakeDamage(new DamageInfo(5, Vector2.right));
            Assert.AreEqual(95, health.Current);
        }

        [UnityTest]
        public IEnumerator Wiwaxia_ScalesCutDamage_BreakWhileStunned_GrowBack()
        {
            var enemy = Spawn<Wiwaxia>(Data(stun: 15, detect: 0f), Far + new Vector2(0f, 5f));
            var health = enemy.GetComponent<Health>();
            yield return Steps(2);

            health.TakeDamage(new DamageInfo(5, Vector2.right));
            Assert.AreEqual(98, health.Current, "5 - armor 3");
            health.TakeDamage(new DamageInfo(10, Vector2.right));
            Assert.AreEqual(91, health.Current, "10 - armor 3; 15 taken in all: stunned");
            Assert.AreEqual(EnemyState.Stunned, enemy.State);

            health.TakeDamage(new DamageInfo(5, Vector2.right));
            Assert.AreEqual(86, health.Current, "scales broken: full damage");

            yield return new WaitForSeconds(_rules.StunTime + 0.2f);
            Assert.AreNotEqual(EnemyState.Stunned, enemy.State);
            health.TakeDamage(new DamageInfo(5, Vector2.right));
            Assert.AreEqual(84, health.Current, "scales grew back");
        }

        [UnityTest]
        public IEnumerator Ottoia_HidesInMud_BubblesThenBitesDown_ThenHidesAgain()
        {
            var go = Blank(Far + new Vector2(0f, 3f));
            var sprite = go.AddComponent<SpriteRenderer>();
            var bubbles = new GameObject("Bubbles");
            bubbles.transform.SetParent(go.transform, false);
            var enemy = go.AddComponent<Ottoia>();
            AddMelee(go, Vector2.zero, new Vector2(2.5f, 3f));
            Fill(enemy, ("_data", Data(health: 15, attack: 1, speed: 0f, detect: 2f, windup: 0.3f, recovery: 0.3f)), ("_rules", _rules), ("_bubbles", bubbles));
            var collider = go.GetComponent<Collider2D>();
            go.SetActive(true);
            yield return Steps(3);

            Assert.IsTrue(enemy.IsHidden);
            Assert.IsFalse(sprite.enabled);
            Assert.IsFalse(collider.enabled, "cannot be hit while hidden");

            var before = _playerHealth.Current;
            _playerBody.position = Far + new Vector2(0f, 2f);
            yield return Steps(3);
            Assert.AreEqual(EnemyState.Windup, enemy.State);
            Assert.IsTrue(bubbles.activeSelf, "mud bubbling warns");
            Assert.IsTrue(enemy.IsHidden);

            yield return new WaitForSeconds(0.45f);
            Assert.Less(_playerHealth.Current, before, "bitten");
            Assert.IsFalse(enemy.IsHidden, "shows itself while it bites");
            Assert.IsTrue(collider.enabled);
            Assert.IsFalse(bubbles.activeSelf);

            _playerBody.position = Far + new Vector2(0f, -10f);
            yield return new WaitForSeconds(_rules.LoseTargetTime + 1.2f);
            Assert.IsTrue(enemy.IsHidden);
            Assert.IsFalse(collider.enabled);
        }

        [UnityTest]
        public IEnumerator Vauxia_PullsPlayerInRange()
        {
            SpawnVauxia(Far + new Vector2(4f, 0f));
            yield return new WaitForSeconds(1f);

            Assert.Greater(_playerBody.position.x - Far.x, 1f);
        }

        [UnityTest]
        public IEnumerator Vauxia_PlayerSwimmingAway_Escapes()
        {
            SpawnVauxia(Far + new Vector2(4f, 0f)); // range 5: the player starts 4 inside it
            var keys = new TestKeys();
            try
            {
                keys.Hold(UnityEngine.InputSystem.Key.A);
                yield return new WaitForSeconds(2f);
                Assert.Less(_playerBody.position.x, Far.x - 1f, "swimming beats the pull");
            }
            finally { keys.Remove(); }
        }

        [UnityTest]
        public IEnumerator Vauxia_IgnoresPlayerOutOfRange()
        {
            SpawnVauxia(Far + new Vector2(8f, 0f));
            yield return new WaitForSeconds(1f);

            Assert.AreEqual(Far.x, _playerBody.position.x, 0.1f);
        }

        private void SpawnVauxia(Vector2 at)
        {
            var go = new GameObject("Vauxia");
            go.SetActive(false);
            go.transform.position = at;
            Fill(go.AddComponent<Vauxia>(), ("_data", Data(detect: 5f)), ("_rules", _rules));
            go.SetActive(true);
            _spawned.Add(go);
        }

        [UnityTest]
        public IEnumerator Haikouichthys_ChasesWhileFleeingFlockMemberRunsAway()
        {
            var settings = Make<FlockSettings>(("_neighborRadius", 2f), ("_separationDistance", 1f), ("_separationWeight", 1f), ("_alignmentWeight", 1f),
                ("_cohesionWeight", 1f), ("_fleeWeight", 2f), ("_maxPerRoom", 40));
            Enemy Member(float x, bool flees)
            {
                var go = Blank(Far + new Vector2(x, 0f));
                var enemy = go.AddComponent<Enemy>();
                Fill(enemy, ("_data", Data()), ("_rules", _rules)); // own Data per member: they are not neighbours
                Fill(go.AddComponent<FlockAgent>(), ("_settings", settings), ("_fleesPlayer", flees));
                go.SetActive(true);
                return enemy;
            }

            var chaser = Member(4f, false);
            var runner = Member(-4f, true);
            yield return new WaitForSeconds(0.5f);

            Assert.Less(chaser.transform.position.x - Far.x, 3.5f, "closes in");
            Assert.Greater(Far.x - runner.transform.position.x, 4.5f, "backs off");
        }

        [UnityTest]
        public IEnumerator Leanchoilia_StrikesFromFurtherThanAShortBiter()
        {
            Enemy Biter(float centerX, float width)
            {
                var go = Blank(Far + new Vector2(-2.5f, 0f));
                var enemy = go.AddComponent<Enemy>();
                AddMelee(go, new Vector2(centerX, 0f), new Vector2(width, 0.8f));
                Fill(enemy, ("_data", Data(attack: 1, speed: 0f, windup: 0.1f, recovery: 0.1f)), ("_rules", _rules));
                go.SetActive(true);
                return enemy;
            }

            var before = _playerHealth.Current;
            var shortBiter = Biter(0.6f, 0.8f); // reach 1
            yield return new WaitForSeconds(0.8f);
            Assert.AreEqual(before, _playerHealth.Current, "2.5 away is out of its reach");
            Object.Destroy(shortBiter.gameObject);
            yield return Steps(2);

            Biter(1.8f, 2.4f); // reach 3
            yield return new WaitForSeconds(0.8f);
            Assert.Less(_playerHealth.Current, before);
        }
    }
}

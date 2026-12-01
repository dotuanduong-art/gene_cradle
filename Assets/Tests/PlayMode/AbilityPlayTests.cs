using System.Collections;
using System.Reflection;
using Gene.Core;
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
    // Phase 1 task 1: abilities stay off until unlocked; each one crosses its gate, and only it does.
    public class AbilityPlayTests
    {
        private PlayerController _player;
        private Rigidbody2D _rb;
        private EvolutionService _evolution;
        private TestKeys _keys;

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            _player = Object.FindAnyObjectByType<PlayerController>();
            _rb = _player.GetComponent<Rigidbody2D>();
            _evolution = Services.Get<EvolutionService>();
            _keys = new TestKeys();
        }

        [TearDown]
        public void RemoveKeys() => _keys.Remove();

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

        private IEnumerator PlacePlayer(Vector2 position)
        {
            _player.transform.position = position;
            _rb.position = position;
            _rb.linearVelocity = Vector2.zero;
            yield return new WaitForFixedUpdate();
        }

        [UnityTest]
        public IEnumerator Abilities_DisabledUntilUnlocked()
        {
            var dash = _player.GetComponent<MyomereDash>();
            var burrow = _player.GetComponent<Burrow>();
            Assert.IsFalse(dash.enabled);
            Assert.IsFalse(burrow.enabled);

            _evolution.UnlockAbility(dash.Data.Id);
            yield return null;
            Assert.IsTrue(dash.enabled);
            Assert.IsFalse(burrow.enabled);
        }

        [UnityTest]
        public IEnumerator Dash_SetsSpeedAndInvulnerability_ThenCooldown()
        {
            var dash = _player.GetComponent<MyomereDash>();
            _evolution.UnlockAbility(dash.Data.Id);
            yield return PlacePlayer(new Vector2(100f, 50f));

            Assert.IsTrue(dash.TryDash());
            Assert.AreEqual(dash.Data.Power, _rb.linearVelocity.magnitude, 1e-3f);
            Assert.IsTrue(_player.IsDashing);
            Assert.IsTrue(_player.Context.Health.Model.IsInvulnerable(Time.time));
            Assert.IsFalse(dash.TryDash(), "on cooldown");

            yield return new WaitForFixedUpdate();
            Assert.AreEqual(dash.Data.Power, _rb.linearVelocity.magnitude, 1e-3f, "swimming leaves the dash speed alone");
            yield return new WaitForSeconds(dash.Data.Cooldown);
            Assert.IsFalse(_player.IsDashing);
            Assert.IsTrue(dash.TryDash());
        }

        private static void MakeCurrent()
        {
            // 1 unit thick, pushing left, between x = 101 and 102.
            var go = new GameObject("Current", typeof(BoxCollider2D));
            go.transform.SetPositionAndRotation(new Vector3(101.5f, 0f), Quaternion.Euler(0f, 0f, 180f));
            var box = go.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(1f, 10f);
            var current = go.AddComponent<WaterCurrent>();
            SetField(current, "_rules", Load<WorldRules>("Assets/_Project/Data/World/WorldRules.asset"));
        }

        [UnityTest]
        public IEnumerator StrongCurrent_SwimmingCannotCross()
        {
            MakeCurrent();
            yield return PlacePlayer(new Vector2(99.5f, 0f));
            _keys.Hold(Key.D);
            yield return new WaitForSeconds(1.5f);
            Assert.Less(_rb.position.x, 101f);
        }

        [UnityTest]
        public IEnumerator StrongCurrent_DashCrosses()
        {
            var dash = _player.GetComponent<MyomereDash>();
            _evolution.UnlockAbility(dash.Data.Id);
            MakeCurrent();
            yield return PlacePlayer(new Vector2(100.2f, 0f));
            _keys.Hold(Key.D);
            yield return null;
            Assert.IsTrue(dash.TryDash());
            yield return new WaitForSeconds(0.6f);
            Assert.Greater(_rb.position.x, 102.75f, "body fully past the current");
        }

        private static Collider2D MakeMat()
        {
            var go = new GameObject("Mat", typeof(BoxCollider2D));
            go.transform.position = new Vector3(200f, 0f);
            go.GetComponent<BoxCollider2D>().size = new Vector2(6f, 0.5f);
            go.AddComponent<MicrobialMat>();
            return go.GetComponent<Collider2D>();
        }

        [UnityTest]
        public IEnumerator MicrobialMat_BlocksWithoutBurrow()
        {
            MakeMat();
            yield return PlacePlayer(new Vector2(200f, 1f));
            _keys.Hold(Key.S);
            yield return new WaitForSeconds(1.5f);
            Assert.Greater(_rb.position.y, 0.25f);
        }

        [UnityTest]
        public IEnumerator MicrobialMat_BurrowPassesThroughCappedThenRestoresCollision()
        {
            var burrow = _player.GetComponent<Burrow>();
            _evolution.UnlockAbility(burrow.Data.Id);
            var mat = MakeMat();
            yield return PlacePlayer(new Vector2(200f, 1f));
            _keys.Hold(Key.S);

            var burrowed = false;
            var start = Time.time;
            while (Time.time - start < 2.5f && _rb.position.y > -1.5f)
            {
                yield return new WaitForFixedUpdate();
                if (!_player.Context.IsBurrowed) continue;
                burrowed = true;
                Assert.LessOrEqual(_rb.linearVelocity.magnitude, burrow.Data.Power + 1e-3f);
            }
            Assert.IsTrue(burrowed, "was inside the mat");
            Assert.LessOrEqual(_rb.position.y, -1.5f, "came out below");

            yield return new WaitForSeconds(0.1f);
            Assert.IsFalse(_player.Context.IsBurrowed);
            Assert.IsFalse(Physics2D.GetIgnoreCollision(_player.GetComponent<CapsuleCollider2D>(), mat));
        }

        [UnityTest]
        public IEnumerator FakeWallGate_BlockerRemovedWhenAbilityUnlocked()
        {
            var eye = Load<AbilityData>("Assets/_Project/Data/Abilities/Ability_CompoundEye.asset");
            var blocker = new GameObject("Blocker", typeof(BoxCollider2D));
            var gateObject = new GameObject("Gate");
            gateObject.SetActive(false);
            var gate = gateObject.AddComponent<AbilityGate>();
            SetField(gate, "_required", eye);
            SetField(gate, "_blocker", blocker);
            gateObject.SetActive(true);
            yield return null;
            Assert.IsTrue(blocker.activeSelf);

            _evolution.UnlockAbility(eye.Id);
            Assert.IsFalse(blocker.activeSelf);
        }
    }
}

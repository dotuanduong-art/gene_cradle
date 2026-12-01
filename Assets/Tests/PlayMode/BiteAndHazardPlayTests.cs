using System.Collections;
using Gene.Combat;
using Gene.Enemies;
using Gene.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // T10: Boot + Sandbox, the way the playtest runs them.
    public class BiteAndHazardPlayTests
    {
        private PlayerController _player;
        private BiteAttack _bite;
        private Health _health;

        [UnitySetUp]
        public IEnumerator LoadBootAndSandbox()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Project/Scenes/Dev/Sandbox.unity", new LoadSceneParameters(LoadSceneMode.Additive));
#endif
            _player = Object.FindAnyObjectByType<PlayerController>();
            _bite = _player.GetComponent<BiteAttack>();
            _health = _player.GetComponent<Health>();
        }

        private IEnumerator PlacePlayer(Vector2 position)
        {
            var rb = _player.GetComponent<Rigidbody2D>();
            _player.transform.position = position;
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
            yield return new WaitForFixedUpdate();
        }

        private static TrainingDummy FirstDummy() => Object.FindObjectsByType<TrainingDummy>(FindObjectsSortMode.InstanceID)[0];

        [UnityTest]
        public IEnumerator BitingDummy_KillsItAfterThreeBites_RespectingCooldown()
        {
            var dummy = FirstDummy();
            var dummyHealth = dummy.GetComponent<Health>();
            yield return PlacePlayer((Vector2)dummy.transform.position + new Vector2(-1.5f, 0.4f));

            Assert.IsTrue(_bite.TryBite(Vector2.right));
            Assert.AreEqual(10, dummyHealth.Current);
            Assert.IsFalse(_bite.TryBite(Vector2.right), "still on cooldown");

            for (var i = 0; i < 2; i++)
            {
                yield return new WaitForSeconds(_player.Profile.BiteCooldown);
                Assert.IsTrue(_bite.TryBite(Vector2.right));
            }
            Assert.IsTrue(dummyHealth.IsDead);
            yield return null;
            Assert.IsFalse(dummy.gameObject.activeSelf, "dead dummy disappears");
        }

        [UnityTest]
        public IEnumerator UpAndDownBites_HitAboveAndBelow_SideBiteMisses()
        {
            var dummy = FirstDummy();
            var dummyHealth = dummy.GetComponent<Health>();
            Vector2 d = dummy.transform.position;

            yield return PlacePlayer(d + new Vector2(0f, -1f)); // dummy is above
            _bite.TryBite(Vector2.right);
            Assert.AreEqual(15, dummyHealth.Current, "side bite misses a target overhead");

            yield return new WaitForSeconds(_player.Profile.BiteCooldown);
            _bite.TryBite(Vector2.up);
            Assert.AreEqual(10, dummyHealth.Current, "up bite hits");

            yield return PlacePlayer(d + new Vector2(0f, 1.8f)); // dummy is below
            yield return new WaitForSeconds(_player.Profile.BiteCooldown);
            _bite.TryBite(Vector2.down);
            Assert.AreEqual(5, dummyHealth.Current, "down bite hits");
        }

        [UnityTest]
        public IEnumerator Spikes_HurtOnce_KnockBack_InvulnerableForOneSecond()
        {
            var max = _health.Max;
            var spikeSpot = new Vector2(-8f, -11.6f);
            yield return PlacePlayer(spikeSpot);
            yield return new WaitForFixedUpdate();

            Assert.AreEqual(max - 1, _health.Current, "spikes deal env_damage");
            Assert.Greater(_player.GetComponent<Rigidbody2D>().linearVelocity.y, 0f, "knocked back away from the spikes");

            var start = Time.time;
            while (Time.time - start < _player.Profile.HurtInvulnTime * 0.8f)
                yield return PlacePlayer(spikeSpot); // keep standing in the spikes
            Assert.AreEqual(max - 1, _health.Current, "invulnerable after the hit");

            while (Time.time - start < _player.Profile.HurtInvulnTime + 0.2f)
                yield return PlacePlayer(spikeSpot);
            Assert.AreEqual(max - 2, _health.Current, "hurt again once invulnerability ends");
        }
    }
}

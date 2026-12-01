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
    // T13: down-bite on a Hurtbox or a Bounceable bounces; side bites, plain walls and open water do not.
    public class PogoPlayTests
    {
        private PlayerController _player;
        private BiteAttack _bite;
        private Rigidbody2D _rb;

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
            _rb = _player.GetComponent<Rigidbody2D>();
            Object.FindAnyObjectByType<HitFeedback>().Settings.HitstopEnabled = false; // keep time running for velocity checks
        }

        [TearDown]
        public void RestoreSettings()
        {
            var feedback = Object.FindAnyObjectByType<HitFeedback>();
            if (feedback) feedback.Settings.HitstopEnabled = true;
            Time.timeScale = 1f;
        }

        private IEnumerator PlacePlayer(Vector2 position)
        {
            _player.transform.position = position;
            _rb.position = position;
            _rb.linearVelocity = Vector2.zero;
            yield return new WaitForFixedUpdate();
        }

        private static Health FirstDummy() => Object.FindObjectsByType<TrainingDummy>(FindObjectsSortMode.InstanceID)[0].GetComponent<Health>();

        [UnityTest]
        public IEnumerator DownBiteOnDummy_BouncesToPogoSpeed_HoldsThenSlows_DealsPogoDamage()
        {
            var dummy = FirstDummy();
            yield return PlacePlayer((Vector2)dummy.transform.position + new Vector2(0f, 1.8f));

            _bite.TryBite(Vector2.down);
            Assert.AreEqual(_player.Profile.PogoBounceSpeed, _rb.linearVelocity.y);
            Assert.AreEqual(dummy.Max - _player.Profile.PogoDamage, dummy.Current);

            // Count whole fixed steps: comparing Time.time differences flips at a step boundary once Time.time is large.
            var heldSteps = Mathf.FloorToInt(_player.Profile.PogoNoDecelTime / Time.fixedDeltaTime + 1e-3f) - 1;
            for (var i = 0; i < heldSteps; i++)
            {
                yield return new WaitForFixedUpdate();
                Assert.AreEqual(_player.Profile.PogoBounceSpeed, _rb.linearVelocity.y, "no slowdown yet");
            }
            yield return new WaitForSeconds(0.2f);
            Assert.Less(_rb.linearVelocity.y, _player.Profile.PogoBounceSpeed, "swim deceleration after the hold");
        }

        [UnityTest]
        public IEnumerator DownBiteOnBounceable_Bounces()
        {
            var block = GameObject.FindGameObjectWithTag("Bounceable");
            var top = block.GetComponent<Collider2D>().bounds.max.y;
            yield return PlacePlayer(new Vector2(block.transform.position.x, top + 0.5f));

            _bite.TryBite(Vector2.down);
            Assert.AreEqual(_player.Profile.PogoBounceSpeed, _rb.linearVelocity.y);
        }

        [UnityTest]
        public IEnumerator SideBite_PlainWall_OpenWater_DoNotBounce()
        {
            var dummy = FirstDummy();
            yield return PlacePlayer((Vector2)dummy.transform.position + new Vector2(-1.5f, 0.4f));
            _bite.TryBite(Vector2.right);
            Assert.AreEqual(dummy.Max - _player.Profile.BiteDamage, dummy.Current, "side bite hits");
            Assert.AreEqual(0f, _rb.linearVelocity.y, "but does not bounce");

            yield return PlacePlayer(new Vector2(5f, -11.5f)); // floor just below, not Bounceable
            yield return new WaitForSeconds(_player.Profile.BiteCooldown);
            _bite.TryBite(Vector2.down);
            Assert.AreEqual(0f, _rb.linearVelocity.y, "plain wall");

            yield return PlacePlayer(new Vector2(5f, 0f)); // open water
            yield return new WaitForSeconds(_player.Profile.BiteCooldown);
            _bite.TryBite(Vector2.down);
            Assert.AreEqual(0f, _rb.linearVelocity.y, "nothing below");
        }
    }
}

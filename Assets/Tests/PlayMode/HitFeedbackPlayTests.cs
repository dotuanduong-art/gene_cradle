using System.Collections;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // T11: hits on a Sandbox dummy drive hitstop, shake and flash; each can be turned off.
    public class HitFeedbackPlayTests
    {
        private static readonly int FlashId = Shader.PropertyToID("_FlashAmount");
        private FeedbackSettings _settings;
        private (bool, bool, bool, float) _saved;
        private Health _dummy;

        [UnitySetUp]
        public IEnumerator LoadBootAndSandbox()
        {
            SceneManager.LoadScene("Boot");
            yield return null;
#if UNITY_EDITOR
            yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                "Assets/_Project/Scenes/Dev/Sandbox.unity", new LoadSceneParameters(LoadSceneMode.Additive));
#endif
            _settings = Object.FindAnyObjectByType<HitFeedback>().Settings;
            _saved = (_settings.HitstopEnabled, _settings.FlashEnabled, _settings.ShakeEnabled, _settings.ShakeStrength);
            _dummy = Object.FindAnyObjectByType<TrainingDummy>().GetComponent<Health>();
            Time.timeScale = 1f;
            CinemachineImpulseManager.Instance.Clear(); // impulses outlive scene loads
        }

        [TearDown]
        public void RestoreSettings()
        {
            // The settings asset is shared; play-mode edits would stick to it.
            (_settings.HitstopEnabled, _settings.FlashEnabled, _settings.ShakeEnabled, _settings.ShakeStrength) = _saved;
            Time.timeScale = 1f;
        }

        private void Hit() => _dummy.TakeDamage(new DamageInfo(1, Vector2.right));

        private static IEnumerator WaitRealtime(float seconds)
        {
            var end = Time.realtimeSinceStartup + seconds;
            while (Time.realtimeSinceStartup < end) yield return null;
        }

        [UnityTest]
        public IEnumerator Hitstop_WhilePaused_NeverUnfreezesTime_AndResumeRestoresBaseScale()
        {
            var pause = Services.Get<GamePause>();
            Hit();
            pause.Push(); // a pause that begins during the hitstop
            pause.Apply();
            yield return WaitRealtime(0.2f); // the hitstop ends meanwhile
            Assert.AreEqual(0f, Time.timeScale, "hitstop end must not unfreeze a paused game");

            Hit();
            Assert.AreEqual(0f, Time.timeScale);
            yield return WaitRealtime(0.2f);
            Assert.AreEqual(0f, Time.timeScale);

            pause.Pop();
            pause.Apply();
            Assert.AreEqual(pause.BaseScale, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator Hitstop_FreezesThenRestoresPreviousTimeScale()
        {
            Time.timeScale = 0.5f;
            Hit();
            Assert.AreEqual(0f, Time.timeScale);
            yield return WaitRealtime(0.2f);
            Assert.AreEqual(0.5f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator RepeatedHits_DoNotLeaveTimeFrozen()
        {
            for (var i = 0; i < 10; i++)
            {
                Hit();
                yield return null;
            }
            Assert.AreEqual(0f, Time.timeScale);
            yield return WaitRealtime(0.2f);
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator HitstopOff_LeavesTimeScaleAlone()
        {
            _settings.HitstopEnabled = false;
            Hit();
            Assert.AreEqual(1f, Time.timeScale);
            yield return null;
            Assert.AreEqual(1f, Time.timeScale);
        }

        [UnityTest]
        public IEnumerator Shake_ZeroPercentSendsNoImpulse_FullSendsOne()
        {
            _settings.HitstopEnabled = false;
            Vector3 at = Camera.main.transform.position;

            _settings.ShakeStrength = 0f;
            Hit();
            yield return null;
            Assert.IsFalse(CinemachineImpulseManager.Instance.GetImpulseAt(at, true, ~0, out _, out _), "0% shake");

            _settings.ShakeStrength = 1f;
            Hit();
            yield return null;
            Assert.IsTrue(CinemachineImpulseManager.Instance.GetImpulseAt(at, true, ~0, out _, out _), "100% shake");
        }

        [UnityTest]
        public IEnumerator Flash_TurnsWhiteBriefly_AndCanBeTurnedOff()
        {
            _settings.HitstopEnabled = false;
            var sr = _dummy.GetComponent<SpriteRenderer>();
            var block = new MaterialPropertyBlock();

            Hit();
            sr.GetPropertyBlock(block);
            Assert.AreEqual(1f, block.GetFloat(FlashId));
            yield return WaitRealtime(0.2f);
            sr.GetPropertyBlock(block);
            Assert.AreEqual(0f, block.GetFloat(FlashId));

            _settings.FlashEnabled = false;
            Hit();
            sr.GetPropertyBlock(block);
            Assert.AreEqual(0f, block.GetFloat(FlashId));
        }
    }
}

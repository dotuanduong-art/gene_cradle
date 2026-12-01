using System.Collections;
using Gene.Combat;
using Gene.Core;
using Gene.Evolution;
using Gene.Player;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 1 task 5: low-oxygen water drains the breath and then hearts; dark water dims the light; Mắt kép widens sight.
    public class OxygenVisionPlayTests
    {
        private PlayerController _player;
        private Rigidbody2D _body;

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            _player = Object.FindAnyObjectByType<PlayerController>();
            _body = _player.GetComponent<Rigidbody2D>();
            _body.position = new Vector2(300f, 0f);
            yield return new WaitForFixedUpdate();
        }

        [TearDown]
        public void RestoreTime() => Time.timeScale = 1f;

        private static GameObject Zone<T>(Vector2 at) where T : Component
        {
            var go = new GameObject(typeof(T).Name, typeof(BoxCollider2D));
            go.transform.position = at;
            var box = go.GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(10f, 10f);
            go.AddComponent<T>();
            return go;
        }

        [UnityTest]
        public IEnumerator HypoxicZone_DrainsBreath_ThenHearts_LeavingRefills()
        {
            var oxygen = _player.GetComponent<PlayerOxygen>();
            var health = _player.GetComponent<Health>();
            var zone = Zone<HypoxicZone>(_body.position);
            Time.timeScale = 4f;

            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            for (var i = 0; i < 200; i++) // every step, not just one sample: a flickering flag refills the breath
            {
                yield return new WaitForFixedUpdate();
                Assert.IsTrue(oxygen.InHypoxia, $"step {i}");
            }
            Assert.Less(oxygen.Model.Fraction, 1f);
            Assert.AreEqual(health.Max, health.Current, "still breathing");

            yield return new WaitForSeconds(9f); // > 6 s breath + 3 s period
            Assert.Less(health.Current, health.Max);

            Object.Destroy(zone);
            yield return new WaitForSeconds(1.5f);
            Assert.IsFalse(oxygen.InHypoxia);
            Assert.AreEqual(1f, oxygen.Model.Fraction);
        }

        [UnityTest]
        public IEnumerator DarkZone_DimsGlobalLight_EyeWidensSight()
        {
            var vision = _player.GetComponent<PlayerVision>();
            Light2D global = null;
            foreach (var l in Object.FindObjectsByType<Light2D>()) if (l.lightType == Light2D.LightType.Global) global = l;

            yield return null;
            Assert.AreEqual(1f, global.intensity, "bright outside");
            Assert.AreEqual(0f, vision.SightRadius);

            Zone<DarkZone>(_body.position);
            yield return new WaitForSeconds(0.1f); // a few physics steps for the new trigger
            Assert.IsTrue(vision.InDark);
            Assert.Less(global.intensity, 0.5f);
            var bare = vision.SightRadius;
            Assert.Greater(bare, 0f);

#if UNITY_EDITOR
            var eye = UnityEditor.AssetDatabase.LoadAssetAtPath<AbilityData>("Assets/_Project/Data/Abilities/Ability_CompoundEye.asset");
            Services.Get<EvolutionService>().UnlockAbility(eye.Id);
            yield return null;
            Assert.AreEqual(eye.Power, vision.SightRadius);
            Assert.Greater(eye.Power, bare);
#endif
        }
    }
}

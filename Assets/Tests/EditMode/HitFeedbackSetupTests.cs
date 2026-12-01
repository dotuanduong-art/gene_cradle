using System.Linq;
using Gene.Combat;
using Gene.Player;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    public class HitFeedbackSetupTests
    {
        private const string FlashShader = "Gene/SpriteFlash";

        [Test]
        public void FlashShader_Compiles()
        {
            var shader = Shader.Find(FlashShader);
            Assert.IsNotNull(shader);
            Assert.IsFalse(ShaderUtil.ShaderHasError(shader));
        }

        [Test]
        public void FeedbackSettings_DefaultAllOn_ShakeFull()
        {
            var s = AssetDatabase.LoadAssetAtPath<FeedbackSettings>("Assets/_Project/Data/Settings/FeedbackSettings.asset");
            Assert.IsTrue(s.HitstopEnabled);
            Assert.IsTrue(s.FlashEnabled);
            Assert.IsTrue(s.ShakeEnabled);
            Assert.AreEqual(1f, s.ShakeStrength);
        }

        [Test]
        public void Boot_HasHitFeedback_ImpulseListener_AndFlashMaterialOnPlayer()
        {
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");
            var roots = scene.GetRootGameObjects();
            var feedback = roots.Select(g => g.GetComponentInChildren<HitFeedback>(true)).FirstOrDefault(c => c);
            Assert.IsNotNull(feedback, "HitFeedback in Boot");
            Assert.IsNotNull(feedback.GetComponent<CinemachineImpulseSource>());
            Assert.IsNotNull(roots.Select(g => g.GetComponentInChildren<CinemachineImpulseListener>(true)).FirstOrDefault(c => c),
                "camera listens for impulses");

            var player = roots.Select(g => g.GetComponentInChildren<PlayerController>(true)).First(c => c);
            Assert.AreEqual(FlashShader, player.GetComponent<SpriteRenderer>().sharedMaterial.shader.name);
        }
    }
}

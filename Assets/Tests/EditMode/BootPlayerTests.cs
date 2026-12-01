using System.Linq;
using Gene.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // T8: the Player lives in Boot with the physics setup asked for in the task.
    public class BootPlayerTests
    {
        [Test]
        public void BootPlayer_HasSwimSetup()
        {
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");
            var controller = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<PlayerController>(true)).FirstOrDefault(c => c);
            Assert.IsNotNull(controller, "No PlayerController in Boot");

            var rb = controller.GetComponent<Rigidbody2D>();
            Assert.AreEqual(0f, rb.gravityScale);
            Assert.AreEqual(RigidbodyInterpolation2D.Interpolate, rb.interpolation);
            Assert.AreEqual(CollisionDetectionMode2D.Continuous, rb.collisionDetectionMode);
            Assert.IsNotNull(controller.GetComponent<CapsuleCollider2D>());
            Assert.AreEqual("PH_Player", controller.GetComponent<SpriteRenderer>().sprite.name);
            Assert.IsNotNull(controller.Profile, "BodyProfile not assigned");
        }
    }
}

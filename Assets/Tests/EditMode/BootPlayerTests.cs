using System.Linq;
using Gene.Combat;
using Gene.Player;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using Gene.World;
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
            StringAssert.StartsWith("PH_Hero_", controller.GetComponent<SpriteRenderer>().sprite.name); // the drawn hero (D59) replaced the PH_Player block
            Assert.IsNotNull(controller.Profile, "BodyProfile not assigned");
        }

        [Test]
        public void BootPlayer_HasCombatSetup()
        {
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");
            var player = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<PlayerController>(true)).First(c => c).gameObject;

            Assert.AreEqual("PlayerBody", LayerMask.LayerToName(player.layer));
            Assert.IsNotNull(player.GetComponent<Health>());
            Assert.IsNotNull(player.GetComponent<Hurtbox>());
            Assert.IsNotNull(player.GetComponent<BiteAttack>());
            var hitbox = player.GetComponentInChildren<Hitbox>(true);
            Assert.IsNotNull(hitbox, "bite hitbox");
            Assert.AreEqual("PlayerAttack", LayerMask.LayerToName(hitbox.gameObject.layer));
            Assert.IsTrue(hitbox.GetComponent<BoxCollider2D>().isTrigger);
        }

        [Test]
        public void Boot_HasGameSession_PlayerHasAbilitiesWithData()
        {
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Boot.unity");
            var roots = scene.GetRootGameObjects();
            Assert.IsTrue(roots.Any(g => g.GetComponentInChildren<GameSession>(true)), "GameSession in Boot");

            var player = roots.Select(g => g.GetComponentInChildren<PlayerController>(true)).First(c => c).gameObject;
            Assert.IsNotNull(player.GetComponent<PlayerAbilities>());
            Assert.AreEqual("myomere_dash", player.GetComponent<MyomereDash>().Data.Id);
            Assert.AreEqual("burrow", player.GetComponent<Burrow>().Data.Id);
        }
    }
}

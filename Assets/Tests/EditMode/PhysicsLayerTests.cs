using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // TDD §6: combat layers collide only in the pairs that need it.
    public class PhysicsLayerTests
    {
        private static readonly string[] Combat = { "PlayerAttack", "EnemyAttack", "PlayerBody", "EnemyBody" };

        private static readonly (string, string)[] Allowed =
        {
            ("PlayerAttack", "EnemyBody"), // bite hits enemies
            ("PlayerAttack", "Default"),   // down-bite finds Bounceable objects (pogo)
            ("EnemyAttack", "PlayerBody"), // enemy attacks and hazards hit the player
            ("PlayerBody", "Default"),     // player vs walls
            ("EnemyBody", "Default"),      // enemies vs walls
        };

        [Test]
        public void CombatLayersExist()
        {
            foreach (var name in Combat) Assert.GreaterOrEqual(LayerMask.NameToLayer(name), 0, name);
        }

        [Test]
        public void CombatLayers_CollideOnlyInNeededPairs()
        {
            var builtIn = Enumerable.Range(0, 6).Where(i => LayerMask.LayerToName(i) != "");
            var layers = builtIn.Concat(Combat.Select(LayerMask.NameToLayer)).ToArray();
            foreach (var name in Combat)
            {
                var a = LayerMask.NameToLayer(name);
                foreach (var b in layers)
                {
                    var bName = LayerMask.LayerToName(b);
                    var allowed = Allowed.Contains((name, bName)) || Allowed.Contains((bName, name));
                    Assert.AreEqual(!allowed, Physics2D.GetIgnoreLayerCollision(a, b), $"{name} x {bName}");
                }
            }
        }
    }
}

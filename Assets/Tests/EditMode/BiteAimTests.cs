using Gene.Player;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // D14: bite follows facing; holding up or down bites up or down.
    public class BiteAimTests
    {
        [Test]
        public void NoVerticalInput_BitesFacing()
        {
            Assert.AreEqual(Vector2.right, BiteAim.Direction(Vector2.zero, 1));
            Assert.AreEqual(Vector2.left, BiteAim.Direction(Vector2.zero, -1));
            Assert.AreEqual(Vector2.left, BiteAim.Direction(new Vector2(-1f, 0f), -1));
        }

        [Test]
        public void HoldingUpOrDown_BitesUpOrDown_EvenOnDiagonal()
        {
            Assert.AreEqual(Vector2.up, BiteAim.Direction(Vector2.up, 1));
            Assert.AreEqual(Vector2.down, BiteAim.Direction(Vector2.down, -1));
            Assert.AreEqual(Vector2.down, BiteAim.Direction(new Vector2(1f, -1f), 1));
        }
    }
}

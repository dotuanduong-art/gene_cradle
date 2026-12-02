using Gene.UI;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // UI-2: pure HUD rules (fade timing, bar fractions, shell arrow placement).
    public class HudMathTests
    {
        [Test]
        public void Fade_FullDuringHold_ThenFadesToMin_TouchRestores()
        {
            var fade = new HudFade(4f, 0.5f, 0.25f);
            Assert.AreEqual(1f, fade.Alpha);
            fade.Tick(4f);
            Assert.AreEqual(1f, fade.Alpha, "still inside the 4 s hold");
            fade.Tick(0.25f);
            Assert.AreEqual(0.625f, fade.Alpha, 1e-4f);
            fade.Tick(10f);
            Assert.AreEqual(0.25f, fade.Alpha, 1e-4f);
            fade.Touch();
            Assert.AreEqual(1f, fade.Alpha);
        }

        [TestCase(5f, 10f, 0.5f)]
        [TestCase(12f, 10f, 1f)]
        [TestCase(-1f, 10f, 0f)]
        [TestCase(3f, 0f, 0f)]
        public void Fraction_ClampedAndSafeOnZeroMax(float value, float max, float expected) =>
            Assert.AreEqual(expected, HudMath.Fraction(value, max), 1e-5f);

        [Test]
        public void IsOffscreen_OnlyOutsideUnitSquare()
        {
            Assert.IsFalse(HudMath.IsOffscreen(new Vector2(0.5f, 0.5f)));
            Assert.IsTrue(HudMath.IsOffscreen(new Vector2(1.2f, 0.5f)));
            Assert.IsTrue(HudMath.IsOffscreen(new Vector2(0.5f, -0.1f)));
        }

        [Test]
        public void EdgeArrow_Right_SitsOnRightEdgeInsetByMargin_PointsRight()
        {
            var at = HudMath.EdgeArrow(new Vector2(2f, 0.5f), new Vector2(640f, 360f), 8f, out var angle);
            Assert.AreEqual(632f, at.x, 1e-3f);
            Assert.AreEqual(180f, at.y, 1e-3f);
            Assert.AreEqual(0f, angle, 1e-3f);
        }

        [Test]
        public void EdgeArrow_AboveLeft_ClampsToTopEdge_PointsUp()
        {
            // y up: viewport y > 1 is above the screen; in panel space (y down) the arrow points at -90 degrees.
            var at = HudMath.EdgeArrow(new Vector2(0.5f, 3f), new Vector2(640f, 360f), 8f, out var angle);
            Assert.AreEqual(8f, at.y, 1e-3f);
            Assert.AreEqual(320f, at.x, 1e-3f);
            Assert.AreEqual(-90f, angle, 1e-3f);
        }

        [Test]
        public void EdgeArrow_Diagonal_LandsOnTheEdgeThatIsHitFirst()
        {
            var at = HudMath.EdgeArrow(new Vector2(1.5f, 1.5f), new Vector2(640f, 360f), 8f, out var angle);
            Assert.AreEqual(8f, at.y, 1e-3f, "the shorter half-height is reached first");
            Assert.Less(at.x, 632f);
            Assert.AreEqual(-Mathf.Atan2(180f, 320f) * Mathf.Rad2Deg, angle, 1e-3f);
        }
    }
}

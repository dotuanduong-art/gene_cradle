using Gene.Visuals;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    public class VisualsTests
    {
        [Test]
        public void FrameAt_Loop_Wraps()
        {
            Assert.AreEqual(0, FlipbookMath.FrameAt(0f, 10f, 3, true));
            Assert.AreEqual(2, FlipbookMath.FrameAt(0.25f, 10f, 3, true));
            Assert.AreEqual(0, FlipbookMath.FrameAt(0.35f, 10f, 3, true));
            Assert.AreEqual(1, FlipbookMath.FrameAt(0.45f, 10f, 3, true));
        }

        [Test]
        public void FrameAt_NoLoop_ClampsToLastFrame()
        {
            Assert.AreEqual(2, FlipbookMath.FrameAt(0.25f, 10f, 3, false));
            Assert.AreEqual(2, FlipbookMath.FrameAt(99f, 10f, 3, false));
        }

        [Test]
        public void FrameAt_EmptyClip_IsZero()
        {
            Assert.AreEqual(0, FlipbookMath.FrameAt(5f, 10f, 0, true));
            Assert.AreEqual(0, FlipbookMath.FrameAt(5f, 10f, 0, false));
        }

        [Test]
        public void FrameAt_NegativeElapsed_IsFirstFrame() =>
            Assert.AreEqual(0, FlipbookMath.FrameAt(-1f, 10f, 3, true));

        [Test]
        public void IsFinished_OnlyAfterAllFramesShown()
        {
            Assert.IsFalse(FlipbookMath.IsFinished(0.25f, 10f, 3));
            Assert.IsTrue(FlipbookMath.IsFinished(0.35f, 10f, 3));
            Assert.IsTrue(FlipbookMath.IsFinished(0f, 10f, 0));
        }

        // Choose(dead, hurt, bite, dashing, moving)
        [TestCase(true, true, true, true, true, "Die")]
        [TestCase(false, true, true, true, true, "Hurt")]
        [TestCase(false, false, true, true, true, "Bite")]
        [TestCase(false, false, false, true, true, "Dash")]
        [TestCase(false, false, false, false, true, "Swim")]
        [TestCase(false, false, false, false, false, "Idle")]
        [TestCase(true, false, false, false, false, "Die")]
        [TestCase(false, false, true, false, false, "Bite")]
        public void Choose_FollowsPriority(bool dead, bool hurt, bool bite, bool dashing, bool moving, string expected) =>
            Assert.AreEqual(expected, PlayerAnimator.Choose(dead, hurt, bite, dashing, moving));
    }
}

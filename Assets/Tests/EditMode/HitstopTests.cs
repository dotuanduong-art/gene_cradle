using Gene.Combat;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // T11: hitstop is timed in real time and always hands back the time scale it found.
    public class HitstopTests
    {
        [Test]
        public void Begin_Freezes_ThenRestoresPreviousScale()
        {
            var h = new Hitstop();
            Assert.AreEqual(0f, h.Begin(10f, 0.05f, 0.5f));
            Assert.IsTrue(h.Active);
            Assert.IsFalse(h.TryEnd(10.04f, out _));
            Assert.IsTrue(h.TryEnd(10.05f, out var restore));
            Assert.AreEqual(0.5f, restore);
            Assert.IsFalse(h.Active);
        }

        [Test]
        public void OverlappingHits_KeepOriginalScale_AndEndAtLatestHitPlusDuration()
        {
            var h = new Hitstop();
            h.Begin(10f, 0.05f, 1f);
            h.Begin(10.03f, 0.05f, 0f); // second hit sees the frozen scale; must not save it
            Assert.IsFalse(h.TryEnd(10.07f, out _));
            Assert.IsTrue(h.TryEnd(10.081f, out var restore));
            Assert.AreEqual(1f, restore, "never restores to 0");
        }

        [Test]
        public void ManyHits_EndNoLaterThanLastHitPlusDuration()
        {
            var h = new Hitstop();
            var t = 0f;
            for (var i = 0; i < 100; i++, t += 0.01f) h.Begin(t, 0.05f, i == 0 ? 1f : 0f);
            Assert.IsTrue(h.TryEnd(t - 0.01f + 0.05f + 1e-4f, out var restore));
            Assert.AreEqual(1f, restore);
        }

        [Test]
        public void FrameCount_IsSixtyFpsFrames()
        {
            Assert.AreEqual(0.05f, Hitstop.FramesToSeconds(3), 1e-6f);
        }
    }
}

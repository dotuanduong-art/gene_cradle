using System;
using Gene.Audio;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // Audio variants never repeat back to back, and pitch jitter stays inside its range.
    public class VariantPickerTests
    {
        [Test]
        public void SingleClip_ReturnsZero()
        {
            var rng = new Random(1);
            Assert.AreEqual(0, VariantPicker.Next(1, -1, rng));
            Assert.AreEqual(0, VariantPicker.Next(1, 0, rng));
        }

        [Test]
        public void ThreeClips_NeverRepeatPrevious_AndCoverAll()
        {
            var rng = new Random(2);
            var prev = -1;
            var seen = new bool[3];
            for (var i = 0; i < 200; i++)
            {
                var next = VariantPicker.Next(3, prev, rng);
                Assert.That(next, Is.InRange(0, 2));
                Assert.AreNotEqual(prev, next);
                seen[next] = true;
                prev = next;
            }

            CollectionAssert.AreEqual(new[] { true, true, true }, seen);
        }

        [Test]
        public void NoClips_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => VariantPicker.Next(0, -1, new Random(3)));
        }

        [Test]
        public void Pitch_StaysWithinJitter()
        {
            var rng = new Random(4);
            for (var i = 0; i < 500; i++) Assert.That(VariantPicker.Pitch(0.1f, rng), Is.InRange(0.9f, 1.1f));
            Assert.AreEqual(1f, VariantPicker.Pitch(0f, rng));
        }
    }
}

using Gene.World;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // D22: 6 s of breath, then 1 heart every 3 s; gills ×3 → 18 s and 9 s. Refill outside.
    public class OxygenModelTests
    {
        private const float Dt = 0.02f;

        private static int Run(OxygenModel m, float seconds, bool hypoxic, float gills = 1f)
        {
            var lost = 0;
            for (var t = 0f; t < seconds - 1e-4f; t += Dt) lost += m.Tick(Dt, hypoxic, 6f, 3f, 1f, gills);
            return lost;
        }

        [Test]
        public void Drains_ThenLosesOneHeartPerPeriod()
        {
            var m = new OxygenModel();
            Assert.AreEqual(0, Run(m, 5.9f, true));
            Assert.Greater(m.Fraction, 0f);
            Assert.AreEqual(0, Run(m, 3f, true), "breath runs out at 6 s, first heart at 9 s");
            Assert.AreEqual(1, Run(m, 0.2f, true));
            Assert.AreEqual(1, Run(m, 3f, true));
            Assert.AreEqual(0f, m.Fraction);
        }

        [Test]
        public void Gills_TripleCapacityAndPeriod()
        {
            var m = new OxygenModel();
            Assert.AreEqual(0, Run(m, 26.9f, true, 3f), "18 s breath + 9 s");
            Assert.AreEqual(1, Run(m, 0.2f, true, 3f));
        }

        [Test]
        public void Outside_RefillsInRefillTime_AndForgetsTheCountdown()
        {
            var m = new OxygenModel();
            Run(m, 8f, true);
            Run(m, 0.5f, false);
            Assert.AreEqual(0.5f, m.Fraction, 0.02f);
            Run(m, 0.6f, false);
            Assert.AreEqual(1f, m.Fraction);
            Assert.AreEqual(0, Run(m, 8.9f, true), "a full new breath");
        }
    }
}

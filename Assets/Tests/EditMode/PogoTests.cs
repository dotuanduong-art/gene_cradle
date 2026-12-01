using Gene.Player;
using NUnit.Framework;
using UnityEditorInternal;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // T13 / D34: bounce sets Y straight to pogo_bounce_speed, then no slowdown for pogo_no_decel_time.
    public class PogoTests
    {
        private const float Speed = 10f, Hold = 0.1f, Max = 6f, Accel = 40f, Decel = 30f, Dt = 0.02f;

        [TestCase(-6f)]
        [TestCase(0f)]
        [TestCase(20f)]
        public void Bounce_SetsYToBounceSpeed_WhateverItWas_KeepsX(float previousY)
        {
            Assert.AreEqual(new Vector2(3f, Speed), Pogo.Bounce(new Vector2(3f, previousY), Speed));
        }

        [Test]
        public void AfterBounce_VelocityHeldForNoDecelTime_ThenSwimDecelerationApplies()
        {
            var v = Pogo.Bounce(Vector2.zero, Speed);
            var t = 0f;
            for (; Pogo.HoldsVelocity(t, Hold); t += Dt)
                Assert.AreEqual(Speed, v.y, "held");
            Assert.GreaterOrEqual(t, Hold - 1e-4f);

            v = SwimMotor.Step(v, Vector2.zero, Max, Accel, Decel, Dt);
            Assert.AreEqual(Speed - Decel * Dt, v.y, 1e-4f, "then swim deceleration");
        }

        [Test]
        public void BounceableTagExists()
        {
            CollectionAssert.Contains(InternalEditorUtility.tags, "Bounceable");
        }
    }
}

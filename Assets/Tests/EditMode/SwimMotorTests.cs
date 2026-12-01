using Gene.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Processors;

namespace Gene.Tests.EditMode
{
    public class SwimMotorTests
    {
        // Fixture numbers only; the game reads them from BodyProfile.
        private const float Max = 6f, Accel = 40f, Decel = 30f, Dt = 0.02f;

        private static Vector2 Step(Vector2 velocity, Vector2 input) =>
            SwimMotor.Step(velocity, input, Max, Accel, Decel, Dt);

        [Test]
        public void HoldingInput_AcceleratesGraduallyToMax_NeverAbove()
        {
            var v = Vector2.zero;
            v = Step(v, Vector2.right);
            Assert.AreEqual(Accel * Dt, v.x, 1e-5f, "first step adds acceleration*dt");

            for (var i = 0; i < 200; i++)
            {
                v = Step(v, Vector2.right);
                Assert.LessOrEqual(v.magnitude, Max + 1e-5f);
            }
            Assert.AreEqual(Max, v.x, 1e-5f);
        }

        [Test]
        public void Release_DeceleratesThenStopsCompletely()
        {
            var v = Step(new Vector2(Max, 0f), Vector2.zero);
            Assert.AreEqual(Max - Decel * Dt, v.x, 1e-5f, "release uses deceleration");

            for (var i = 0; i < 100; i++) v = Step(v, Vector2.zero);
            Assert.AreEqual(Vector2.zero, v, "no endless drift");
        }

        [Test]
        public void Diagonal_IsNotFasterThanStraight()
        {
            Vector2 straight = Vector2.zero, diagonal = Vector2.zero;
            for (var i = 0; i < 200; i++)
            {
                straight = Step(straight, Vector2.right);
                diagonal = Step(diagonal, new Vector2(1f, 1f)); // keyboard diagonal: magnitude 1.41
            }
            Assert.LessOrEqual(diagonal.magnitude, straight.magnitude + 1e-5f);
        }

        [Test]
        public void Reverse_SlowsDownBeforeTurning()
        {
            var v = Step(new Vector2(Max, 0f), Vector2.left);
            Assert.Greater(v.x, 0f, "no instant turn");
            Assert.Less(v.x, Max);

            var steps = 1;
            while (v.x > 0f) { v = Step(v, Vector2.left); steps++; }
            Assert.Greater(steps, 2, "passes through slowing before moving the other way");

            for (var i = 0; i < 200; i++) v = Step(v, Vector2.left);
            Assert.AreEqual(-Max, v.x, 1e-5f);
        }

        [Test]
        public void StickInputInsideDeadzone_CountsAsZero()
        {
            // Same processor and settings the Gamepad left stick uses (min/max 0 = project defaults).
            var min = InputSystem.settings.defaultDeadzoneMin;
            Assert.Greater(min, 0f, "project must have a stick deadzone");
            var processed = new StickDeadzoneProcessor().Process(new Vector2(min * 0.8f, 0f), null);

            Assert.AreEqual(Vector2.zero, processed);
            Assert.AreEqual(Vector2.zero, Step(Vector2.zero, processed));
            Assert.AreEqual(Max - Decel * Dt, Step(new Vector2(Max, 0f), processed).x, 1e-5f,
                "deadzone input decelerates like a release");
        }
    }
}

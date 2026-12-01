using UnityEngine;

namespace Gene.Player
{
    /// <summary>Pure swim velocity math (D07: no gravity, no buoyancy). Tested in EditMode.</summary>
    /// <remarks>Stick deadzone is not applied here: the Input System's stickDeadzone on gamepad sticks already does it.</remarks>
    public static class SwimMotor
    {
        public static Vector2 Step(Vector2 velocity, Vector2 input, float maxSpeed, float acceleration,
            float deceleration, float dt)
        {
            var target = Vector2.ClampMagnitude(input, 1f) * maxSpeed; // diagonal no faster than straight
            var rate = input == Vector2.zero ? deceleration : acceleration;
            // MoveTowards: reversing slows through zero before speeding up the other way.
            return Vector2.MoveTowards(velocity, target, rate * dt);
        }
    }
}

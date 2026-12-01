using System.Collections.Generic;
using System.Reflection;
using Gene.Enemies;
using NUnit.Framework;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // D46: boids steering is pure maths; each rule is tested alone (the other weights are 0).
    public class FlockMathTests
    {
        private static FlockSettings Settings(float separation = 0f, float alignment = 0f, float cohesion = 0f, float flee = 0f)
        {
            var settings = ScriptableObject.CreateInstance<FlockSettings>();
            Set(settings, "_separationDistance", 1f);
            Set(settings, "_separationWeight", separation);
            Set(settings, "_alignmentWeight", alignment);
            Set(settings, "_cohesionWeight", cohesion);
            Set(settings, "_fleeWeight", flee);
            return settings;
        }

        private static void Set(object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);

        private static FlockMath.Neighbor At(float x, float y, float vx = 0f, float vy = 0f) =>
            new(new Vector2(x, y), new Vector2(vx, vy));

        [Test]
        public void TooCloseNeighbour_PushesAway()
        {
            var heading = FlockMath.Steer(Vector2.zero, new[] { At(0.5f, 0f) }, false, Vector2.zero, Settings(separation: 1f));

            Assert.Less(heading.x, 0f);
            Assert.AreEqual(0f, heading.y, 1e-5f);
        }

        [Test]
        public void FarNeighbour_IsNotSeparatedFrom()
        {
            var heading = FlockMath.Steer(Vector2.zero, new[] { At(3f, 0f) }, false, Vector2.zero, Settings(separation: 1f));

            Assert.AreEqual(Vector2.zero, heading);
        }

        [Test]
        public void Alignment_FollowsTheAverageHeading()
        {
            var neighbors = new[] { At(3f, 0f, 2f, 0f), At(-3f, 0f, 0f, 2f) };

            var heading = FlockMath.Steer(Vector2.zero, neighbors, false, Vector2.zero, Settings(alignment: 1f));

            Assert.AreEqual(Mathf.Sqrt(0.5f), heading.x, 1e-4f);
            Assert.AreEqual(Mathf.Sqrt(0.5f), heading.y, 1e-4f);
        }

        [Test]
        public void Cohesion_PullsTowardsTheCentre()
        {
            var neighbors = new[] { At(4f, 2f), At(4f, -2f) }; // centre (4, 0)

            var heading = FlockMath.Steer(Vector2.zero, neighbors, false, Vector2.zero, Settings(cohesion: 1f));

            Assert.AreEqual(1f, heading.x, 1e-4f);
            Assert.AreEqual(0f, heading.y, 1e-4f);
        }

        [Test]
        public void Threat_PushesAwayFromIt()
        {
            var heading = FlockMath.Steer(new Vector2(1f, 1f), new List<FlockMath.Neighbor>(), true, new Vector2(1f, 4f), Settings(flee: 2f));

            Assert.AreEqual(0f, heading.x, 1e-4f);
            Assert.AreEqual(-2f, heading.y, 1e-4f);
        }

        [Test]
        public void NothingToReactTo_GivesZero()
        {
            var heading = FlockMath.Steer(Vector2.zero, new List<FlockMath.Neighbor>(), false, Vector2.zero, Settings(1f, 1f, 1f, 1f));

            Assert.AreEqual(Vector2.zero, heading);
        }

        [Test]
        public void ResetStatics_EmptiesTheActiveList()
        {
            var active = (List<FlockAgent>)typeof(FlockAgent).GetField("Active", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
            active.Add(null);
            Assert.AreEqual(1, FlockAgent.ActiveCount);

            FlockAgent.ResetStatics();

            Assert.AreEqual(0, FlockAgent.ActiveCount);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Gene.Enemies
{
    /// <summary>Boids steering as pure maths (EditMode-testable). The caller passes only the neighbours inside the radius.</summary>
    public static class FlockMath
    {
        public readonly struct Neighbor
        {
            public readonly Vector2 Position;
            public readonly Vector2 Velocity;

            public Neighbor(Vector2 position, Vector2 velocity)
            {
                Position = position;
                Velocity = velocity;
            }
        }

        /// <summary>Weighted heading (not normalised); zero means "nothing to react to".</summary>
        public static Vector2 Steer(Vector2 position, IReadOnlyList<Neighbor> neighbors, bool hasThreat, Vector2 threat, FlockSettings settings)
        {
            Vector2 separation = Vector2.zero, velocities = Vector2.zero, centroid = Vector2.zero;
            foreach (var n in neighbors)
            {
                var offset = position - n.Position;
                var distance = offset.magnitude;
                if (distance < settings.SeparationDistance)
                    separation += (distance > 0f ? offset / distance : Vector2.right) * (1f - distance / settings.SeparationDistance);
                velocities += n.Velocity;
                centroid += n.Position;
            }

            var result = separation * settings.SeparationWeight;
            if (neighbors.Count > 0)
            {
                result += velocities.normalized * settings.AlignmentWeight;
                result += (centroid / neighbors.Count - position).normalized * settings.CohesionWeight;
            }
            if (hasThreat) result += (position - threat).normalized * settings.FleeWeight;
            return result;
        }
    }
}

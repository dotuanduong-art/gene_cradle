using System.Collections.Generic;
using UnityEngine;

namespace Gene.UI
{
    /// <summary>Moves the map cursor from room to room: one step = the nearest room roughly in that direction (up = +y). Pure.</summary>
    public static class MapCursor
    {
        private const float LateralWeight = 2f; // a room straight ahead beats a nearer one far off to the side

        /// <summary>The id to move to, or <paramref name="current"/> when no room lies that way.</summary>
        public static string Move(IReadOnlyList<(string id, Vector2 center)> rooms, string current, Vector2Int step)
        {
            var from = Vector2.zero;
            var found = false;
            foreach (var (id, center) in rooms)
                if (id == current) { from = center; found = true; }
            if (!found) return rooms.Count > 0 ? rooms[0].id : current;

            var dir = new Vector2(step.x, step.y);
            var best = current;
            var bestScore = float.MaxValue;
            foreach (var (id, center) in rooms)
            {
                if (id == current) continue;
                var v = center - from;
                var ahead = Vector2.Dot(v, dir);
                if (ahead <= 0f) continue;
                var score = ahead + LateralWeight * Mathf.Abs(v.x * dir.y - v.y * dir.x);
                if (score < bestScore) { bestScore = score; best = id; }
            }
            return best;
        }
    }
}

using System;
using System.Linq;

namespace Gene.Editor
{
    /// <summary>Draws a room grid in code: x counts from the left, y from the TOP (row 0), like the final rows. Calls chain; later calls overwrite earlier ones.</summary>
    public sealed class RoomCanvas
    {
        private readonly char[][] _g;
        public readonly int W, H;

        /// <summary>Open water with a one-tile rock border.</summary>
        public RoomCanvas(int w, int h)
        {
            W = w;
            H = h;
            _g = Enumerable.Range(0, h).Select(_ => Enumerable.Repeat('.', w).ToArray()).ToArray();
            Fill(0, 0, w, 1, '#').Fill(0, h - 1, w, 1, '#').Fill(0, 0, 1, h, '#').Fill(w - 1, 0, 1, h, '#');
        }

        public RoomCanvas Fill(int x, int y, int w, int h, char c)
        {
            if (x < 0 || y < 0 || w < 0 || h < 0 || x + w > W || y + h > H) throw new ArgumentOutOfRangeException($"Fill({x},{y},{w},{h}) outside {W}x{H}");
            for (var r = y; r < y + h; r++)
                for (var col = x; col < x + w; col++) _g[r][col] = c;
            return this;
        }

        /// <summary>Like Fill but only on open water, so zone markers never punch holes in rock.</summary>
        public RoomCanvas Paint(int x, int y, int w, int h, char c)
        {
            for (var r = y; r < y + h; r++)
                for (var col = x; col < x + w; col++)
                    if (_g[r][col] == '.') _g[r][col] = c;
            return this;
        }

        /// <summary>Copies ASCII art with its top-left at (x,y); every character is written, spaces included.</summary>
        public RoomCanvas Stamp(int x, int y, params string[] art)
        {
            for (var r = 0; r < art.Length; r++)
                for (var col = 0; col < art[r].Length; col++) _g[y + r][x + col] = art[r][col];
            return this;
        }

        /// <summary>Rock floor whose thickness (border included) wanders smoothly between min and max tiles.</summary>
        public RoomCanvas Floor(int min, int max, int seed)
        {
            for (var x = 0; x < W; x++) Fill(x, H - Thickness(min, max, seed, x), 1, Thickness(min, max, seed, x), '#');
            return this;
        }

        /// <summary>Rock ceiling, same idea as <see cref="Floor"/>.</summary>
        public RoomCanvas Ceiling(int min, int max, int seed)
        {
            for (var x = 0; x < W; x++) Fill(x, 0, 1, Thickness(min, max, seed, x), '#');
            return this;
        }

        public string[] Rows() => _g.Select(r => new string(r)).ToArray();

        // Value noise: a random thickness every 5 columns, smoothly interpolated.
        private static int Thickness(int min, int max, int seed, int x)
        {
            float Knot(int i) => ((unchecked((uint)(seed * 73856093 ^ i * 19349663) * 2654435761u) >> 16) & 0xFF) / 255f;
            var t = x / 5f - x / 5;
            var s = t * t * (3f - 2f * t);
            var v = Knot(x / 5) * (1f - s) + Knot(x / 5 + 1) * s;
            return min + (int)Math.Round((max - min) * v);
        }
    }
}

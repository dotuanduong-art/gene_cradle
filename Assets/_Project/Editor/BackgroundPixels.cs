using UnityEngine;

namespace Gene.Editor
{
    /// <summary>Placeholder background pixel drawing (Art Bible §5). Everything wraps on both axes so the layers tile without seams.</summary>
    internal sealed class BackgroundPixels
    {
        private static readonly int[] Bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
        private readonly Color32[] _pixels;
        private readonly int _w, _h;

        public BackgroundPixels(int w, int h) { _w = w; _h = h; _pixels = new Color32[w * h]; }

        public Color32[] Pixels => _pixels;

        public void Set(int x, int y, Color32 c) => _pixels[(((y % _h) + _h) % _h) * _w + (((x % _w) + _w) % _w)] = c;

        /// <summary>Far: three colours, ordered dithering, soft light bands that repeat in both directions.</summary>
        public void Far(Color32 c0, Color32 c1, Color32 c2)
        {
            for (var y = 0; y < _h; y++)
                for (var x = 0; x < _w; x++)
                {
                    var t = 0.5f + 0.35f * Mathf.Cos(2f * Mathf.PI * y / _h) + 0.15f * Mathf.Cos(4f * Mathf.PI * x / _w);
                    var level = Mathf.Clamp(t, 0f, 0.999f) * 2f;
                    var index = Mathf.FloorToInt(level) + (level - Mathf.Floor(level) > (Bayer[(y % 4) * 4 + x % 4] + 0.5f) / 16f ? 1 : 0);
                    Set(x, y, index == 0 ? c0 : index == 1 ? c1 : c2);
                }
        }

        /// <summary>Mid: far cliffs, filled below a wrapping skyline.</summary>
        public void Cliffs(Color32 body, Color32 edge)
        {
            for (var x = 0; x < _w; x++)
            {
                var top = Mathf.RoundToInt(_h * 0.45f + 8f * Mathf.Sin(4f * Mathf.PI * x / _w) + 4f * Mathf.Sin(10f * Mathf.PI * x / _w + 1f));
                for (var y = 0; y < top; y++) Set(x, y, y == top - 1 ? edge : body);
            }
        }

        /// <summary>Near: rounded mounds sitting on the bottom row; cups hollow out the top of each one.</summary>
        public void Mounds(Color32 body, Color32 top, int count, int halfWidth, int height, bool cups)
        {
            for (var i = 0; i < count; i++)
            {
                var cx = (i * _w + _w / 2) / count;
                for (var dx = -halfWidth; dx <= halfWidth; dx++)
                {
                    var rise = Mathf.RoundToInt(height * Mathf.Sqrt(1f - (float)dx * dx / ((halfWidth + 1) * (halfWidth + 1))));
                    var hollow = cups && Mathf.Abs(dx) <= halfWidth / 2;
                    for (var y = 0; y < rise; y++)
                        if (!(hollow && y >= rise - height / 4)) Set(cx + dx, y, y == rise - 1 ? top : body);
                }
            }
        }

        /// <summary>Foreground: thin swaying strands from the bottom plus a few bubble rings.</summary>
        public void Weeds(Color32 c, int strands, int strandHeight, int bubbles)
        {
            for (var i = 0; i < strands; i++)
            {
                var x0 = (i * _w + _w / 3) / strands;
                for (var y = 0; y < strandHeight; y++) Set(x0 + Mathf.RoundToInt(1.5f * Mathf.Sin(y * 0.3f + i)), y, c);
            }
            for (var i = 0; i < bubbles; i++) Ring((i * _w + _w / 2) / bubbles + 7 * i, _h / 2 + 6 * i, 2 + i % 2, c);
        }

        public void Ring(int cx, int cy, int r, Color32 c)
        {
            for (var a = 0; a < 32; a++)
                Set(cx + Mathf.RoundToInt(r * Mathf.Cos(a * Mathf.PI / 16f)), cy + Mathf.RoundToInt(r * Mathf.Sin(a * Mathf.PI / 16f)), c);
        }

        /// <summary>Elder Thing ruin motif: a straight-line pentagon outline.</summary>
        public void Pentagon(int cx, int cy, int r, Color32 c)
        {
            for (var i = 0; i < 5; i++)
            {
                var a = Mathf.PI / 2f + i * 2f * Mathf.PI / 5f;
                var b = a + 2f * Mathf.PI / 5f;
                Line(cx + Mathf.RoundToInt(r * Mathf.Cos(a)), cy + Mathf.RoundToInt(r * Mathf.Sin(a)),
                     cx + Mathf.RoundToInt(r * Mathf.Cos(b)), cy + Mathf.RoundToInt(r * Mathf.Sin(b)), c);
            }
        }

        private void Line(int x0, int y0, int x1, int y1, Color32 c)
        {
            var n = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
            for (var i = 0; i <= n; i++)
            {
                var t = n == 0 ? 0f : (float)i / n;
                Set(Mathf.RoundToInt(Mathf.Lerp(x0, x1, t)), Mathf.RoundToInt(Mathf.Lerp(y0, y1, t)), c);
            }
        }
    }
}

using System;

namespace Gene.Audio
{
    /// <summary>Pure helpers for picking a clip variant and its pitch.</summary>
    public static class VariantPicker
    {
        /// <summary>Random index in [0, count) that differs from <paramref name="previous"/> when count &gt; 1 (previous = -1 on the first call).</summary>
        public static int Next(int count, int previous, Random rng)
        {
            if (count < 1) throw new ArgumentOutOfRangeException(nameof(count), "Need at least one variant.");
            if (count == 1) return 0;
            if (previous < 0 || previous >= count) return rng.Next(count);
            var i = rng.Next(count - 1); // skip over previous so no redraw loop is needed
            return i >= previous ? i + 1 : i;
        }

        /// <summary>1 + uniform(-jitter, +jitter).</summary>
        public static float Pitch(float jitter, Random rng) => 1f + (float)(rng.NextDouble() * 2.0 - 1.0) * jitter;
    }
}

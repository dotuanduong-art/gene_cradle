using System;

namespace Gene.UI
{
    /// <summary>Pure number formatting for the menus.</summary>
    public static class UIFormat
    {
        /// <summary>Play time as h:mm (minutes rounded down).</summary>
        public static string PlayTime(float seconds)
        {
            var minutes = (int)Math.Max(0f, seconds) / 60;
            return $"{minutes / 60}:{minutes % 60:00}";
        }

        /// <summary>Whole percent 0..100; 0 when there is nothing to count.</summary>
        public static int Percent(int part, int whole) => whole <= 0 ? 0 : Math.Min(100, part * 100 / whole);
    }
}

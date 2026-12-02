namespace Gene.UI
{
    /// <summary>Bestiary page rules (UIUX 3): the description opens in three steps at 1, 5 and 10 kills. Pure.</summary>
    public static class BestiaryRules
    {
        // UI spec constants (Docs/UIUX.md section 3), not balance numbers.
        public static readonly int[] Thresholds = { 1, 5, 10 };

        /// <summary>How many description parts (desc1..desc3) are open: 0..3.</summary>
        public static int UnlockedParts(int kills)
        {
            var parts = 0;
            foreach (var need in Thresholds)
                if (kills >= need) parts++;
            return parts;
        }
    }
}

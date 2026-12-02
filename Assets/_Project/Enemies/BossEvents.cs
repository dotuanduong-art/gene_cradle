namespace Gene.Enemies
{
    /// <summary>A boss fight started (first Engage); the HUD boss bar shows it until the boss dies or unloads.</summary>
    public readonly struct BossEngaged
    {
        public readonly Boss Boss;

        public BossEngaged(Boss boss) => Boss = boss;
    }
}

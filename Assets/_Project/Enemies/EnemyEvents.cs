namespace Gene.Enemies
{
    /// <summary>An enemy died; its drops are in <see cref="Data"/>.</summary>
    public readonly struct EnemyKilled
    {
        public readonly EnemyData Data;

        public EnemyKilled(EnemyData data) => Data = data;
    }
}

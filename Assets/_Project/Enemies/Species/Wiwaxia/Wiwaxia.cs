namespace Gene.Enemies
{
    /// <summary>Scales are armor (WiwaxiaScaleArmor); they break while it is stunned and grow back afterwards.</summary>
    public sealed class Wiwaxia : BottomCrawler
    {
        protected override void OnInit() => Health.Model.Armor = Rules.WiwaxiaScaleArmor;

        protected override void OnEnterState(EnemyState state) => Health.Model.Armor = state == EnemyState.Stunned ? 0 : Rules.WiwaxiaScaleArmor;
    }
}

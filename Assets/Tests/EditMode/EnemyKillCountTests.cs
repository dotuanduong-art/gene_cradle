using System.IO;
using Gene.Combat;
using Gene.Editor;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // HealthModel must agree with the "Số đòn để hạ" column the designer reads in Balance.xlsx.
    public class EnemyKillCountTests
    {
        [Test]
        public void BitesToKill_MatchesEnemySheet()
        {
            var player = BalanceSheet.Parse("Người chơi", File.ReadAllText("Docs/Balance/Người chơi.csv"));
            var enemies = BalanceSheet.Parse("Kẻ địch", File.ReadAllText("Docs/Balance/Kẻ địch.csv"));
            var bite = player.GetInt("bite_damage", "Giá trị");
            var checkedRows = 0;

            foreach (var id in enemies.Ids)
            {
                var hp = enemies.GetInt(id, "Máu");
                if (hp == 0) continue; // obstacles have no health and an empty count

                var model = new HealthModel(hp, 0f);
                var bites = 0;
                while (model.TakeDamage(bite, bites) != HitResult.Killed) bites++;
                Assert.AreEqual(enemies.GetInt(id, "Số đòn để hạ"), bites + 1, id);
                checkedRows++;
            }
            Assert.Greater(checkedRows, 10);
        }
    }
}

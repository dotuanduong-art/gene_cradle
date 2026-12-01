using System.IO;
using System.Text.RegularExpressions;
using Gene.Combat;
using Gene.Editor;
using Gene.Enemies;
using Gene.Evolution;
using Gene.Player;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace Gene.Tests.EditMode
{
    public class BalanceImporterTests
    {
        private const string DataDir = "Assets/_Project/Data/__ImporterTest";
        private string _csvDir;

        private const string PlayerCsv =
            "Thông số,Giá trị,Id\n" +
            "Máu khởi đầu,5,start_health\n" +
            "Tốc độ bơi,6,swim_speed\n" +
            "Gia tốc,40,swim_acceleration\n" +
            "Giảm tốc bơi,30,swim_deceleration\n" +
            "Sát thương cắn,5,bite_damage\n" +
            "Hồi đòn cắn,0.35,bite_cooldown\n" +
            "Tầm cắn,1.2,bite_range\n" +
            "Bất tử sau khi trúng đòn,1,hurt_invuln_time\n" +
            "Lực đẩy lùi khi bị đánh,6,knockback_speed\n" +
            "Hitstop khi trúng đòn,3,hitstop_frames\n" +
            "Sát thương pogo,5,pogo_damage\n" +
            "Vận tốc nảy pogo,10,pogo_bounce_speed\n" +
            "Thời gian không giảm tốc sau pogo,0.1,pogo_no_decel_time\n" +
            "Tốc độ dòng chảy mạnh,8,current_speed\n" +
            "Thời gian hồi sinh,1,respawn_delay\n" +
            "\"Sát thương môi trường (gai, bùn độc)\",1,env_damage\n";

        private const string EnemyCsv =
            "Kẻ địch,Máu,Id\n" +
            "Hình nộm luyện tập (sandbox),15,dummy\n";

        private const string AbilityCsv =
            "Năng lực,Công suất,Thời lượng (giây),Hồi chiêu (giây),Id\n" +
            "Bứt cơ (dash),14,0.2,0.6,myomere_dash\n" +
            "Đào bùn,4,0,0.5,burrow\n";

        [SetUp]
        public void SetUp()
        {
            _csvDir = Path.Combine(Path.GetTempPath(), "GeneBalanceTest");
            Directory.CreateDirectory(_csvDir);
            WriteCsvs(PlayerCsv, AbilityCsv);
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(DataDir);
            Directory.Delete(_csvDir, true);
        }

        private void WriteCsvs(string player, string ability)
        {
            File.WriteAllText(Path.Combine(_csvDir, "Người chơi.csv"), player);
            File.WriteAllText(Path.Combine(_csvDir, "Năng lực.csv"), ability);
            File.WriteAllText(Path.Combine(_csvDir, "Kẻ địch.csv"), EnemyCsv);
        }

        private static T Load<T>(string relative) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>($"{DataDir}/{relative}");

        [Test]
        public void Import_WritesBodyProfileAndAbilities()
        {
            BalanceImporter.Import(_csvDir, DataDir);

            var body = Load<BodyProfile>("Player/Body_Ch1Start.asset");
            Assert.AreEqual(5, body.BaseHealth);
            Assert.AreEqual(6f, body.MaxSpeed);
            Assert.AreEqual(40f, body.Acceleration);
            Assert.AreEqual(30f, body.Deceleration);
            Assert.AreEqual(5, body.BiteDamage);
            Assert.AreEqual(0.35f, body.BiteCooldown);
            Assert.AreEqual(1.2f, body.BiteRange);
            Assert.AreEqual(1f, body.HurtInvulnTime);
            Assert.AreEqual(6f, body.KnockbackSpeed);
            Assert.AreEqual(5, body.PogoDamage);
            Assert.AreEqual(10f, body.PogoBounceSpeed);
            Assert.AreEqual(0.1f, body.PogoNoDecelTime);

            var rules = Load<CombatRules>("Combat/CombatRules.asset");
            Assert.AreEqual(1, rules.EnvDamage);
            Assert.AreEqual(3, rules.HitstopFrames);
            var dummy = Load<EnemyData>("Enemies/Enemy_Dummy.asset");
            Assert.AreEqual("dummy", dummy.Id);
            Assert.AreEqual(15, dummy.MaxHealth);

            var dash = Load<AbilityData>("Abilities/Ability_MyomereDash.asset");
            Assert.AreEqual("myomere_dash", dash.Id);
            Assert.AreEqual(14f, dash.Power);
            Assert.AreEqual(0.2f, dash.Duration);
            Assert.AreEqual(0.6f, dash.Cooldown);
            Assert.IsNotNull(Load<AbilityData>("Abilities/Ability_Burrow.asset"));
        }

        [Test]
        public void ImportTwice_GivesSameResult()
        {
            BalanceImporter.Import(_csvDir, DataDir);
            BalanceImporter.Import(_csvDir, DataDir);

            Assert.AreEqual(2, AssetDatabase.FindAssets("t:AbilityData", new[] { DataDir }).Length);
            Assert.AreEqual(1, AssetDatabase.FindAssets("t:BodyProfile", new[] { DataDir }).Length);
            Assert.AreEqual(14f, Load<AbilityData>("Abilities/Ability_MyomereDash.asset").Power);
        }

        [Test]
        public void ReimportAfterDataFolderDeleted_KeepsValues()
        {
            BalanceImporter.Import(_csvDir, DataDir);
            Load<AbilityData>("Abilities/Ability_MyomereDash.asset"); // loaded asset, then deleted: the case that lost values
            AssetDatabase.DeleteAsset(DataDir);

            BalanceImporter.Import(_csvDir, DataDir);
            BalanceImporter.Import(_csvDir, DataDir);

            Assert.AreEqual("myomere_dash", Load<AbilityData>("Abilities/Ability_MyomereDash.asset").Id);
        }

        [Test]
        public void ChangedCsv_UpdatesExistingAsset()
        {
            BalanceImporter.Import(_csvDir, DataDir);
            WriteCsvs(PlayerCsv.Replace("Tốc độ bơi,6,", "Tốc độ bơi,7.5,"), AbilityCsv);

            BalanceImporter.Import(_csvDir, DataDir);

            Assert.AreEqual(7.5f, Load<BodyProfile>("Player/Body_Ch1Start.asset").MaxSpeed);
        }

        [Test]
        public void UnknownId_LogsOneWarningNamingIt()
        {
            WriteCsvs(PlayerCsv + "Coyote,0.1,coyote_time\n", AbilityCsv);
            LogAssert.Expect(LogType.Warning, new Regex("Người chơi.*coyote_time"));

            BalanceImporter.Import(_csvDir, DataDir);
        }

        [Test]
        public void IdNeededByAsset_MissingFromCsv_ThrowsNamingIt()
        {
            WriteCsvs(PlayerCsv.Replace("Gia tốc,40,swim_acceleration\n", ""), AbilityCsv);

            var ex = Assert.Throws<System.Collections.Generic.KeyNotFoundException>(
                () => BalanceImporter.Import(_csvDir, DataDir));
            StringAssert.Contains("swim_acceleration", ex.Message);
        }

        [Test]
        public void AbilityAssetMissingFromCsv_ThrowsNamingIt()
        {
            BalanceImporter.Import(_csvDir, DataDir);
            WriteCsvs(PlayerCsv, AbilityCsv.Replace("Đào bùn,4,0,0.5,burrow\n", ""));

            var ex = Assert.Throws<System.Collections.Generic.KeyNotFoundException>(
                () => BalanceImporter.Import(_csvDir, DataDir));
            StringAssert.Contains("burrow", ex.Message);
        }
    }
}

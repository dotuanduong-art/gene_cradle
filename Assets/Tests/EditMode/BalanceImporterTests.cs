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
            "Sức chứa oxy,6,oxygen_capacity\n" +
            "Chu kỳ mất máu khi hết oxy,3,oxygen_drain_period\n" +
            "Thời gian nạp lại oxy,1,oxygen_refill_time\n" +
            "Độ sáng toàn cảnh vùng tối,0.05,dark_ambient\n" +
            "Bán kính nhìn vùng tối,1.5,dark_vision\n" +
            "Sinh khối cho +1 máu tối đa,30,biomass_per_heart\n" +
            "Sinh khối mỗi đòn trúng,1,biomass_per_hit\n" +
            "Hệ số di sản gen,0.25,legacy_factor\n" +
            "\"Sát thương môi trường (gai, bùn độc)\",1,env_damage\n";

        private const string EnemyCsv =
            "Kẻ địch,Máu,Sinh khối rơi,DNA rơi,Id\n" +
            "Hình nộm luyện tập (sandbox),15,2,3,dummy\n";

        private const string TraitCsv =
            "Ô,Đặc điểm,Chi phí DNA,Kỷ,Hệ số tốc độ bơi,Giáp,Sát thương cắn,Bất tử lao thêm (giây),Bán kính sáng (ô),Hút sinh khối,Sát thương gai,Id\n" +
            "Phòng thủ,Vỏ khoáng,4,ch1,0.85,1,,,,,,mineral_shell\n" +
            "Vũ khí,Hàm răng,5,ch1,1,,8,,,1,,jaw_teeth\n" +
            "Tổng,,9,,,,,,,,,\n";

        private const string RegionCsv =
            "Vùng,Trần máu thêm,Id\n" +
            "V1,2,v1\n" +
            "V5,0,v5\n" +
            "Tổng,2,\n";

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
            File.WriteAllText(Path.Combine(_csvDir, "Đặc điểm.csv"), TraitCsv);
            File.WriteAllText(Path.Combine(_csvDir, "Kinh tế vùng.csv"), RegionCsv);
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
            Assert.AreEqual(2, dummy.BiomassDrop);
            Assert.AreEqual(3, dummy.DnaDrop);

            var dash = Load<AbilityData>("Abilities/Ability_MyomereDash.asset");
            Assert.AreEqual("myomere_dash", dash.Id);
            Assert.AreEqual(14f, dash.Power);
            Assert.AreEqual(0.2f, dash.Duration);
            Assert.AreEqual(0.6f, dash.Cooldown);
            Assert.IsNotNull(Load<AbilityData>("Abilities/Ability_Burrow.asset"));
        }

        [Test]
        public void Import_WritesEconomyRulesAndTraits()
        {
            BalanceImporter.Import(_csvDir, DataDir);

            var rules = Load<EconomyRules>("Evolution/EconomyRules.asset");
            Assert.AreEqual(30, rules.BiomassPerHeart);
            Assert.AreEqual(1, rules.BiomassPerHit);
            Assert.AreEqual(0.25f, rules.LegacyFactor);
            Assert.AreEqual(2, rules.CapFor("v1"));
            Assert.AreEqual(0, rules.CapFor("v5"));
            Assert.AreEqual(0, rules.CapFor("v9"), "unknown region");

            var shell = Load<TraitData>("Traits/Trait_MineralShell.asset");
            Assert.AreEqual("mineral_shell", shell.Id);
            Assert.AreEqual(TraitSlot.Defense, shell.Slot);
            Assert.AreEqual("ch1", shell.ChapterId);
            Assert.AreEqual(4, shell.DnaCost);
            Assert.AreEqual(0.85f, shell.SwimSpeedMultiplier);
            Assert.AreEqual(1, shell.Armor);
            Assert.AreEqual(0, shell.BiteDamage, "blank cell = 0");

            var jaw = Load<TraitData>("Traits/Trait_JawTeeth.asset");
            Assert.AreEqual(TraitSlot.Weapon, jaw.Slot);
            Assert.AreEqual(1f, jaw.SwimSpeedMultiplier, "blank speed cell = 1");
            Assert.AreEqual(8, jaw.BiteDamage);
            Assert.AreEqual(1, jaw.BiomassLeech);
            Assert.AreEqual(2, AssetDatabase.FindAssets("t:TraitData", new[] { DataDir }).Length, "the total row is not a trait");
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

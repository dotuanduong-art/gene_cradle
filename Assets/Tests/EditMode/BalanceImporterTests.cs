using System.IO;
using System.Text.RegularExpressions;
using Gene.Combat;
using Gene.Editor;
using Gene.Enemies;
using Gene.Evolution;
using Gene.Player;
using Gene.World;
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
            "DNA mỗi rương ẩn,1,dna_cache_amount\n" +
            "Thời gian thảm sập,0.6,mat_collapse_delay\n" +
            "Chu kỳ mất máu H2S,1.5,h2s_damage_period\n" +
            "Tốc độ lở bùn,3,mudslide_speed\n" +
            "\"Sát thương môi trường (gai, bùn độc)\",1,env_damage\n";

        private const string EnemyCsv =
            "Kẻ địch,Máu,ST chạm,ST đòn,Tốc độ (unit/s),Sinh khối rơi,DNA rơi,Số đòn để hạ,Tầm phát hiện (ô),Báo trước đòn (giây),Hồi sau đòn (giây),Ngưỡng choáng (sát thương),Hệ số bị đẩy lùi,Id\n" +
            "Bầy Marrella,5,0,0,3,1,0,1,4,0,0,0,1.5,marrella\n" +
            "Wiwaxia,30,1,2,1.5,5,0,6,5,0.4,1,15,0.3,wiwaxia\n" +
            "Bọt biển Vauxia,0,0,0,0,0,0,,6,,,,,vauxia\n" +
            "Hình nộm luyện tập (sandbox),15,0,0,0,2,3,3,0,0,0,0,0,dummy\n" +
            "Tổng,,,,,,,,,,,,,\n";

        private const string AiCsv =
            "Thông số,Giá trị,Id\n" +
            "Lực đẩy lùi gốc của quái,6,enemy_knockback_speed\n" +
            "Thời gian bị đẩy lùi,0.25,enemy_knockback_time\n" +
            "Thời gian choáng,1.2,stun_time\n" +
            "Thời gian quên mục tiêu,2,lose_target_time\n" +
            "Bán kính hàng xóm của bầy,2,flock_neighbor_radius\n" +
            "Khoảng cách tách bầy,0.8,flock_separation_distance\n" +
            "Trọng số tách,1.5,flock_separation_weight\n" +
            "Trọng số đồng hướng,1,flock_alignment_weight\n" +
            "Trọng số gắn kết,0.8,flock_cohesion_weight\n" +
            "Trọng số né người chơi,2,flock_flee_weight\n" +
            "Số con tối đa mỗi phòng,40,flock_max_per_room\n" +
            "Isoxys shell,1,isoxys_shell_time\n" +
            "Wiwaxia armor,3,wiwaxia_scale_armor\n" +
            "Vauxia pull,2,vauxia_pull_speed\n" +
            "Lure radius,5,ctenophore_lure_radius\n" +
            "Lure keep,1.5,ctenophore_lure_keep\n" +
            "Charge factor,2.5,boss_charge_speed_factor\n" +
            "Grab hold,1.5,grab_hold_time\n" +
            "Grab presses,6,grab_escape_presses\n" +
            "Pebbles,3,hurdia_pebble_count\n" +
            "Pebble speed,7,hurdia_pebble_speed\n" +
            "Approach,3,boss_approach_timeout\n" +
            "Spread,25,hurdia_pebble_spread\n" +
            "Enrage,1.3,amplectobelua_enrage_speed\n" +
            "Anomalocaris oxygen,8,anomalocaris_oxygen_time\n";

        private const string BossCsv =
            "Boss,Pha,Từ % máu,Đòn,Báo trước (giây),Sát thương (ô máu),Id\n" +
            "Hurdia,2,0.5,Húc liên tiếp,0.5,1,hurdia_double_charge\n" +
            "Amplectobelua,2,Khi một con chết,Nhanh hơn,0.4,1,amplectobelua_enrage\n" +
            "Anomalocaris,3 Tuyệt vọng,0.33,Lao 3 lần,0.5,2,anomalocaris_triple_charge\n";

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
            File.WriteAllText(Path.Combine(_csvDir, "AI quái.csv"), AiCsv);
            File.WriteAllText(Path.Combine(_csvDir, "Boss.csv"), BossCsv);
        }

        [Test]
        public void Import_WritesBossRulesAndAttacks_TextThresholdIsEventDriven()
        {
            BalanceImporter.Import(_csvDir, DataDir);

            var rules = Load<BossRules>("Enemies/BossRules.asset");
            Assert.AreEqual((2.5f, 1.5f, 6, 3, 7f, 1.3f, 8f), (rules.ChargeSpeedFactor, rules.GrabHoldTime, rules.GrabEscapePresses,
                rules.HurdiaPebbleCount, rules.HurdiaPebbleSpeed, rules.AmplectobeluaEnrageSpeed, rules.AnomalocarisOxygenTime));
            Assert.AreEqual((3f, 25f), (rules.ApproachTimeout, rules.HurdiaPebbleSpread));
            var hurdia = Load<BossAttack>("Bosses/Attack_HurdiaDoubleCharge.asset");
            Assert.AreEqual((2, 0.5f, 0.5f, 1), (hurdia.Phase, hurdia.FromHealth, hurdia.Windup, hurdia.Damage));
            Assert.AreEqual(-1f, Load<BossAttack>("Bosses/Attack_AmplectobeluaEnrage.asset").FromHealth);
            Assert.AreEqual((3, 2), (Load<BossAttack>("Bosses/Attack_AnomalocarisTripleCharge.asset").Phase,
                Load<BossAttack>("Bosses/Attack_AnomalocarisTripleCharge.asset").Damage));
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
            var world = Load<WorldRules>("World/WorldRules.asset");
            Assert.AreEqual(1, world.DnaCacheAmount);
            Assert.AreEqual(0.6f, world.MatCollapseDelay);
            Assert.AreEqual(1.5f, world.H2sDamagePeriod);
            Assert.AreEqual(3f, world.MudslideSpeed);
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
        public void Import_WritesEveryEnemyRow_BlankCellsAreZero()
        {
            BalanceImporter.Import(_csvDir, DataDir);

            Assert.AreEqual(4, AssetDatabase.FindAssets("t:EnemyData", new[] { DataDir }).Length, "one per Id; the total row is not an enemy");
            var wiwaxia = Load<EnemyData>("Enemies/Enemy_Wiwaxia.asset");
            Assert.AreEqual("wiwaxia", wiwaxia.Id);
            Assert.AreEqual(30, wiwaxia.MaxHealth);
            Assert.AreEqual(1, wiwaxia.ContactDamage);
            Assert.AreEqual(2, wiwaxia.AttackDamage);
            Assert.AreEqual(1.5f, wiwaxia.Speed);
            Assert.AreEqual(5f, wiwaxia.DetectRange);
            Assert.AreEqual(0.4f, wiwaxia.Windup);
            Assert.AreEqual(1f, wiwaxia.Recovery);
            Assert.AreEqual(15, wiwaxia.StunThreshold);
            Assert.AreEqual(0.3f, wiwaxia.KnockbackFactor);
            Assert.AreEqual(1.5f, Load<EnemyData>("Enemies/Enemy_Marrella.asset").KnockbackFactor);

            var vauxia = Load<EnemyData>("Enemies/Enemy_Vauxia.asset");
            Assert.AreEqual(6f, vauxia.DetectRange);
            Assert.AreEqual(0f, vauxia.Windup, "blank cell = 0");
            Assert.AreEqual(0, vauxia.StunThreshold, "blank cell = 0");
            Assert.AreEqual(0f, vauxia.KnockbackFactor, "blank cell = 0");
        }

        [Test]
        public void Import_WritesEnemyRulesAndFlockSettings()
        {
            BalanceImporter.Import(_csvDir, DataDir);

            var rules = Load<EnemyRules>("Enemies/EnemyRules.asset");
            Assert.AreEqual(6f, rules.KnockbackSpeed);
            Assert.AreEqual(0.25f, rules.KnockbackTime);
            Assert.AreEqual(1.2f, rules.StunTime);
            Assert.AreEqual(2f, rules.LoseTargetTime);
            Assert.AreEqual(1f, rules.IsoxysShellTime);
            Assert.AreEqual(3, rules.WiwaxiaScaleArmor);
            Assert.AreEqual(2f, rules.VauxiaPullSpeed);
            Assert.AreEqual(5f, rules.CtenophoreLureRadius);
            Assert.AreEqual(1.5f, rules.CtenophoreLureKeep);

            var flock = Load<FlockSettings>("Enemies/FlockSettings.asset");
            Assert.AreEqual(2f, flock.NeighborRadius);
            Assert.AreEqual(0.8f, flock.SeparationDistance);
            Assert.AreEqual(1.5f, flock.SeparationWeight);
            Assert.AreEqual(1f, flock.AlignmentWeight);
            Assert.AreEqual(0.8f, flock.CohesionWeight);
            Assert.AreEqual(2f, flock.FleeWeight);
            Assert.AreEqual(40, flock.MaxPerRoom);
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

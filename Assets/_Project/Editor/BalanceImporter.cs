using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Gene.Combat;
using Gene.Enemies;
using Gene.Evolution;
using Gene.Player;
using Gene.World;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>Writes Docs/Balance/*.csv into ScriptableObject assets (T7). Reads Người chơi, Năng lực, Kẻ địch (every row), Đặc điểm, Kinh tế vùng, AI quái and Boss.</summary>
    public static class BalanceImporter
    {
        private const string PlayerSheet = "Người chơi";
        private const string AbilitySheet = "Năng lực";
        private const string EnemySheet = "Kẻ địch";
        private const string TraitSheet = "Đặc điểm";
        private const string RegionSheet = "Kinh tế vùng";
        private const string AiSheet = "AI quái";
        private const string BossSheet = "Boss";
        private const string Value = "Giá trị";

        [MenuItem("Gene/Import Balance")]
        public static void ImportFromMenu()
        {
            try
            {
                Import("Docs/Balance", "Assets/_Project/Data");
                Debug.Log("Balance imported from Docs/Balance.");
            }
            catch (Exception e) when (e is KeyNotFoundException or InvalidDataException or FormatException or IOException)
            {
                Debug.LogError("Balance import failed: " + e.Message);
            }
        }

        /// <summary>Reads and validates everything first, so a bad CSV leaves assets untouched.</summary>
        public static void Import(string csvDir, string dataDir)
        {
            var player = Load(csvDir, PlayerSheet);
            var abilities = Load(csvDir, AbilitySheet);
            var enemies = Load(csvDir, EnemySheet);
            var traits = Load(csvDir, TraitSheet);
            var regions = Load(csvDir, RegionSheet);
            var ai = Load(csvDir, AiSheet);
            var bosses = Load(csvDir, BossSheet);

            var health = player.GetInt("start_health", Value);
            var speed = player.GetFloat("swim_speed", Value);
            var acceleration = player.GetFloat("swim_acceleration", Value);
            var deceleration = player.GetFloat("swim_deceleration", Value);
            var biteDamage = player.GetInt("bite_damage", Value);
            var biteCooldown = player.GetFloat("bite_cooldown", Value);
            var biteRange = player.GetFloat("bite_range", Value);
            var invuln = player.GetFloat("hurt_invuln_time", Value);
            var knockback = player.GetFloat("knockback_speed", Value);
            var envDamage = player.GetInt("env_damage", Value);
            var hitstopFrames = player.GetInt("hitstop_frames", Value);
            var pogoDamage = player.GetInt("pogo_damage", Value);
            var pogoSpeed = player.GetFloat("pogo_bounce_speed", Value);
            var pogoHold = player.GetFloat("pogo_no_decel_time", Value);
            var currentSpeed = player.GetFloat("current_speed", Value);
            var respawnDelay = player.GetFloat("respawn_delay", Value);
            var oxygenCapacity = player.GetFloat("oxygen_capacity", Value);
            var oxygenDrainPeriod = player.GetFloat("oxygen_drain_period", Value);
            var oxygenRefillTime = player.GetFloat("oxygen_refill_time", Value);
            var darkAmbient = player.GetFloat("dark_ambient", Value);
            var darkVision = player.GetFloat("dark_vision", Value);
            var dnaCache = player.GetInt("dna_cache_amount", Value);
            var matDelay = player.GetFloat("mat_collapse_delay", Value);
            var h2sPeriod = player.GetFloat("h2s_damage_period", Value);
            var mudSpeed = player.GetFloat("mudslide_speed", Value);
            var biomassPerHeart = player.GetInt("biomass_per_heart", Value);
            var biomassPerHit = player.GetInt("biomass_per_hit", Value);
            var legacyFactor = player.GetFloat("legacy_factor", Value);
            var regionIds = regions.Ids.ToArray();
            var regionHearts = regionIds.Select(id => regions.GetInt(id, "Trần máu thêm")).ToArray();
            var enemyRows = enemies.Ids.Select(id => (id, health: enemies.GetInt(id, "Máu"),
                biomass: enemies.GetInt(id, "Sinh khối rơi"), dna: enemies.GetInt(id, "DNA rơi"),
                contact: OptInt(enemies, id, "ST chạm"), attack: OptInt(enemies, id, "ST đòn"),
                speed: OptFloat(enemies, id, "Tốc độ (unit/s)", 0f), detect: OptFloat(enemies, id, "Tầm phát hiện (ô)", 0f),
                windup: OptFloat(enemies, id, "Báo trước đòn (giây)", 0f), recovery: OptFloat(enemies, id, "Hồi sau đòn (giây)", 0f),
                stun: OptInt(enemies, id, "Ngưỡng choáng (sát thương)"), knockback: OptFloat(enemies, id, "Hệ số bị đẩy lùi", 0f))).ToList();
            var traitRows = traits.Ids.Select(id => (id, slot: ParseSlot(traits, id), chapter: traits.GetText(id, "Kỷ").Trim(),
                cost: traits.GetInt(id, "Chi phí DNA"),
                swim: OptFloat(traits, id, "Hệ số tốc độ bơi", 1f), armor: OptInt(traits, id, "Giáp"),
                bite: OptInt(traits, id, "Sát thương cắn"), dash: OptFloat(traits, id, "Bất tử lao thêm (giây)", 0f),
                light: OptFloat(traits, id, "Bán kính sáng (ô)", 0f), leech: OptInt(traits, id, "Hút sinh khối"),
                spine: OptInt(traits, id, "Sát thương gai"))).ToList();
            var abilityRows = abilities.Ids.Select(id => (id,
                power: abilities.GetFloat(id, "Công suất"),
                duration: abilities.GetFloat(id, "Thời lượng (giây)"),
                cooldown: abilities.GetFloat(id, "Hồi chiêu (giây)"))).ToList();

            var bossRows = bosses.Ids.Select(id => (id, phase: LeadingInt(bosses, id, "Pha"),
                from: float.TryParse(bosses.GetText(id, "Từ % máu"), NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : -1f, // text = started by an event
                windup: bosses.GetFloat(id, "Báo trước (giây)"), damage: bosses.GetInt(id, "Sát thương (ô máu)"))).ToList();

            var abilityDir = EnsureFolder(dataDir + "/Abilities");
            var existing = AssetDatabase.FindAssets("t:" + nameof(AbilityData), new[] { abilityDir })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToDictionary(p => AssetDatabase.LoadAssetAtPath<AbilityData>(p).Id);
            foreach (var orphan in existing.Keys.Where(id => !abilities.Ids.Contains(id)))
                throw new KeyNotFoundException($"{AbilitySheet}.csv: Id '{orphan}' not found (needed by {existing[orphan]}).");

            WriteAsset<BodyProfile>(EnsureFolder(dataDir + "/Player") + "/Body_Ch1Start.asset",
                ("_baseHealth", health), ("_maxSpeed", speed), ("_acceleration", acceleration), ("_deceleration", deceleration),
                ("_biteDamage", biteDamage), ("_biteCooldown", biteCooldown), ("_biteRange", biteRange),
                ("_hurtInvulnTime", invuln), ("_knockbackSpeed", knockback),
                ("_pogoDamage", pogoDamage), ("_pogoBounceSpeed", pogoSpeed), ("_pogoNoDecelTime", pogoHold));
            WriteAsset<CombatRules>(EnsureFolder(dataDir + "/Combat") + "/CombatRules.asset", ("_envDamage", envDamage), ("_hitstopFrames", hitstopFrames));
            WriteAsset<WorldRules>(EnsureFolder(dataDir + "/World") + "/WorldRules.asset", ("_currentSpeed", currentSpeed), ("_respawnDelay", respawnDelay),
                ("_oxygenCapacity", oxygenCapacity), ("_oxygenDrainPeriod", oxygenDrainPeriod), ("_oxygenRefillTime", oxygenRefillTime),
                ("_darkAmbient", darkAmbient), ("_darkVision", darkVision),
                ("_dnaCacheAmount", dnaCache), ("_matCollapseDelay", matDelay), ("_h2sDamagePeriod", h2sPeriod), ("_mudslideSpeed", mudSpeed));
            WriteAsset<EconomyRules>(EnsureFolder(dataDir + "/Evolution") + "/EconomyRules.asset",
                ("_biomassPerHeart", biomassPerHeart), ("_biomassPerHit", biomassPerHit), ("_legacyFactor", legacyFactor),
                ("_regionIds", regionIds), ("_regionExtraHearts", regionHearts));
            var enemyDir = EnsureFolder(dataDir + "/Enemies");
            foreach (var row in enemyRows)
                WriteAsset<EnemyData>($"{enemyDir}/Enemy_{Pascal(row.id)}.asset",
                    ("_id", row.id), ("_maxHealth", row.health), ("_biomassDrop", row.biomass), ("_dnaDrop", row.dna),
                    ("_contactDamage", row.contact), ("_attackDamage", row.attack), ("_speed", row.speed), ("_detectRange", row.detect),
                    ("_windup", row.windup), ("_recovery", row.recovery), ("_stunThreshold", row.stun), ("_knockbackFactor", row.knockback));
            WriteAsset<EnemyRules>(enemyDir + "/EnemyRules.asset",
                ("_knockbackSpeed", ai.GetFloat("enemy_knockback_speed", Value)), ("_knockbackTime", ai.GetFloat("enemy_knockback_time", Value)),
                ("_stunTime", ai.GetFloat("stun_time", Value)), ("_loseTargetTime", ai.GetFloat("lose_target_time", Value)),
                ("_isoxysShellTime", ai.GetFloat("isoxys_shell_time", Value)), ("_wiwaxiaScaleArmor", ai.GetInt("wiwaxia_scale_armor", Value)),
                ("_vauxiaPullSpeed", ai.GetFloat("vauxia_pull_speed", Value)),
                ("_ctenophoreLureRadius", ai.GetFloat("ctenophore_lure_radius", Value)), ("_ctenophoreLureKeep", ai.GetFloat("ctenophore_lure_keep", Value)));
            WriteAsset<FlockSettings>(enemyDir + "/FlockSettings.asset",
                ("_neighborRadius", ai.GetFloat("flock_neighbor_radius", Value)), ("_separationDistance", ai.GetFloat("flock_separation_distance", Value)),
                ("_separationWeight", ai.GetFloat("flock_separation_weight", Value)), ("_alignmentWeight", ai.GetFloat("flock_alignment_weight", Value)),
                ("_cohesionWeight", ai.GetFloat("flock_cohesion_weight", Value)), ("_fleeWeight", ai.GetFloat("flock_flee_weight", Value)),
                ("_maxPerRoom", ai.GetInt("flock_max_per_room", Value)));
            WriteAsset<BossRules>(enemyDir + "/BossRules.asset",
                ("_chargeSpeedFactor", ai.GetFloat("boss_charge_speed_factor", Value)), ("_grabHoldTime", ai.GetFloat("grab_hold_time", Value)),
                ("_grabEscapePresses", ai.GetInt("grab_escape_presses", Value)), ("_hurdiaPebbleCount", ai.GetInt("hurdia_pebble_count", Value)),
                ("_hurdiaPebbleSpeed", ai.GetFloat("hurdia_pebble_speed", Value)), ("_amplectobeluaEnrageSpeed", ai.GetFloat("amplectobelua_enrage_speed", Value)),
                ("_anomalocarisOxygenTime", ai.GetFloat("anomalocaris_oxygen_time", Value)),
                ("_approachTimeout", ai.GetFloat("boss_approach_timeout", Value)), ("_hurdiaPebbleSpread", ai.GetFloat("hurdia_pebble_spread", Value)));
            foreach (var row in bossRows)
                WriteAsset<BossAttack>($"{EnsureFolder(dataDir + "/Bosses")}/Attack_{Pascal(row.id)}.asset",
                    ("_id", row.id), ("_phase", row.phase), ("_fromHealth", row.from), ("_windup", row.windup), ("_damage", row.damage));
            foreach (var row in traitRows)
                WriteAsset<TraitData>($"{EnsureFolder(dataDir + "/Traits")}/Trait_{Pascal(row.id)}.asset",
                    ("_id", row.id), ("_slot", row.slot), ("_chapterId", row.chapter), ("_dnaCost", row.cost),
                    ("_swimSpeedMultiplier", row.swim), ("_armor", row.armor), ("_biteDamage", row.bite),
                    ("_dashInvulnBonus", row.dash), ("_lightRadius", row.light), ("_biomassLeech", row.leech), ("_spineDamage", row.spine));

            foreach (var row in abilityRows)
            {
                var path = existing.TryGetValue(row.id, out var p) ? p : $"{abilityDir}/Ability_{Pascal(row.id)}.asset";
                WriteAsset<AbilityData>(path,
                    ("_id", row.id), ("_power", row.power), ("_duration", row.duration), ("_cooldown", row.cooldown));
            }
            AssetDatabase.SaveAssets();

            var unused = player.UnusedIds.ToList();
            if (unused.Count > 0)
                Debug.LogWarning($"{PlayerSheet}.csv: {unused.Count} Id not used by any asset yet: {string.Join(", ", unused)}");
        }

        // Trait effect cells are blank when the trait does not have that effect.
        private static float OptFloat(BalanceSheet sheet, string id, string column, float blank) =>
            sheet.GetText(id, column).Trim().Length == 0 ? blank : sheet.GetFloat(id, column);

        private static int OptInt(BalanceSheet sheet, string id, string column) =>
            sheet.GetText(id, column).Trim().Length == 0 ? 0 : sheet.GetInt(id, column);

        // "1 Săn mồi" -> 1
        private static int LeadingInt(BalanceSheet sheet, string id, string column)
        {
            var text = sheet.GetText(id, column).Trim();
            var digits = new string(text.TakeWhile(char.IsDigit).ToArray());
            return digits.Length > 0 ? int.Parse(digits, CultureInfo.InvariantCulture) : throw new FormatException($"{BossSheet}.csv: {id}: '{column}' does not start with a number.");
        }

        private static TraitSlot ParseSlot(BalanceSheet sheet, string id)
        {
            var text = sheet.GetText(id, "Ô").Trim();
            return text switch
            {
                "Vũ khí" => TraitSlot.Weapon,
                "Phòng thủ" => TraitSlot.Defense,
                "Giác quan" => TraitSlot.Sense,
                _ => throw new InvalidDataException($"{TraitSheet}.csv: unknown slot '{text}' for '{id}'."),
            };
        }

        private static BalanceSheet Load(string csvDir, string sheet) =>
            BalanceSheet.Parse(sheet, File.ReadAllText(Path.Combine(csvDir, sheet + ".csv")));

        // New assets get their values before CreateAsset: values written after CreateAsset were lost
        // when an asset at the same path had been deleted earlier in the session.
        private static void WriteAsset<T>(string path, params (string field, object value)[] values) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            var isNew = !asset;
            if (isNew) asset = ScriptableObject.CreateInstance<T>();
            Write(asset, values);
            if (isNew) AssetDatabase.CreateAsset(asset, path);
        }

        private static void Write(UnityEngine.Object asset, (string field, object value)[] values)
        {
            var so = new SerializedObject(asset);
            foreach (var (field, value) in values)
            {
                var property = so.FindProperty(field) ?? throw new MissingFieldException(asset.GetType().Name, field);
                switch (value)
                {
                    case int i: property.intValue = i; break;
                    case float f: property.floatValue = f; break;
                    case string s: property.stringValue = s; break;
                    case Enum e: property.enumValueIndex = Convert.ToInt32(e); break;
                    case string[] strings:
                        property.arraySize = strings.Length;
                        for (var k = 0; k < strings.Length; k++) property.GetArrayElementAtIndex(k).stringValue = strings[k];
                        break;
                    case int[] ints:
                        property.arraySize = ints.Length;
                        for (var k = 0; k < ints.Length; k++) property.GetArrayElementAtIndex(k).intValue = ints[k];
                        break;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(asset); // otherwise SaveAssets may skip it and a reload reads the empty file
        }

        private static string EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return path;
            var parent = EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
            return path;
        }

        private static string Pascal(string id) =>
            string.Concat(id.Split('_').Select(part => char.ToUpperInvariant(part[0]) + part.Substring(1)));
    }
}

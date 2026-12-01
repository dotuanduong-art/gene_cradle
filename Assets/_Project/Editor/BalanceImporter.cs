using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gene.Evolution;
using Gene.Player;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>Writes Docs/Balance/*.csv into ScriptableObject assets (T7). M0 reads Người chơi and Năng lực only.</summary>
    public static class BalanceImporter
    {
        private const string PlayerSheet = "Người chơi";
        private const string AbilitySheet = "Năng lực";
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

            var health = player.GetInt("start_health", Value);
            var speed = player.GetFloat("swim_speed", Value);
            var acceleration = player.GetFloat("swim_acceleration", Value);
            var deceleration = player.GetFloat("swim_deceleration", Value);
            var abilityRows = abilities.Ids.Select(id => (id,
                power: abilities.GetFloat(id, "Công suất"),
                duration: abilities.GetFloat(id, "Thời lượng (giây)"),
                cooldown: abilities.GetFloat(id, "Hồi chiêu (giây)"))).ToList();

            var abilityDir = EnsureFolder(dataDir + "/Abilities");
            var existing = AssetDatabase.FindAssets("t:" + nameof(AbilityData), new[] { abilityDir })
                .Select(AssetDatabase.GUIDToAssetPath)
                .ToDictionary(p => AssetDatabase.LoadAssetAtPath<AbilityData>(p).Id);
            foreach (var orphan in existing.Keys.Where(id => !abilities.Ids.Contains(id)))
                throw new KeyNotFoundException($"{AbilitySheet}.csv: Id '{orphan}' not found (needed by {existing[orphan]}).");

            WriteAsset<BodyProfile>(EnsureFolder(dataDir + "/Player") + "/Body_Ch1Start.asset",
                ("_baseHealth", health), ("_maxSpeed", speed), ("_acceleration", acceleration), ("_deceleration", deceleration));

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

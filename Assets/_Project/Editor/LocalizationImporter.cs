using System;
using System.IO;
using Gene.UI;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace Gene.Editor
{
    /// <summary>
    /// Writes Docs/Localization/UI.csv (header "Key,vi,en"; one column per locale code) into the "UI" string table collection.
    /// Adds missing keys, updates existing ones, leaves keys that are not in the CSV alone. Run again after editing the CSV.
    /// A new language is a new column whose header is the locale code, plus a table for it in the collection.
    /// </summary>
    public static class LocalizationImporter
    {
        public const string DefaultCsv = "Docs/Localization/UI.csv";

        [MenuItem("Gene/Import UI Strings")]
        public static void ImportDefault()
        {
            var count = Import(Path.Combine(Path.GetDirectoryName(Application.dataPath), DefaultCsv));
            Debug.Log($"UI strings: {count} keys imported from {DefaultCsv}.");
        }

        /// <summary>Returns the number of keys written.</summary>
        public static int Import(string csvPath)
        {
            var rows = CsvTable.Parse(File.ReadAllText(csvPath));
            if (rows.Count == 0 || rows[0].Length < 2 || rows[0][0] != "Key")
                throw new InvalidDataException($"{csvPath}: first row must be 'Key,<locale>,...'.");

            var collection = LocalizationEditorSettings.GetStringTableCollection(Loc.Table)
                ?? throw new InvalidOperationException($"No string table collection '{Loc.Table}'.");
            var header = rows[0];
            var tables = new StringTable[header.Length];
            for (var c = 1; c < header.Length; c++)
                tables[c] = collection.GetTable(new LocaleIdentifier(header[c])) as StringTable
                    ?? throw new InvalidOperationException($"Collection '{Loc.Table}' has no table for locale '{header[c]}'.");

            var written = 0;
            for (var r = 1; r < rows.Count; r++)
            {
                var row = rows[r];
                if (row.Length != header.Length || string.IsNullOrEmpty(row[0]))
                    throw new InvalidDataException($"{csvPath} line {r + 1}: expected {header.Length} fields with a key.");
                for (var c = 1; c < header.Length; c++) tables[c].AddEntry(row[0], row[c]);
                written++;
            }

            EditorUtility.SetDirty(collection.SharedData);
            for (var c = 1; c < tables.Length; c++) EditorUtility.SetDirty(tables[c]);
            AssetDatabase.SaveAssets();
            return written;
        }
    }
}

using System;
using System.IO;
using UnityEngine;

namespace Gene.Core
{
    /// <summary>
    /// JSON save slots in one folder (TDD §7, D31). Writes a temp file then swaps it in, keeping the previous save as .bak;
    /// a main file that is missing or unreadable falls back to the .bak. Pure C#: tests pass a temp folder.
    /// </summary>
    public sealed class SaveStore
    {
        public const int SlotCount = 3;

        private readonly string _dir;

        public SaveStore(string dir) => _dir = dir;

        private string PathOf(int slot) => System.IO.Path.Combine(_dir, $"slot{slot}.json");

        public bool Exists(int slot) => File.Exists(PathOf(slot)) || File.Exists(PathOf(slot) + ".bak");

        public void Save(int slot, SaveData data)
        {
            Directory.CreateDirectory(_dir);
            var main = PathOf(slot);
            var temp = main + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (File.Exists(main)) File.Replace(temp, main, main + ".bak"); // atomic swap on the same volume
            else File.Move(temp, main);
        }

        /// <summary>False when neither the save nor its backup can be read.</summary>
        public bool TryLoad(int slot, out SaveData data)
        {
            var main = PathOf(slot);
            return TryRead(main, out data) || TryRead(main + ".bak", out data);
        }

        public void Delete(int slot)
        {
            foreach (var suffix in new[] { "", ".bak", ".tmp" }) File.Delete(PathOf(slot) + suffix);
        }

        private static bool TryRead(string path, out SaveData data)
        {
            data = null;
            if (!File.Exists(path)) return false;
            try { data = JsonUtility.FromJson<SaveData>(File.ReadAllText(path)); }
            catch (ArgumentException) { return false; } // malformed JSON
            return data != null && data.Version > 0 && data.Version <= SaveData.CurrentVersion;
        }
    }
}

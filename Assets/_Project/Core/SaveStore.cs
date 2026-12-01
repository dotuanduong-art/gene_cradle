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

        /// <summary>The slot written last (by file time), or -1 when no slot exists. For "Continue".</summary>
        public int MostRecentSlot()
        {
            var best = -1;
            var bestTime = DateTime.MinValue;
            for (var slot = 0; slot < SlotCount; slot++)
            {
                if (!Exists(slot)) continue;
                var path = File.Exists(PathOf(slot)) ? PathOf(slot) : PathOf(slot) + ".bak";
                var time = File.GetLastWriteTimeUtc(path);
                if (best < 0 || time > bestTime) (best, bestTime) = (slot, time);
            }
            return best;
        }

        public void Save(int slot, SaveData data)
        {
            Directory.CreateDirectory(_dir);
            var main = PathOf(slot);
            var temp = main + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(data, true)); // opens and closes the file itself
            try { Swap(temp, main); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) // Windows reports a held file as either
            {
                // Antivirus or the search indexer can hold a just-written file for a moment: wait once, then retry.
                System.Threading.Thread.Sleep(RetryDelayMs);
                Swap(temp, main);
            }
        }

        private const int RetryDelayMs = 100; // not balance: an OS file-lock wait

        private static void Swap(string temp, string main)
        {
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

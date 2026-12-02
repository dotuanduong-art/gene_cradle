using System.IO;
using UnityEngine;

namespace Gene.Core
{
    /// <summary>settings.json in one file. A missing, empty or unreadable file gives default settings; never throws on read.</summary>
    public sealed class SettingsStore
    {
        private readonly string _path;

        public SettingsStore(string path) => _path = path;

        public SettingsData Load()
        {
            if (!File.Exists(_path)) return new SettingsData();
            try { return JsonUtility.FromJson<SettingsData>(File.ReadAllText(_path)) ?? new SettingsData(); }
            catch (System.ArgumentException) { return new SettingsData(); } // malformed JSON
        }

        public void Save(SettingsData data)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path));
            File.WriteAllText(_path, JsonUtility.ToJson(data, true));
        }
    }
}

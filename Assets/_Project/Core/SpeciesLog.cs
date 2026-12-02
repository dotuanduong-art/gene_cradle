using System;

namespace Gene.Core
{
    /// <summary>Kill counts per species stored in SaveData.KillCounts as "id:count" (same style as the region hearts). Pure C#.</summary>
    public static class SpeciesLog
    {
        /// <summary>Counts one kill and marks the species as seen. Returns the new count.</summary>
        public static int RecordKill(SaveData data, string speciesId)
        {
            var count = Kills(data, speciesId) + 1;
            data.KillCounts.RemoveAll(e => e.StartsWith(speciesId + ":", StringComparison.Ordinal));
            data.KillCounts.Add($"{speciesId}:{count}");
            if (!data.SeenSpecies.Contains(speciesId)) data.SeenSpecies.Add(speciesId);
            return count;
        }

        public static int Kills(SaveData data, string speciesId)
        {
            var entry = data.KillCounts.Find(e => e.StartsWith(speciesId + ":", StringComparison.Ordinal));
            return entry == null ? 0 : int.Parse(entry.Substring(speciesId.Length + 1));
        }
    }
}

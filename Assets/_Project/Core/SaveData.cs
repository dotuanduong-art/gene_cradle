using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gene.Core
{
    /// <summary>One save slot (TDD §7). Only string Ids, never asset references. Public fields: JsonUtility data.</summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;

        public int Version = CurrentVersion;
        public string ChapterId;
        /// <summary>Room scene of the last activated gene cradle, and the cradle's Id in it.</summary>
        public string CradleRoom;
        public string CradleId;
        public int MaxHealth;
        public int Biomass;
        public int Dna;
        public List<string> Abilities = new();
        public List<string> OwnedTraits = new();
        public List<string> EquippedTraits = new();
        public List<string> DefeatedBosses = new();
        public List<string> ExploredRooms = new();
        public List<string> CollectedSecrets = new();
        /// <summary>Light doors (LightDoor) that were opened; they stay open.</summary>
        public List<string> OpenedDoors = new();
        public List<string> SeenSpecies = new();
        /// <summary>Hearts gained from biomass per region Id ("v1:2"); capped per region.</summary>
        public List<string> RegionHearts = new();
        /// <summary>Gene shell left at death. JsonUtility cannot store null, so HasShell says whether it exists.</summary>
        public bool HasShell;
        public GeneShellData Shell = new();
        public float PlayTimeSeconds;
        public int Deaths;
        /// <summary>Kills per species as "id:count" (see SpeciesLog); a species with a kill is also in SeenSpecies.</summary>
        public List<string> KillCounts = new();
        public List<MapPin> Pins = new();
    }

    /// <summary>A pin the player placed on the map (UIUX 3). Kind indexes the six pin kinds; Position is in map units.</summary>
    [Serializable]
    public sealed class MapPin
    {
        public string Chapter;
        public string Room;
        public Vector2 Position;
        public int Kind;
    }

    [Serializable]
    public sealed class GeneShellData
    {
        public string Room;
        public Vector2 Position;
        public int Biomass;
        public int Dna;
    }
}

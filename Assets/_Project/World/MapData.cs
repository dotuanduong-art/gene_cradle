using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gene.World
{
    /// <summary>Plain record of one door (TDD §7). Public fields: serialized data, like SaveData.</summary>
    [Serializable]
    public sealed class DoorInfo
    {
        public string Id;
        public string TargetRoom;
        public string TargetDoor;
        /// <summary>AbilityData Ids of every AbilityGate guarding this door.</summary>
        public List<string> Requires = new();
    }

    [Serializable]
    public sealed class RoomInfo
    {
        public string Id;
        public string Region;
        public string ScenePath;
        /// <summary>Room bounds placed on the chapter map, in units.</summary>
        public Rect MapRect;
        public List<DoorInfo> Doors = new();
    }

    /// <summary>The chapter's rooms and doors, built from the room scenes by the Editor (Gene/Build Map Data). The game reads this, never the scenes.</summary>
    [CreateAssetMenu(menuName = "Gene/Map Data")]
    public sealed class MapData : ScriptableObject
    {
        [SerializeField] private List<RoomInfo> _rooms = new();

        public IReadOnlyList<RoomInfo> Rooms => _rooms;

        public RoomInfo Find(string roomId) =>
            _rooms.FirstOrDefault(r => r.Id == roomId) ?? throw new KeyNotFoundException($"MapData: no room '{roomId}'.");

        public void Set(IEnumerable<RoomInfo> rooms) => _rooms = rooms.ToList();

        /// <summary>Doors whose target room or door is missing, or whose target does not lead back. Empty when the map is sound.</summary>
        public IEnumerable<string> BrokenDoors()
        {
            foreach (var room in _rooms)
            foreach (var door in room.Doors)
            {
                var target = _rooms.FirstOrDefault(r => r.Id == door.TargetRoom);
                var back = target?.Doors.FirstOrDefault(d => d.Id == door.TargetDoor);
                if (back == null) yield return $"{room.Id}/{door.Id} → {door.TargetRoom}/{door.TargetDoor}: target missing";
                else if (back.TargetRoom != room.Id || back.TargetDoor != door.Id) yield return $"{room.Id}/{door.Id}: target does not lead back";
            }
        }
    }
}

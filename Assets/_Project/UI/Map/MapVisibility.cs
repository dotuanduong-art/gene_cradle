using System.Collections.Generic;
using Gene.World;

namespace Gene.UI
{
    public enum RoomVisibility { Hidden, Outline, Explored }

    /// <summary>Which rooms the map draws (UIUX 3): explored = full, seen through a door of an explored room = outline only, the rest = hidden. Pure.</summary>
    public static class MapVisibility
    {
        public static Dictionary<string, RoomVisibility> Compute(IReadOnlyList<RoomInfo> rooms, ICollection<string> explored)
        {
            var result = new Dictionary<string, RoomVisibility>();
            foreach (var room in rooms) result[room.Id] = explored.Contains(room.Id) ? RoomVisibility.Explored : RoomVisibility.Hidden;
            foreach (var room in rooms)
            {
                if (!explored.Contains(room.Id)) continue;
                foreach (var door in room.Doors)
                    if (result.TryGetValue(door.TargetRoom, out var seen) && seen == RoomVisibility.Hidden) result[door.TargetRoom] = RoomVisibility.Outline;
            }
            return result;
        }
    }
}

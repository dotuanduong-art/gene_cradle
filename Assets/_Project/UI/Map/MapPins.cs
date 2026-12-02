using System.Collections.Generic;
using Gene.Core;
using UnityEngine;

namespace Gene.UI
{
    public enum PinResult { Placed, Changed, Removed, Full }

    /// <summary>
    /// Pin rules (UIUX 3): 6 kinds, at most 30 per chapter, one per room. One key does it all: Submit on a room cycles
    /// no pin, kind 0, kind 1 ... kind 5, no pin. Pure.
    /// </summary>
    public static class MapPins
    {
        // UI spec constants (Docs/UIUX.md section 3), not balance numbers.
        public const int KindCount = 6;
        public const int MaxPerChapter = 30;

        public static PinResult Cycle(List<MapPin> pins, string chapter, string room, Vector2 position)
        {
            var existing = pins.Find(p => p.Chapter == chapter && p.Room == room);
            if (existing == null)
            {
                if (Count(pins, chapter) >= MaxPerChapter) return PinResult.Full;
                pins.Add(new MapPin { Chapter = chapter, Room = room, Position = position, Kind = 0 });
                return PinResult.Placed;
            }
            if (existing.Kind + 1 >= KindCount)
            {
                pins.Remove(existing);
                return PinResult.Removed;
            }
            existing.Kind++;
            return PinResult.Changed;
        }

        public static int Count(List<MapPin> pins, string chapter) => pins.FindAll(p => p.Chapter == chapter).Count;
    }
}

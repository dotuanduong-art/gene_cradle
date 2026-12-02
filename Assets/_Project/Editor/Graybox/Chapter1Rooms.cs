using System.Collections.Generic;
using System.Linq;

namespace Gene.Editor
{
    /// <summary>Every Chapter 1 room definition: collects the <c>Rooms</c> array of each class named Chapter1Rooms_V*, so adding a region needs no registration.</summary>
    public static class Chapter1Rooms
    {
        public static IReadOnlyList<RoomDef> All =>
            typeof(Chapter1Rooms).Assembly.GetTypes()
                .Where(t => t.Name.StartsWith("Chapter1Rooms_V"))
                .OrderBy(t => t.Name)
                .SelectMany(t => (RoomDef[])t.GetField("Rooms").GetValue(null))
                .ToList();
    }
}

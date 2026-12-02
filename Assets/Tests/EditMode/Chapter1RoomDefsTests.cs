using System.Linq;
using Gene.Editor;
using NUnit.Framework;

namespace Gene.Tests.EditMode
{
    // Data-only checks of the Chapter 1 graybox rooms (no scenes are opened).
    public class Chapter1RoomDefsTests
    {
        private static readonly System.Collections.Generic.IReadOnlyList<RoomDef> Rooms = Chapter1Rooms.All;

        [Test]
        public void EveryRoom_PassesTheDataChecks()
        {
            // row widths and heights, door ids and openings (rock carved, no blocker in the first 3 tiles), door pairs for rooms that exist,
            // C/D/S/e/B cell counts against the lists, species/boss/ability names, gate targets, F/G/X/L companions
            var errors = Rooms.SelectMany(r => RoomGrid.Validate(r, Rooms)).ToList();
            CollectionAssert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void RoomIds_AreUnique_AndIncludeAllOfV1()
        {
            CollectionAssert.AllItemsAreUnique(Rooms.Select(r => r.Id));
            CollectionAssert.IsSubsetOf(new[] { "V1_01", "V1_02", "V1_03", "V1_04", "V1_05", "V1_06" }, Rooms.Select(r => r.Id));
        }

        [Test]
        public void CradleIds_AreUnique_AndComeFromC1ToC9()
        {
            var cradles = Rooms.SelectMany(r => r.Cradles).ToList();
            CollectionAssert.AllItemsAreUnique(cradles);
            CollectionAssert.IsSubsetOf(cradles, Enumerable.Range(1, 9).Select(i => "C" + i));
            if (Rooms.Any(r => r.Region == "v5")) CollectionAssert.AreEquivalent(Enumerable.Range(1, 9).Select(i => "C" + i), cradles); // whole chapter present
        }

        [Test]
        public void DnaCacheIds_AreUniqueAcrossTheChapter()
        {
            CollectionAssert.AllItemsAreUnique(Rooms.SelectMany(r => r.Caches));
        }

        [Test]
        public void Carving_OpensABorderDoorThroughRock()
        {
            var room = new RoomDef("V1_09", 0, 0, new RoomCanvas(12, 8).Rows()) { Doors = { new DoorDef("E1", 2, "V1_10", "W1") } };
            var carved = RoomGrid.Carved(room);
            // rows 2..4 from the top, last three columns
            for (var row = 2; row <= 4; row++) Assert.AreEqual("...", new string(carved[row].Skip(9).ToArray()));
            Assert.AreEqual('#', carved[1][11]);
            Assert.AreEqual('#', carved[5][11]);
        }

        [Test]
        public void Validate_CatchesBrokenDoorPairsAndCountMismatches()
        {
            var a = new RoomDef("V1_07", 0, 0, new RoomCanvas(12, 8).Fill(3, 3, 1, 1, 'C').Rows())
                { Doors = { new DoorDef("E1", 2, "V1_08", "W1") } };
            var b = new RoomDef("V1_08", 12, 0, new RoomCanvas(12, 8).Rows())
                { Doors = { new DoorDef("W1", 2, "V1_07", "E2") } };
            var errors = RoomGrid.Validate(a, new[] { a, b });
            Assert.IsTrue(errors.Any(e => e.Contains("1 'C' cells but 0 Cradles")), string.Join("\n", errors));
            Assert.IsTrue(errors.Any(e => e.Contains("V1_08 has no door") || e.Contains("does not point back")), string.Join("\n", errors));
        }
    }
}

using System.Linq;
using Gene.Editor;
using Gene.World;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // Phase 1 task 2: MapData is built from the room scenes; broken doors are reported.
    public class MapDataTests
    {
        private const string TempMap = "Assets/_Project/Scenes/Dev/Rooms/__Map_BuildTest.asset";

        [TearDown]
        public void DeleteTemp() => AssetDatabase.DeleteAsset(TempMap);

        [Test]
        public void Build_ReadsRoomsDoorsAndGates()
        {
            var map = MapDataBuilder.Build("Assets/_Project/Scenes/Dev/Rooms", TempMap);

            CollectionAssert.AreEqual(new[] { "Room_Test_01", "Room_Test_02" }, map.Rooms.Select(r => r.Id));
            var first = map.Find("Room_Test_01");
            Assert.AreEqual("test", first.Region);
            Assert.AreEqual("Assets/_Project/Scenes/Dev/Rooms/Room_Test_01.unity", first.ScenePath);
            Assert.AreEqual(new Rect(0f, 0f, 30f, 17f), first.MapRect);

            var east = first.Doors.Single(d => d.Id == "E");
            Assert.AreEqual(("Room_Test_02", "W"), (east.TargetRoom, east.TargetDoor));
            CollectionAssert.IsEmpty(east.Requires);
            CollectionAssert.AreEqual(new[] { "myomere_dash" }, first.Doors.Single(d => d.Id == "N").Requires);

            CollectionAssert.IsEmpty(map.BrokenDoors());
        }

        [Test]
        public void BrokenDoors_ReportsMissingTargetAndOneWay()
        {
            var map = ScriptableObject.CreateInstance<MapData>();
            map.Set(new[]
            {
                new RoomInfo { Id = "A", Doors = { new DoorInfo { Id = "1", TargetRoom = "B", TargetDoor = "1" }, new DoorInfo { Id = "2", TargetRoom = "C", TargetDoor = "1" } } },
                new RoomInfo { Id = "B", Doors = { new DoorInfo { Id = "1", TargetRoom = "A", TargetDoor = "2" } } },
            });

            var problems = map.BrokenDoors().ToList();
            Assert.AreEqual(3, problems.Count, string.Join("\n", problems));
            Assert.IsTrue(problems.Any(p => p.StartsWith("A/2") && p.Contains("missing")));
            Assert.IsTrue(problems.Any(p => p.StartsWith("A/1") && p.Contains("back")));
            Assert.IsTrue(problems.Any(p => p.StartsWith("B/1") && p.Contains("back")));
            Object.DestroyImmediate(map);
        }
    }
}

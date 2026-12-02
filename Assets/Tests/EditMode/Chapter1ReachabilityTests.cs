using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gene.Editor;
using Gene.Evolution;
using Gene.World;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gene.Tests.EditMode
{
    // Phase 6: reads the BUILT chapter 1 room scenes (not the RoomDefs) into a ProgressionGraph and searches it from cradle C1 with no abilities.
    // Model simplifications (see each comment): a room is split into areas by the doors' guards; a light puzzle is a one-way event in the area of its plates; the player wins every boss.
    public class Chapter1ReachabilityTests
    {
        private const string Folder = "Assets/_Project/Scenes/Chapter1";
        private static readonly string[] KeyOrder = { "myomere_dash", "compound_eye", "burrow", "extended_gills" }; // LDD_Ch1 section 4 (order received)

        private readonly ProgressionGraph _g = new();
        private readonly List<string> _rooms = new();
        private readonly Dictionary<string, string> _roomOf = new();                       // node -> room
        private readonly List<(string id, string node)> _cradles = new();
        private readonly List<(string room, string ability)> _gates = new();
        private readonly List<(string room, string boss, bool gatesOk, bool bossesOk)> _arenas = new();
        private readonly List<(string room, string boss)> _shortcuts = new();
        private string _endEvent;
        private List<(string room, string door, string toRoom, string toDoor)> _links;
        private readonly Dictionary<(string room, string door), bool> _spawnInside = new();
        private readonly List<(string room, string id)> _lightDoors = new();
        private readonly HashSet<string> _worldTypes = new();
        private readonly HashSet<string> _currentRooms = new();

        private static string Node(string room, string key) => $"{room}[{key}]";

        private static Vector3 Where(Component c)
        {
            var col = c.GetComponentInChildren<Collider2D>(true);
            return col && col.enabled && col.gameObject.activeInHierarchy ? col.bounds.center : c.transform.position;
        }

        private static RoomTransition Nearest(RoomTransition[] doors, Vector3 p) =>
            doors.OrderBy(d => ((Vector2)d.transform.position - (Vector2)p).sqrMagnitude).First();

        private static SerializedProperty Prop(Object o, string name) => new SerializedObject(o).FindProperty(name);

        private static string[] Needs(HashSet<string> a, HashSet<string> b) =>
            a.Except(b).Concat(b.Except(a)).ToArray();

        [OneTimeSetUp]
        public void BuildGraph()
        {
            var doorNode = new Dictionary<(string, string), string>();
            var links = new List<(string room, string door, string toRoom, string toDoor)>();
            foreach (var path in Directory.GetFiles(Folder, "Room_*.unity").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
            {
                var open = EditorSceneManager.GetSceneByPath(path);
                var scene = open.isLoaded ? open : EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try { Read(scene, doorNode, links); }
                finally { if (!open.isLoaded) EditorSceneManager.CloseScene(scene, true); }
            }
            foreach (var l in links)
            {
                Assert.IsTrue(doorNode.TryGetValue((l.toRoom, l.toDoor), out var to), $"{l.room}/{l.door} leads to missing door {l.toRoom}/{l.toDoor}");
                _g.AddEdge(doorNode[(l.room, l.door)], to, true);
            }
            _links = links;
            _g.Start = _cradles.Single(c => c.id == "C1").node;
        }

        private void Read(Scene scene, Dictionary<(string, string), string> doorNode, List<(string, string, string, string)> links)
        {
            T[] All<T>() where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();

            var room = scene.name;
            _rooms.Add(room);
            var doors = All<RoomTransition>();
            foreach (var t in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MonoBehaviour>(true)).Where(m => m).Select(m => m.GetType()).Where(ty => ty.Namespace == "Gene.World"))
                _worldTypes.Add(t.Name);
            if (All<WaterCurrent>().Length > 0) _currentRooms.Add(room);
            foreach (var l in All<LightDoor>()) _lightDoors.Add((room, Prop(l, "_id").stringValue));
            var bounds = All<Room>().Single().Bounds;
            foreach (var d in doors)
            {
                var half = Vector2.Scale(bounds.size, bounds.transform.lossyScale) * 0.5f;
                var local = (Vector2)bounds.transform.InverseTransformPoint(d.SpawnPoint) - bounds.offset;
                _spawnInside[(room, d.Id)] = Mathf.Abs(local.x * bounds.transform.lossyScale.x) <= half.x && Mathf.Abs(local.y * bounds.transform.lossyScale.y) <= half.y;
            }
            var arena = All<BossArena>().FirstOrDefault();
            var tokens = doors.ToDictionary(d => d.Id, _ => new HashSet<string>());
            foreach (var gate in All<AbilityGate>())
            {
                _gates.Add((room, gate.Required.Id));
                foreach (var d in doors.Where(d => gate.Guards(d.gameObject))) tokens[d.Id].Add("ab:" + gate.Required.Id);
            }
            // A blocker is assumed to close the door nearest to it (the graybox builder puts X and L in a door corridor).
            foreach (var s in All<ShortcutDoor>())
            {
                _shortcuts.Add((room, s.BossId));
                tokens[Nearest(doors, Where(s)).Id].Add("boss:" + s.BossId);
            }
            // The light door needs token "light:<room>", granted by the event of the same name (LightDoor saves its state, so it stays open: tokens never go away).
            foreach (var l in All<LightDoor>()) tokens[Nearest(doors, Where(l)).Id].Add("light:" + room);

            // Areas: doors with the same guards share one. In an arena room every door is its own area, and crossing needs the boss beaten
            // (the arena trigger covers the way between the doors and closes the gates).
            string Key(RoomTransition d) => string.Join(",", tokens[d.Id].OrderBy(t => t)) + (arena ? "@" + d.Id : "");
            var areas = doors.GroupBy(Key).ToDictionary(g => g.Key, g => tokens[g.First().Id]);
            var bossId = arena ? Prop(arena, "_bossId").stringValue : null;
            foreach (var a in areas)
            {
                _roomOf[Node(room, a.Key)] = room;
                foreach (var b in areas.Where(b => string.CompareOrdinal(b.Key, a.Key) > 0))
                    _g.AddEdge(Node(room, a.Key), Node(room, b.Key), true, Needs(a.Value, b.Value).Concat(arena ? new[] { "boss:" + bossId } : new string[0]).ToArray());
            }
            foreach (var d in doors)
            {
                doorNode[(room, d.Id)] = Node(room, Key(d));
                links.Add((room, d.Id, d.TargetRoom, d.TargetDoor));
            }

            // Items belong to the area of the door(s) their cell reaches through water (rock, mats, and F/X/L/G blockers are walls);
            // with several, the door with the fewest guards. Cells come from the RoomDef grid, in the order of its Cradles/Shrines lists.
            var def = Chapter1Rooms.All.Single(r => r.Scene == room);
            var grid = RoomGrid.Carved(def);
            string Reach((int x, int y) from, string what)
            {
                var seen = new HashSet<(int, int)> { from };
                var queue = new Queue<(int x, int y)>();
                queue.Enqueue(from);
                while (queue.Count > 0)
                {
                    var (x, y) = queue.Dequeue();
                    foreach (var n in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                        if (n.Item1 >= 0 && n.Item2 >= 0 && n.Item1 < def.Width && n.Item2 < def.Height && !seen.Contains(n)
                            && RoomGrid.Solid.IndexOf(grid[def.Height - 1 - n.Item2][n.Item1]) < 0)
                        {
                            seen.Add(n);
                            queue.Enqueue(n);
                        }
                }
                var reached = doors.Where(d =>
                {
                    var o = RoomGrid.Opening(def, def.Doors.Single(x => x.Id == d.Id), 1);
                    return Enumerable.Range(o.X, o.W).Any(x => Enumerable.Range(o.Y, o.H).Any(y => seen.Contains((x, y))));
                }).OrderBy(d => tokens[d.Id].Count).ToList();
                Assert.IsNotEmpty(reached, $"{room}: {what} at {from} reaches no door");
                return Node(room, Key(reached[0]));
            }
            foreach (var c in All<GeneCradle>())
            {
                var node = Reach(RoomGrid.Cells(grid, 'C')[def.Cradles.IndexOf(c.Id)], "cradle " + c.Id);
                _cradles.Add((c.Id, node));
                _g.AddCradle(node);
            }
            var plateAreas = RoomGrid.Cells(grid, 'P').Select(p => Reach(p, "light plate")).Distinct().ToArray();
            if (plateAreas.Length > 0) _g.AddEvent("light:" + room, plateAreas, "light:" + room);
            foreach (var s in All<AbilityShrine>())
            {
                var id = ((AbilityData)Prop(s, "_ability").objectReferenceValue).Id;
                var i = def.Shrines.FindIndex(n => n.Replace("_", "").Equals(id.Replace("_", ""), System.StringComparison.OrdinalIgnoreCase));
                _g.AddEvent($"shrine:{room}:{id}", new[] { Reach(RoomGrid.Cells(grid, 'S')[i], "shrine " + id) }, "ab:" + id);
            }
            if (!arena) return;
            var reward = (AbilityData)Prop(arena, "_reward").objectReferenceValue;
            var gatesProp = Prop(arena, "_gates");
            var bossesProp = Prop(arena, "_bosses");
            _arenas.Add((room, bossId, gatesProp.arraySize > 0 && Enumerable.Range(0, gatesProp.arraySize).All(i => gatesProp.GetArrayElementAtIndex(i).objectReferenceValue),
                bossesProp.arraySize > 0 && Enumerable.Range(0, bossesProp.arraySize).All(i => bossesProp.GetArrayElementAtIndex(i).objectReferenceValue)));
            var name = "arena:" + bossId;
            // The fight starts only from a door the player can walk in through: a guarded door (shortcut blocker) is a pocket outside the arena.
            _g.AddEvent(name, areas.Where(a => a.Value.Count == 0).Select(a => Node(room, a.Key)), reward ? new[] { "boss:" + bossId, "ab:" + reward.Id } : new[] { "boss:" + bossId });
            if (Prop(arena, "_endsChapter").boolValue) _endEvent = name;
        }

        [Test]
        public void EveryRoomAndDoorArea_IsReachable_FromCradleC1()
        {
            var r = _g.Solve();
            var missing = _roomOf.Keys.Where(n => !r.Reached.Contains(n)).ToList();
            CollectionAssert.IsEmpty(missing, "unreachable room areas (room[guards]): " + string.Join(", ", missing));
            CollectionAssert.IsEmpty(_rooms.Where(room => !r.Reached.Any(n => _roomOf[n] == room)), "unreachable rooms");
            Assert.GreaterOrEqual(_rooms.Count, 26, "scenes found in " + Folder);
        }

        [Test]
        public void EveryGeneCradle_C1ToC9_IsReachable()
        {
            var r = _g.Solve();
            CollectionAssert.AreEquivalent(Enumerable.Range(1, 9).Select(i => "C" + i), _cradles.Select(c => c.id), "cradles present in the room scenes");
            var missing = _cradles.Where(c => !r.Reached.Contains(c.node)).Select(c => $"{c.id} at {c.node}").ToList();
            CollectionAssert.IsEmpty(missing, "unreachable cradles: " + string.Join(", ", missing));
        }

        [Test]
        public void AnomalocarisArena_IsReachable_SoTheChapterCanEnd()
        {
            Assert.IsNotNull(_endEvent, "no BossArena with _endsChapter in the room scenes");
            CollectionAssert.Contains(_g.Solve().Performed, _endEvent);
        }

        // A softlock needs a way in with no way back. Rooms are connected only by RoomTransition pairs, so this checks what makes one structurally
        // impossible: (a) every door link is mutual and arrives inside the target room; (b) the only one-way mechanism that keeps state, LightDoor,
        // saves its id (so it stays open when you come back) and ids are unique; (c) every other one-way mechanism is listed here and safe:
        //   CollapsingMat: the water has no gravity (D07), so a collapsed mat drops nobody; the room reload restores it.
        //   Mudslide: its wall is a trigger front that hurts and pushes but never blocks, and it ends at _endX.
        //   WaterCurrent: only holds you against its direction; a dash ignores it (IsDashing), so it is passable both ways once the room's
        //   MyomereDash gate is passed; we require such a gate in every room with a current.
        [Test]
        public void NoOneWayTraps_DoorsAreMutual_LightDoorsSave_OtherOneWayMechanismsAreKnownSafe()
        {
            foreach (var l in _links)
            {
                Assert.Contains((l.toRoom, l.toDoor, l.room, l.door), _links, $"{l.room}/{l.door} -> {l.toRoom}/{l.toDoor} has no way back");
                Assert.IsTrue(_spawnInside[(l.toRoom, l.toDoor)], $"{l.room}/{l.door}: arrival point at {l.toRoom}/{l.toDoor} is outside the room");
            }
            CollectionAssert.IsNotEmpty(_lightDoors, "no LightDoor in the scenes");
            foreach (var l in _lightDoors) Assert.IsFalse(string.IsNullOrEmpty(l.id), $"{l.room}: LightDoor has no _id, so it would not be saved");
            CollectionAssert.AllItemsAreUnique(_lightDoors.Select(l => l.id), "LightDoor ids");

            var known = new[] { "CollapsingMat", "Mudslide", "WaterCurrent", "LightDoor", "LightPlate", "AbilityGate", "AbilityShrine", "BackgroundPass", "BossArena",
                "DarkZone", "DnaCache", "GeneCradle", "GeneShell", "HypoxicZone", "MicrobialMat", "ParallaxLayer", "GlowPulse", "RaySway", "Room", "RoomTransition", "ShortcutDoor", "ToxicZone" };
            CollectionAssert.IsSubsetOf(_worldTypes, known, "a new World component is in the room scenes: decide whether it can trap the player and add it to this test");
            foreach (var room in _currentRooms)
                Assert.IsTrue(_gates.Any(g => g.room == room && g.ability == "myomere_dash"), $"{room}: WaterCurrent without a MyomereDash gate");
        }

        [Test]
        public void BossArenas_HaveGatesAndBosses_AndEveryShortcutNamesAnExistingBoss()
        {
            // BossArena.OnDied opens the gates again (SetGates(false)) on every win; here we check the scene wiring that makes that true.
            foreach (var a in _arenas)
            {
                Assert.IsTrue(a.gatesOk, $"{a.room}: arena '{a.boss}' has a missing or empty _gates list");
                Assert.IsTrue(a.bossesOk, $"{a.room}: arena '{a.boss}' has a missing or empty _bosses list");
            }
            CollectionAssert.AllItemsAreUnique(_arenas.Select(a => a.boss), "boss ids");
            foreach (var s in _shortcuts) CollectionAssert.Contains(_arenas.Select(a => a.boss), s.boss, $"{s.room}: ShortcutDoor waits for unknown boss '{s.boss}'");
        }

        [Test]
        public void EveryAbilityGate_HasItsAbilityObtainableBeforeTheGate()
        {
            Assert.IsNotEmpty(_gates);
            foreach (var gate in _gates.Distinct())
            {
                // Without ever receiving the ability, some event must still hand it out: its source is not behind the gate.
                var r = _g.Solve(dropped: new[] { "ab:" + gate.ability });
                var sources = _g.Events.Where(e => e.Grants.Contains("ab:" + gate.ability)).Select(e => e.Name).ToList();
                Assert.IsNotEmpty(sources, $"{gate.room}: gate for '{gate.ability}' but nothing grants it");
                Assert.IsTrue(sources.Any(r.Performed.Contains), $"{gate.room}: gate for '{gate.ability}' sits before its own source ({string.Join(", ", sources)})");
            }
        }

        [Test]
        public void KeyAbilities_ComeInLddOrder_DashCompoundEyeBurrowExtendedGills()
        {
            var final = _g.Solve().Have;
            foreach (var id in KeyOrder) CollectionAssert.Contains(final, "ab:" + id, "ability never obtainable");
            for (var k = 1; k < KeyOrder.Length; k++)
            {
                var earlier = _g.Events.Where(e => e.Grants.Contains("ab:" + KeyOrder[k - 1])).Select(e => e.Name).ToList();
                var r = _g.Solve(blocked: earlier);
                CollectionAssert.DoesNotContain(r.Have, "ab:" + KeyOrder[k], $"'{KeyOrder[k]}' can be obtained without first doing {string.Join("/", earlier)} ('{KeyOrder[k - 1]}')");
            }
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gene.Combat;
using Gene.Core;
using Gene.Evolution;
using Gene.Player;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 6: walks every door of the built chapter 1 rooms the way RoomTransition does and checks the arrival is sane.
    // One test per region so a failure names the region. Abilities are all unlocked and the player is invulnerable (Health.GrantInvulnerability).
    public class Chapter1RunThroughPlayTests
    {
        private static readonly string[] Abilities = { "myomere_dash", "compound_eye", "burrow", "extended_gills" };

        private RoomService _rooms;
        private GameSession _session;
        private PlayerController _player;
        private Rigidbody2D _body;
        private string _dir;
        private string _entered;

        [UnitySetUp]
        public IEnumerator StartChapter()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            _rooms = Services.Get<RoomService>();
#if UNITY_EDITOR
            _rooms.Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Data/World/Map_Ch1.asset");
#endif
            Assert.IsNotNull(_rooms.Map, "Map_Ch1 missing");
            _session = Services.Get<GameSession>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneRunThrough_" + System.Guid.NewGuid().ToString("N"));
            _session.SaveDirectory = _dir;
            _player = Object.FindAnyObjectByType<PlayerController>();
            _body = _player.GetComponent<Rigidbody2D>();
            Services.Get<EventBus>().Subscribe<RoomEntered>(e => _entered = e.RoomId);
            yield return _session.StartNew(0, "Room_V1_01", "C1");
            foreach (var id in Abilities) Services.Get<EvolutionService>().UnlockAbility(id);
            Invulnerable();
        }

        [TearDown]
        public void DeleteSaves()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        // RestAt (cradle) re-inits Health, so this runs again after every cradle visit.
        private void Invulnerable() => _player.GetComponent<Health>().GrantInvulnerability(3600f);

        private bool OverlapsSolid()
        {
            var filter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = LayerMask.GetMask("Default") };
            var hits = new List<Collider2D>();
            foreach (var c in _player.GetComponentsInChildren<Collider2D>().Where(c => !c.isTrigger && c.attachedRigidbody == _body))
            {
                hits.Clear();
                Physics2D.OverlapBox(c.bounds.center, c.bounds.size - new Vector3(0.1f, 0.1f, 0f), 0f, filter, hits);
                if (hits.Any(h => h.attachedRigidbody != _body)) return true;
            }
            return InsideRockCell();
        }

        // The tilemap composite uses Outlines geometry, so a body dropped fully inside rock overlaps no edge: look at the cells instead.
        private bool InsideRockCell()
        {
            var maps = _rooms.Current.gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Tilemap>())
                .Where(m => m.name == "Terrain" || m.name == "Mat").ToList(); // names from RoomBuilder.Layer
            foreach (var c in _player.GetComponentsInChildren<Collider2D>().Where(c => !c.isTrigger && c.attachedRigidbody == _body))
            {
                var b = c.bounds;
                var points = new[] { b.center, new Vector3(b.min.x, b.min.y), new Vector3(b.min.x, b.max.y), new Vector3(b.max.x, b.min.y), new Vector3(b.max.x, b.max.y) };
                if (maps.Any(m => points.Any(p => m.HasTile(m.WorldToCell(p))))) return true;
            }
            return false;
        }

        private IEnumerator RunRegion(string region, int expectedCradles)
        {
            var testedCradles = new HashSet<string>();
            foreach (var room in _rooms.Map.Rooms.Where(r => r.Region == region).ToList())
            foreach (var door in room.Doors)
            {
                var where = $"{room.Id}/{door.Id} -> {door.TargetRoom}/{door.TargetDoor}";
                _entered = null;
                Invulnerable();
                yield return _rooms.Enter(door.TargetRoom, door.TargetDoor);
                Physics2D.SyncTransforms();

                Assert.AreEqual(door.TargetRoom, _rooms.Current.Id, where + ": room loaded");
                Assert.AreEqual(door.TargetRoom, _entered, where + ": RoomEntered raised");
                var spawn = _rooms.Current.FindAll<RoomTransition>().Single(d => d.Id == door.TargetDoor).SpawnPoint;
                Assert.Less(Vector2.Distance(spawn, _body.position), 0.01f, where + ": player at the arrival point");
                var bounds = _rooms.Current.Bounds.bounds;
                Assert.IsTrue(bounds.Contains(new Vector3(_body.position.x, _body.position.y, bounds.center.z)), where + ": inside the room bounds");
                Assert.IsFalse(OverlapsSolid(), where + ": arrival point overlaps solid geometry");

                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                Assert.AreEqual(door.TargetRoom, _rooms.Current.Id, where + ": arriving does not bounce back through the door");

                foreach (var cradle in _rooms.Current.FindAll<GeneCradle>().Where(c => _rooms.Current.Region == region && testedCradles.Add(c.Id)).ToList())
                {
                    _body.position = cradle.transform.position;
                    Physics2D.SyncTransforms();
                    yield return new WaitForFixedUpdate();
                    yield return new WaitForFixedUpdate();
                    Assert.AreEqual(_rooms.Current.Id, _session.Data.CradleRoom, $"cradle {cradle.Id}: RestAt saved the room");
                    Assert.AreEqual(cradle.Id, _session.Data.CradleId, $"cradle {cradle.Id}: RestAt saved the id");
                    Invulnerable();
                }
            }
            Assert.AreEqual(expectedCradles, testedCradles.Count, $"{region}: cradles found while walking (" + string.Join(",", testedCradles) + ")");
        }

        // Cradle counts per region are the chapter's design (LDD_Ch1: C1-C2, C3-C5, C6-C7, C8, C9).
        [UnityTest, Timeout(120000)] public IEnumerator V1_EveryDoorArrivesSafely_AndCradlesSave() => RunRegion("v1", 2);
        [UnityTest, Timeout(120000)] public IEnumerator V2_EveryDoorArrivesSafely_AndCradlesSave() => RunRegion("v2", 3);
        [UnityTest, Timeout(120000)] public IEnumerator V3_EveryDoorArrivesSafely_AndCradlesSave() => RunRegion("v3", 2);
        [UnityTest, Timeout(120000)] public IEnumerator V4_EveryDoorArrivesSafely_AndCradlesSave() => RunRegion("v4", 1);
        [UnityTest, Timeout(120000)] public IEnumerator V5_EveryDoorArrivesSafely_AndCradlesSave() => RunRegion("v5", 1);
    }
}

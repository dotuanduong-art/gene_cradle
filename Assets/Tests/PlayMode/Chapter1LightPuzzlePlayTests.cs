using System.Collections;
using System.IO;
using System.Linq;
using Gene.Combat;
using Gene.Core;
using Gene.Enemies;
using Gene.Player;
using Gene.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // The real Room_V4_03 (Chapter1Rooms_V4.cs): the Ctenophore (cell 5,12) is led to the plate pit (x 12..16, y 1..2; world = grid cell, y up)
    // by moving the player along a fixed route; the jelly drifts after the player and stops 1.5 tiles away (speed 1 unit/s, lure radius 5).
    public class Chapter1LightPuzzlePlayTests
    {
        // Each leg is at most 3 tiles, so the jelly (1.5 behind the previous stop) stays inside the 5-tile lure radius.
        // The last two legs end low in the pit: the jelly stops about (15.3, 3.0), inside the pit-wide plate trigger.
        private static readonly Vector2[] Route =
        {
            new(10.5f, 15.5f), new(12.0f, 13.0f), new(13.0f, 10.2f), new(13.8f, 7.3f), new(14.2f, 4.4f), new(15.5f, 2.5f), new(15.9f, 1.6f),
        };

        private RoomService _rooms;
        private Rigidbody2D _body;
        private Health _health;
        private string _dir;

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
            var session = Services.Get<GameSession>();
            _dir = Path.Combine(Path.GetTempPath(), "GeneLightPuzzle_" + System.Guid.NewGuid().ToString("N"));
            session.SaveDirectory = _dir;
            var player = Object.FindAnyObjectByType<PlayerController>();
            _body = player.GetComponent<Rigidbody2D>();
            _health = player.GetComponent<Health>();
            yield return session.StartNew(0, "Room_V1_01", "C1");
            _health.GrantInvulnerability(3600f);
        }

        [TearDown]
        public void DeleteSaves()
        {
            if (Directory.Exists(_dir)) Directory.Delete(_dir, true);
        }

        [UnityTest, Timeout(180000)]
        public IEnumerator V4_03_LeadingTheJellyAlongTheRoute_LightsThePlate_AndOpensTheDoor()
        {
            yield return _rooms.Enter("Room_V4_03", "W1");
            var room = _rooms.Current;
            var jelly = room.FindAll<Enemy>().Single(e => e.Data.Id == "ctenophore");
            var door = room.FindAll<LightDoor>().Single();
            var plate = room.FindAll<LightPlate>().Single();
            var jellyBody = jelly.GetComponent<Rigidbody2D>();
            Assert.IsTrue(door.gameObject.activeSelf, "the door starts closed");

            var path = new[] { jellyBody.position + new Vector2(3f, 0f) }.Concat(Route).ToArray();
            for (var leg = 0; leg < path.Length; leg++)
            {
                // Hold the player at the waypoint until the jelly has come to rest (it stops by itself 1.5 tiles away).
                for (var step = 0; step < 900 && (step < 5 || jellyBody.linearVelocity.sqrMagnitude > 1e-4f); step++)
                {
                    _body.position = path[leg];
                    _body.linearVelocity = Vector2.zero;
                    _health.GrantInvulnerability(3600f);
                    yield return new WaitForFixedUpdate();
                }
                Assert.IsTrue(jelly.gameObject.activeSelf, $"leg {leg}: the jelly is still alive");
                Assert.Less(Vector2.Distance(jellyBody.position, path[leg]), 2f, $"leg {leg} {path[leg]}: the jelly followed (it is at {jellyBody.position})");
            }
            for (var step = 0; step < 250 && door.gameObject.activeSelf; step++)
            {
                _body.position = path[^1];
                _body.linearVelocity = Vector2.zero;
                yield return new WaitForFixedUpdate();
            }
            Assert.IsTrue(plate.IsLit, $"plate lit (jelly at {jellyBody.position})");
            Assert.IsFalse(door.gameObject.activeSelf, "the light door opened");
        }
    }
}

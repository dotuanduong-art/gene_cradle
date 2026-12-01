using System.Collections;
using System.Linq;
using Gene.Core;
using Gene.Player;
using Gene.World;
using NUnit.Framework;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Gene.Tests.PlayMode
{
    // Phase 1 task 2: rooms load additively one at a time; doors move the player and the camera bounds.
    public class RoomPlayTests
    {
        private RoomService _rooms;
        private PlayerController _player;
        private string _entered;

        [UnitySetUp]
        public IEnumerator LoadBoot()
        {
            Services.Clear();
            SceneManager.LoadScene("Boot");
            yield return null;
            _rooms = Services.Get<RoomService>();
#if UNITY_EDITOR
            _rooms.Map = UnityEditor.AssetDatabase.LoadAssetAtPath<MapData>("Assets/_Project/Scenes/Dev/Rooms/Map_Test.asset");
#endif
            _player = Object.FindAnyObjectByType<PlayerController>();
            Services.Get<EventBus>().Subscribe<RoomEntered>(e => _entered = e.RoomId);
        }

        private static RoomTransition Door(string room, string id) =>
            SceneManager.GetSceneByName(room).GetRootGameObjects()
                .SelectMany(g => g.GetComponentsInChildren<RoomTransition>()).Single(d => d.Id == id);

        [UnityTest]
        public IEnumerator EnterAt_LoadsRoom_PlacesPlayer_BoundsCamera()
        {
            yield return _rooms.EnterAt("Room_Test_01", new Vector2(2f, 3f));

            Assert.AreEqual("Room_Test_01", _rooms.Current.Id);
            Assert.AreEqual("Room_Test_01", _entered);
            Assert.AreEqual(new Vector2(2f, 3f), (Vector2)_player.transform.position);
            Assert.AreSame(_rooms.Current.Bounds, Object.FindAnyObjectByType<CinemachineConfiner2D>().BoundingShape2D);
        }

        [UnityTest]
        public IEnumerator TouchingDoor_MovesToTargetDoor_UnloadsPreviousRoom()
        {
            yield return _rooms.EnterAt("Room_Test_01", Vector2.zero);
            var body = _player.GetComponent<Rigidbody2D>();
            body.position = Door("Room_Test_01", "E").transform.position;

            var start = Time.time;
            while (_rooms.Current.Id != "Room_Test_02" || _rooms.IsLoading)
            {
                Assert.Less(Time.time - start, 5f, "door never led to Room_Test_02");
                yield return null;
            }

            Assert.IsFalse(SceneManager.GetSceneByName("Room_Test_01").isLoaded, "previous room unloaded");
            Assert.AreEqual("Room_Test_02", _entered);
            Assert.AreEqual(Door("Room_Test_02", "W").SpawnPoint, body.position);
            yield return new WaitForSeconds(0.3f);
            Assert.AreEqual("Room_Test_02", _rooms.Current.Id, "arriving does not bounce back through the door");
        }
    }
}

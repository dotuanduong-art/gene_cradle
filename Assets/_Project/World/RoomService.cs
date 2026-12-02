using System;
using System.Collections;
using System.Linq;
using Gene.Core;
using Gene.Player;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gene.World
{
    public readonly struct RoomEntered
    {
        public readonly string RoomId;
        public readonly string Region;

        public RoomEntered(string roomId, string region)
        {
            RoomId = roomId;
            Region = region;
        }
    }

    /// <summary>
    /// Lives in Boot. Loads one room scene at a time additively (TDD §7), places the player, bounds the camera,
    /// then unloads the previous room and raises RoomEntered.
    /// </summary>
    public sealed class RoomService : MonoBehaviour
    {
        [SerializeField] private MapData _map;
        [SerializeField] private PlayerController _player;
        [SerializeField] private CinemachineCamera _camera;
        [SerializeField] private CinemachineConfiner2D _confiner;

        public Room Current { get; private set; }
        public bool IsLoading { get; private set; }
        public MapData Map { get => _map; set => _map = value; }

        private void Awake() => Services.Register(this);

        /// <summary>Arrive through a door of the target room.</summary>
        public Coroutine Enter(string roomId, string doorId) =>
            StartCoroutine(Load(roomId, room => FindDoor(room, doorId).SpawnPoint, false));

        /// <summary>Arrive at a position in the target room.</summary>
        public Coroutine EnterAt(string roomId, Vector2 position) => StartCoroutine(Load(roomId, _ => position, false));

        /// <summary>Arrive where <paramref name="arrival"/> says once the room is loaded; reload resets the room even if it is the current one (respawn).</summary>
        public Coroutine Enter(string roomId, Func<Room, Vector2> arrival, bool reload) => StartCoroutine(Load(roomId, arrival, reload));

        /// <summary>Unloads the current room and parks the player (back to the title).</summary>
        public Coroutine Leave() => StartCoroutine(Unload());

        private IEnumerator Unload()
        {
            IsLoading = true;
            _player.GetComponent<Rigidbody2D>().simulated = false;
            if (Current)
            {
                var scene = Current.gameObject.scene;
                Current = null;
                SceneManager.SetActiveScene(gameObject.scene); // a scene cannot be unloaded while it is the active one
                yield return SceneManager.UnloadSceneAsync(scene);
            }
            IsLoading = false;
        }

        private static RoomTransition FindDoor(Room room, string doorId) =>
            room.FindAll<RoomTransition>().FirstOrDefault(d => d.Id == doorId) ?? throw new InvalidOperationException($"{room.Id}: no door '{doorId}'.");

        private IEnumerator Load(string roomId, Func<Room, Vector2> arrival, bool reload)
        {
            IsLoading = true;
            var previous = Current ? Current.gameObject.scene : default;
            var body = _player.GetComponent<Rigidbody2D>();
            // Rooms share one coordinate space: never let the player touch two rooms' geometry at once.
            body.simulated = false;
            if (reload && previous.IsValid() && previous.name == roomId)
            {
                yield return SceneManager.UnloadSceneAsync(previous);
                previous = default;
            }
            if (!previous.IsValid() || previous.name != roomId)
            {
                if (previous.IsValid())
                    foreach (var root in previous.GetRootGameObjects()) root.SetActive(false);
                yield return LoadScene(_map.Find(roomId).ScenePath);
            }

            var scene = SceneManager.GetSceneByName(roomId);
            Current = scene.GetRootGameObjects().Select(g => g.GetComponentInChildren<Room>(true)).First(r => r);

            var from = (Vector2)_player.transform.position;
            var to = arrival(Current);
            body.position = to;
            _player.transform.position = to;
            Physics2D.SyncTransforms();
            body.simulated = true;

            _confiner.BoundingShape2D = Current.Bounds;
            _confiner.InvalidateBoundingShapeCache();
            _camera.OnTargetObjectWarped(_player.transform, to - from);
            SceneManager.SetActiveScene(scene);

            if (previous.IsValid() && previous != scene) yield return SceneManager.UnloadSceneAsync(previous);
            IsLoading = false;
            Services.Get<EventBus>().Raise(new RoomEntered(Current.Id, Current.Region));
        }

        private static AsyncOperation LoadScene(string path)
        {
#if UNITY_EDITOR
            // In the Editor any scene loads by path; builds need the room scenes in Build Settings.
            return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(path, new LoadSceneParameters(LoadSceneMode.Additive));
#else
            return SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);
#endif
        }
    }
}

using System.Collections.Generic;
using System.IO;
using System.Linq;
using Gene.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>Scans the room scenes of a chapter folder and writes MapData (TDD §7). The game never opens scenes to draw the map.</summary>
    public static class MapDataBuilder
    {
        public const string Chapter1Scenes = "Assets/_Project/Scenes/Chapter1";
        public const string Chapter1Map = "Assets/_Project/Data/World/Map_Ch1.asset";

        [MenuItem("Gene/Build Map Data")]
        public static void BuildFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var map = Build(Chapter1Scenes, Chapter1Map);
            Debug.Log($"MapData: {map.Rooms.Count} rooms written to {Chapter1Map}.");
        }

        /// <summary>Opens each Room_*.unity under <paramref name="sceneFolder"/> additively, reads it, closes it again.</summary>
        public static MapData Build(string sceneFolder, string assetPath)
        {
            var rooms = new List<RoomInfo>();
            var paths = AssetDatabase.FindAssets("t:Scene", new[] { sceneFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => Path.GetFileName(p).StartsWith("Room_"))
                .OrderBy(p => p);
            foreach (var path in paths)
            {
                var open = EditorSceneManager.GetSceneByPath(path);
                var scene = open.isLoaded ? open : EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                try { rooms.Add(Read(scene, path)); }
                finally { if (!open.isLoaded) EditorSceneManager.CloseScene(scene, true); }
            }

            var map = AssetDatabase.LoadAssetAtPath<MapData>(assetPath);
            if (!map)
            {
                map = ScriptableObject.CreateInstance<MapData>();
                AssetDatabase.CreateAsset(map, assetPath);
            }
            map.Set(rooms);
            EditorUtility.SetDirty(map);
            AssetDatabase.SaveAssets();
            return map;
        }

        private static RoomInfo Read(UnityEngine.SceneManagement.Scene scene, string path)
        {
            T[] All<T>() where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();

            var room = All<Room>().Single();
            var gates = All<AbilityGate>();
            var size = Vector2.Scale(room.Bounds.size, room.transform.lossyScale);
            return new RoomInfo
            {
                Id = scene.name,
                Region = room.Region,
                ScenePath = path,
                MapRect = new Rect(room.MapPosition, size),
                Doors = All<RoomTransition>().Select(d => new DoorInfo
                {
                    Id = d.Id,
                    TargetRoom = d.TargetRoom,
                    TargetDoor = d.TargetDoor,
                    Requires = gates.Where(g => g.Guards(d.gameObject)).Select(g => g.Required.Id).Distinct().ToList(),
                }).ToList(),
            };
        }
    }
}

using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>Menu entry that (re)builds every Chapter 1 graybox room scene from the RoomDefs, then rewrites the chapter MapData.</summary>
    public static class GrayboxBuilder
    {
        [MenuItem("Gene/Build Chapter 1 Graybox")]
        public static void Build()
        {
            var rooms = Chapter1Rooms.All;
            var errors = rooms.SelectMany(r => RoomGrid.Validate(r, rooms)).ToList();
            if (errors.Count > 0)
            {
                Debug.LogError($"Graybox not built, {errors.Count} data errors:\n" + string.Join("\n", errors));
                return;
            }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (!AssetDatabase.IsValidFolder(MapDataBuilder.Chapter1Scenes)) AssetDatabase.CreateFolder("Assets/_Project/Scenes", "Chapter1");
            foreach (var room in rooms) RoomBuilder.Build(room, MapDataBuilder.Chapter1Scenes);
            AssetDatabase.Refresh();

            var map = MapDataBuilder.Build(MapDataBuilder.Chapter1Scenes, MapDataBuilder.Chapter1Map);
            var broken = map.BrokenDoors().ToList();
            Debug.Log($"Graybox: {rooms.Count} rooms built, MapData has {map.Rooms.Count}. Broken doors: {broken.Count}.\n{string.Join("\n", broken)}");
        }
    }
}

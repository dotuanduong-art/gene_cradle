using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Gene.Editor
{
    /// <summary>State of the room being built plus the object-creation helpers the builders share.</summary>
    internal sealed class RoomBuild
    {
        public readonly RoomDef Def;
        public readonly char[][] Grid;
        public readonly Scene Scene;
        public readonly Color Rock, Mat;
        /// <summary>Door ids and cache ids to the objects an AbilityGate can guard.</summary>
        public readonly Dictionary<string, GameObject> Refs = new();
        /// <summary>Parent of the F blocks (the AbilityGate blocker), the G blocks (BossArena gates) and the background-pass trigger, set by RoomZones.</summary>
        public GameObject FakeWalls, Pass;
        public readonly List<GameObject> ArenaGates = new();
        private readonly Dictionary<string, Transform> _groups = new();

        public RoomBuild(RoomDef def, Scene scene, Color rock, Color mat)
        {
            Def = def;
            Grid = RoomGrid.Carved(def);
            Scene = scene;
            Rock = rock;
            Mat = mat;
        }

        public static Vector3 Center(GridRect r) => new(r.X + r.W / 2f, r.Y + r.H / 2f, 0f);

        public Transform Group(string name)
        {
            if (!_groups.TryGetValue(name, out var t)) _groups[name] = t = new GameObject(name).transform;
            return t;
        }

        public GameObject Empty(string name, string group, Vector3 position)
        {
            var go = new GameObject(name);
            go.transform.SetParent(Group(group), false);
            go.transform.position = position;
            return go;
        }

        public GameObject Instance(GameObject prefab, string group, Vector3 position)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, Scene);
            go.transform.SetParent(Group(group), false);
            go.transform.position = position;
            return go;
        }

        /// <summary>Instance of a prefab whose root has a BoxCollider2D, stretched to cover <paramref name="r"/>.</summary>
        public GameObject Stretched(GameObject prefab, string group, GridRect r)
        {
            var go = Instance(prefab, group, Center(r));
            var size = go.GetComponent<BoxCollider2D>().size;
            go.transform.localScale = new Vector3(r.W / size.x, r.H / size.y, 1f);
            return go;
        }

        /// <summary>Tiled placeholder quad covering a rectangle; optional box collider (solid, or trigger).</summary>
        public GameObject Block(string name, string group, GridRect r, Color color, int order, bool collider, bool trigger, float angle = 0f)
        {
            var go = Empty(name, group, Center(r));
            go.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            var size = angle % 180f == 0f ? new Vector2(r.W, r.H) : new Vector2(r.H, r.W);
            var sprite = go.AddComponent<SpriteRenderer>();
            sprite.sprite = GrayboxAssets.TileSprite();
            sprite.drawMode = SpriteDrawMode.Tiled;
            sprite.size = size;
            sprite.color = color;
            sprite.sortingOrder = order;
            if (collider)
            {
                var box = go.AddComponent<BoxCollider2D>();
                box.size = size;
                box.isTrigger = trigger;
            }
            return go;
        }
    }
}

using System.Linq;
using Gene.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using static Gene.Editor.GrayboxAssets;

namespace Gene.Editor
{
    /// <summary>Creates one room scene from a RoomDef: Room bounds, terrain tilemaps, doors, background, then the props and actors.</summary>
    internal static class RoomBuilder
    {
        // Region -> rock tint, mat tint, ambient (spec region table). V4 has no mat; it reuses the V1 mat colour if a room ever draws one.
        private static (string rock, string mat, string ambient) Palette(string region) => region switch
        {
            "v1" => ("#2F9A9A", "#D9B36C", "#6E94BD"), // cool blue ambient: the player glow and the sun rays carry the light (D59)
            "v2" => ("#1D6B7D", "#D9B36C", "#D6F0EC"),
            "v3" => ("#5CC7B8", "#D9B36C", "#F2E6B1"),
            "v4" => ("#12445A", "#D9B36C", "#9FB8C8"),
            _ => ("#2A3D5C", "#4A3A52", "#6E3B4E"),
        };

        public static void Build(RoomDef def, string folder)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var (rock, mat, ambient) = Palette(def.Region);
            var b = new RoomBuild(def, scene, Hex(rock), Hex(mat));

            var room = new GameObject("Room");
            var bounds = room.AddComponent<BoxCollider2D>();
            bounds.isTrigger = true;
            bounds.offset = new Vector2(def.Width / 2f, def.Height / 2f);
            bounds.size = new Vector2(def.Width, def.Height);
            Set(room.AddComponent<Room>(), ("_region", def.Region), ("_mapPosition", new Vector2(def.MapX, def.MapY)), ("_ambient", Hex(ambient)));

            var background = (GameObject)PrefabUtility.InstantiatePrefab(BackgroundPrefab(def.Region), scene);
            background.transform.position = new Vector3(def.Width / 2f, def.Height / 2f, 0f);

            var grid = new GameObject("Grid");
            grid.AddComponent<Grid>();
            var drawn = def.Region == "v1"; // V1 has the drawn Rule Tiles; the other regions keep the graybox tile until their pass
            Layer(b, grid, "Terrain", '#', drawn ? Color.white : b.Rock, -10, false, drawn ? Load<TileBase>(TilesetBuilder.SandPath) : null);
            Layer(b, grid, "Mat", '~', drawn ? Color.white : b.Mat, -9, true, drawn ? Load<TileBase>(TilesetBuilder.MatPath) : null);
            if (drawn) RoomDecor.V1(b, background);
            Doors(b);
            RoomZones.Build(b);
            RoomActors.Build(b);

            var path = $"{folder}/{def.Scene}.unity";
            if (!EditorSceneManager.SaveScene(scene, path)) throw new System.IO.IOException($"Could not save {path}.");
        }

        // Rock or mat tiles on a Tilemap with a merged collider; the tint is the Tilemap colour so the shared PH_Tile stays white.
        private static void Layer(RoomBuild b, GameObject grid, string name, char c, Color tint, int order, bool diggable, TileBase drawnTile)
        {
            var cells = RoomGrid.Cells(b.Grid, c);
            if (cells.Count == 0) return;
            var go = new GameObject(name);
            go.transform.SetParent(grid.transform, false);
            var map = go.AddComponent<Tilemap>();
            map.color = tint;
            go.AddComponent<TilemapRenderer>().sortingOrder = order;
            var tile = drawnTile ? drawnTile : TileAsset();
            map.SetTiles(cells.Select(p => new Vector3Int(p.x, p.y, 0)).ToArray(), cells.Select(_ => tile).ToArray());
            go.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
            var tiles = go.AddComponent<TilemapCollider2D>();
            go.AddComponent<CompositeCollider2D>();
            tiles.compositeOperation = Collider2D.CompositeOperation.Merge; // Unity 6: replaces usedByComposite
            if (diggable) go.AddComponent<MicrobialMat>();
        }

        private static void Doors(RoomBuild b)
        {
            foreach (var door in b.Def.Doors)
            {
                var trigger = RoomGrid.Opening(b.Def, door, 1);
                var go = b.Empty("Door_" + door.Id, "Doors", RoomBuild.Center(trigger));
                var box = go.AddComponent<BoxCollider2D>();
                box.isTrigger = true;
                box.size = new Vector2(trigger.W, trigger.H);
                var (ix, iy) = RoomGrid.Inward(door.Edge);
                Set(go.AddComponent<RoomTransition>(), ("_id", door.Id), ("_targetRoom", "Room_" + door.TargetRoom), ("_targetDoor", door.TargetDoor), ("_inward", new Vector2(ix, iy)));
                b.Refs[door.Id] = go;
            }
        }
    }
}

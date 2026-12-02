using System;
using System.Linq;
using Gene.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static Gene.Editor.GrayboxAssets;
using Object = UnityEngine.Object;

namespace Gene.Editor
{
    /// <summary>V1 dressing of a room (D59): puts the parallax layers on the floor, hangs the swaying sun rays with their lights, scatters props on the sand.</summary>
    internal static class RoomDecor
    {
        private const string Art = "Assets/_Project/Art/_Placeholder";
        private const string UnlitPath = "Assets/_Project/World/Materials/Sprite_Unlit.mat";
        private const int RayCount = 4;

        // Art direction, not balance. Chance per surface cell, sprite names are PH_Deco_<name>.
        private static readonly (string[] Names, float Chance)[] Props =
        {
            (new[] { "Pebble_0", "Pebble_1", "Pebble_2" }, 0.14f),
            (new[] { "Ripple_0", "Ripple_1" }, 0.10f),
            (new[] { "Rock_0", "Rock_1" }, 0.03f),
            (new[] { "Burrow" }, 0.03f),
            (new[] { "Shell_0" }, 0.03f),
            (new[] { "Sponge_0", "Sponge_1", "Sponge_2" }, 0.05f),
        };

        public static void V1(RoomBuild b, GameObject background)
        {
            var def = b.Def;
            PlaceLayers(background.transform, def.Height);
            SunRays(b);
            Fringe(b);
            Scatter(b);
        }

        // Mid, Near and the Foreground spires rest on the floor (a little below it), whatever the room height; Far stays centred.
        private static void PlaceLayers(Transform background, int height)
        {
            foreach (var (name, below) in new[] { ("Mid", 3f), ("Near", 2f), ("Foreground", 3f) }) // the foreground spires stand on the floor too
            {
                var layer = background.Find(name);
                var h = layer.GetComponent<SpriteRenderer>().size.y;
                layer.localPosition = new Vector3(0f, -height / 2f + h / 2f - below, 0f);
            }
        }

        private static void SunRays(RoomBuild b)
        {
            var sprite = Load<Sprite>($"{Art}/PH_Bg_v1_Ray.png");
            var unlit = Unlit();
            var length = sprite.rect.height / 16f;
            var group = b.Group("SunRays");
            for (var i = 0; i < RayCount; i++)
            {
                var pivot = new GameObject($"Ray_{i}");
                pivot.transform.SetParent(group, false);
                pivot.transform.position = new Vector3(b.Def.Width * (0.14f + 0.24f * i), b.Def.Height, 0f);
                Set(pivot.AddComponent<RaySway>(), ("_degrees", 3f + i % 2), ("_period", 9f + 2.5f * i), ("_phase", i * 0.31f));

                var beam = new GameObject("Beam");
                beam.transform.SetParent(pivot.transform, false);
                beam.transform.localPosition = new Vector3(0.7f, -length / 2f, 0f); // the sprite's bright end starts left of its centre
                var sr = beam.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = -350;
                sr.color = new Color(1f, 1f, 1f, 0.5f);
                sr.sharedMaterial = unlit;

                var lightGo = new GameObject("Light");
                lightGo.transform.SetParent(pivot.transform, false);
                lightGo.transform.localRotation = Quaternion.Euler(0f, 0f, 180f + 10f); // a point light's cone looks along +Y; the ray leans 10 degrees right
                var light = lightGo.AddComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.color = new Color32(0xFF, 0xF1, 0xC2, 0xFF);
                light.intensity = 0.7f;
                light.pointLightOuterRadius = length;
                light.pointLightInnerAngle = 8f;
                light.pointLightOuterAngle = 34f;
                light.falloffIntensity = 0.5f;
            }
        }

        // Props on top of the sand: cells that are rock with open water above, away from doors and anything else drawn in the grid.
        private static void Scatter(RoomBuild b)
        {
            var rng = new System.Random(b.Def.Id.GetHashCode());
            var group = b.Group("Decor");
            var grid = b.Grid;
            var h = grid.Length;
            bool Open(int x, int y) => x >= 0 && x < grid[0].Length && y >= 0 && y < h && (grid[h - 1 - y][x] == '.' || grid[h - 1 - y][x] == ' ');
            foreach (var (x, y) in RoomGrid.Cells(grid, '#'))
            {
                if (!Open(x, y + 1) || !Open(x, y + 2) || !Open(x - 1, y + 1) || !Open(x + 1, y + 1)) continue;
                var roll = (float)rng.NextDouble();
                foreach (var (names, chance) in Props)
                {
                    if (roll >= chance) { roll -= chance; continue; }
                    var sprite = Load<Sprite>($"{Art}/PH_Deco_{names[rng.Next(names.Length)]}.png");
                    var go = new GameObject(sprite.name);
                    go.transform.SetParent(group, false);
                    go.transform.position = new Vector3(x + 0.5f + (float)(rng.NextDouble() - 0.5) * 0.5f, y + 1f + sprite.bounds.size.y / 2f - 1f / 16f, 0f);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = sprite;
                    sr.flipX = rng.Next(2) == 0;
                    sr.sortingOrder = -8;
                    break;
                }
            }
        }

        // Visual-only lumps along every exposed rock edge, so the grid's straight lines read as natural rock: stalactites under ceilings, sand mounds on
        // floors, nubs on walls. They overlap the terrain by two pixels and never collide. A used cell blocks its next neighbour so they do not bunch up.
        private static void Fringe(RoomBuild b)
        {
            var rng = new System.Random(b.Def.Id.GetHashCode() ^ 0x5EED);
            var group = b.Group("Fringe");
            var grid = b.Grid;
            var h = grid.Length;
            bool Open(int x, int y) => x >= 0 && x < grid[0].Length && y >= 0 && y < h && (grid[h - 1 - y][x] == '.' || grid[h - 1 - y][x] == ' ');
            var used = new System.Collections.Generic.HashSet<(int, int, int)>();
            const float px = 1f / 16f;

            void Put(string[] names, float x, float y, float chance, int side, int cx, int cy, Func<Sprite, Vector3> anchor, bool flip)
            {
                if (rng.NextDouble() >= chance || used.Contains((cx - 1, cy, side)) || used.Contains((cx, cy - 1, side))) return;
                used.Add((cx, cy, side));
                var sprite = Load<Sprite>($"{Art}/PH_Deco_{names[rng.Next(names.Length)]}.png");
                var go = new GameObject(sprite.name);
                go.transform.SetParent(group, false);
                go.transform.position = new Vector3(x, y, 0f) + anchor(sprite);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.flipX = flip;
                sr.sortingOrder = -9;
            }

            foreach (var (x, y) in RoomGrid.Cells(grid, '#'))
            {
                var jitter = (float)(rng.NextDouble() - 0.5) * 0.4f;
                if (Open(x, y + 1)) Put(new[] { "Mound_0", "Mound_1", "Mound_2" }, x + 0.5f + jitter, y + 1f, 0.22f, 0, x, y, s => new Vector3(0f, s.bounds.size.y / 2f - 2f * px, 0f), rng.Next(2) == 0);
                if (Open(x, y - 1)) Put(new[] { "Stalactite_0", "Stalactite_1", "Stalactite_2" }, x + 0.5f + jitter, y, 0.3f, 1, x, y, s => new Vector3(0f, -s.bounds.size.y / 2f + 2f * px, 0f), rng.Next(2) == 0);
                if (Open(x + 1, y)) Put(new[] { "Nub_0", "Nub_1", "Nub_2" }, x + 1f, y + 0.5f + jitter, 0.18f, 2, x, y, s => new Vector3(s.bounds.size.x / 2f - 2f * px, 0f, 0f), false);
                if (Open(x - 1, y)) Put(new[] { "Nub_0", "Nub_1", "Nub_2" }, x, y + 0.5f + jitter, 0.18f, 3, x, y, s => new Vector3(-s.bounds.size.x / 2f + 2f * px, 0f, 0f), true);
            }
        }

        public static Material Unlit()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(UnlitPath);
            if (m) return m;
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(UnlitPath));
            m = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? throw new InvalidOperationException("Sprite-Unlit-Default shader not found."));
            AssetDatabase.CreateAsset(m, UnlitPath);
            return m;
        }
    }
}

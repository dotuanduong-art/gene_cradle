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
            Scatter(b);
        }

        // Mid and Near rest on the floor (a little below it), whatever the room height; Far and Foreground stay centred.
        private static void PlaceLayers(Transform background, int height)
        {
            foreach (var (name, below) in new[] { ("Mid", 3f), ("Near", 2f) })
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

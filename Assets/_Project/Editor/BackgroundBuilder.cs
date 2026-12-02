using System.IO;
using System.Linq;
using Gene.World;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>
    /// Builds the placeholder backgrounds (Art Bible §3, §5): one PNG per layer and one prefab per region (v1..v5).
    /// Run again to overwrite. Sizes, factors and sort orders are Art Bible geometry, not balance.
    /// </summary>
    public static class BackgroundBuilder
    {
        private const string SpritesDir = "Assets/_Project/Art/_Placeholder";
        private const string PrefabDir = "Assets/_Project/World/Backgrounds";
        // World units: covers any room plus the largest parallax offset (assumption: rooms are smaller than this).
        private static readonly Vector2 TiledSize = new(320f, 200f);

        private static readonly string[] Shallow = { "#0B2A3A", "#12445A", "#1D6B7D", "#2F9A9A", "#5CC7B8", "#A8E6CF", "#D9B36C", "#F2E6B1" };
        private static readonly string[] Hypoxic = { "#05090F", "#0A1622", "#10233A", "#1A2F4A", "#2A3D5C", "#4A3A52", "#6E3B4E", "#9C4A55" };
        private static readonly Color32 ElderJade = new(0x3E, 0xF0, 0xC8, 255);

        // Dark multiplies the palette: V2 dark reef is the darkest, V4 ruins a little darker.
        private static readonly (string Id, string[] Palette, float Dark)[] Regions =
        {
            ("v1", Shallow, 1f), ("v2", Shallow, 0.6f), ("v3", Shallow, 1f), ("v4", Shallow, 0.8f), ("v5", Hypoxic, 1f),
        };

        private static readonly (string Name, int W, int H, float Factor, int Order)[] Layers =
        {
            ("Far", 64, 64, 0.2f, -400), ("Mid", 128, 64, 0.5f, -300), ("Near", 128, 64, 0.8f, -200), ("Foreground", 96, 64, 1.2f, 200),
        };

        [MenuItem("Gene/Build Backgrounds")]
        public static void Build()
        {
            var lit = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material").Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault(m => m);
            if (!lit) Debug.LogWarning("Sprite-Lit-Default material not found: sprites keep the default material.");
            foreach (var region in Regions)
                if (region.Id != "v1") BuildRegion(region.Id, region.Palette, region.Dark, lit); // v1 uses the drawn layers (D59)
            BackgroundV1Builder.Build(lit);
            AssetDatabase.SaveAssets();
            Debug.Log($"Built {Regions.Length} backgrounds under {PrefabDir}.");
        }

        private static void BuildRegion(string id, string[] palette, float dark, Material lit)
        {
            Color32 P(int i)
            {
                ColorUtility.TryParseHtmlString(palette[i], out var c);
                return new Color(c.r * dark, c.g * dark, c.b * dark, 1f);
            }

            var root = new GameObject($"PH_Background_{id}");
            try
            {
                foreach (var layer in Layers)
                {
                    var pixels = new BackgroundPixels(layer.W, layer.H);
                    switch (layer.Name)
                    {
                        case "Far": pixels.Far(P(0), P(1), P(2)); break;
                        case "Mid":
                            pixels.Cliffs(P(1), P(2));
                            if (id == "v4") pixels.Pentagon(layer.W / 2, layer.H / 3, 9, ElderJade);
                            break;
                        case "Near":
                            if (id == "v2") pixels.Mounds(P(2), P(3), 4, 9, 18, true); // archaeocyath cups
                            else if (id == "v3") pixels.Mounds(P(2), P(3), 3, 22, 8, false); // low mounds, open plain
                            else pixels.Mounds(P(2), P(3), 5, 10, 22, false);
                            if (id == "v4") pixels.Pentagon(layer.W / 4, layer.H / 2, 6, ElderJade);
                            break;
                        default: pixels.Weeds(P(0), 5, 40, 3); break;
                    }
                    var path = Write($"{SpritesDir}/PH_Bg_{id}_{layer.Name}.png", layer.W, layer.H, pixels.Pixels);

                    var child = new GameObject(layer.Name);
                    child.transform.SetParent(root.transform, false);
                    var renderer = child.AddComponent<SpriteRenderer>();
                    renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    renderer.drawMode = SpriteDrawMode.Tiled;
                    renderer.size = TiledSize;
                    renderer.sortingOrder = layer.Order;
                    if (lit) renderer.sharedMaterial = lit;
                    var so = new SerializedObject(child.AddComponent<ParallaxLayer>());
                    so.FindProperty("_factor").floatValue = layer.Factor;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                EnemyPrefabBuilder.Save(root, $"{PrefabDir}/PH_Background_{id}.prefab");
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static string Write(string path, int w, int h, Color32[] pixels)
        {
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport); // the Art preset sets PPU 16, Point, uncompressed

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect; // Tiled draw mode needs it
            importer.SetTextureSettings(settings);
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.SaveAndReimport();
            return path;
        }
    }
}

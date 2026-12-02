using System.IO;
using Gene.World;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>
    /// The V1 "Thềm Nông" background (locked sheet 05, D59): Far / Mid / Near / Foreground from the PNGs tools/art/background.py writes.
    /// Each layer tiles sideways only; Far and the two rock layers get a solid block above/below so any room height stays covered.
    /// Placement in the room (Mid and Near sit on the floor, the sun rays hang from the ceiling) is done by RoomBuilder, which knows the room size.
    /// </summary>
    internal static class BackgroundV1Builder
    {
        private const string SpritesDir = "Assets/_Project/Art/_Placeholder";
        public const string PrefabPath = "Assets/_Project/World/Backgrounds/PH_Background_v1.prefab";
        private const float Ppu = 16f, TiledWidth = 320f, Cover = 120f; // world units: covers the widest room plus parallax; solid block depth

        // Art Bible §5 factors and sort orders (same as the other regions).
        private static readonly (string Name, float Factor, int Order, bool FillTop, bool FillBottom)[] Layers =
        {
            ("Far", 0.2f, -400, true, true), ("Mid", 0.5f, -300, false, true), ("Near", 0.8f, -200, false, true), ("Foreground", 1.2f, 200, false, false),
        };

        public static void Build(Material lit)
        {
            var root = new GameObject("PH_Background_v1");
            try
            {
                foreach (var layer in Layers)
                {
                    var path = $"{SpritesDir}/PH_Bg_v1_{layer.Name}.png";
                    PrepareTiling(path);
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path) ?? throw new FileNotFoundException(path);
                    var height = sprite.rect.height / Ppu;

                    var go = new GameObject(layer.Name);
                    go.transform.SetParent(root.transform, false);
                    Tiled(go, sprite, new Vector2(TiledWidth, height), layer.Order, lit);
                    var so = new SerializedObject(go.AddComponent<ParallaxLayer>());
                    so.FindProperty("_factor").floatValue = layer.Factor;
                    so.ApplyModifiedPropertiesWithoutUndo();

                    // The block continues the layer's own edge colour past the image, so there is no visible seam.
                    var top = EdgeColour(path, true);
                    var bottom = EdgeColour(path, false);
                    if (layer.FillTop) Fill(go.transform, "Above", top, height / 2f + Cover / 2f, layer.Order, lit);
                    if (layer.FillBottom) Fill(go.transform, "Below", bottom, -height / 2f - Cover / 2f, layer.Order, lit);
                }

                EnemyPrefabBuilder.Save(root, PrefabPath);
            }
            finally { Object.DestroyImmediate(root); }
        }

        // Tiled draw mode needs a Full Rect mesh and Repeat wrap.
        private static void PrepareTiling(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (settings.spriteMeshType == SpriteMeshType.FullRect && importer.wrapMode == TextureWrapMode.Repeat) return;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.wrapMode = TextureWrapMode.Repeat;
            importer.SaveAndReimport();
        }

        private static void Tiled(GameObject go, Sprite sprite, Vector2 size, int order, Material lit)
        {
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingOrder = order;
            if (lit) sr.sharedMaterial = lit;
        }

        private static void Fill(Transform parent, string name, Color colour, float y, int order, Material lit)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = new Vector3(0f, y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GrayboxAssets.TileSprite(); // one flat-colour unit square, stretched (tiling it 38,400 times is too many vertices)
            go.transform.localScale = new Vector3(TiledWidth, Cover, 1f);
            sr.color = colour;
            sr.sortingOrder = order;
            if (lit) sr.sharedMaterial = lit;
        }

        // Average colour of the opaque pixels of the top or bottom row; reads the PNG file, so the texture need not be readable.
        private static Color EdgeColour(string path, bool top)
        {
            var tex = new Texture2D(2, 2);
            tex.LoadImage(File.ReadAllBytes(path));
            var row = top ? tex.height - 1 : 0;
            Color sum = default;
            var n = 0;
            for (var x = 0; x < tex.width; x++)
            {
                var c = tex.GetPixel(x, row);
                if (c.a < 0.5f) continue;
                sum += c;
                n++;
            }

            Object.DestroyImmediate(tex);
            if (n == 0) return top ? Color.clear : new Color(0.043f, 0.165f, 0.227f, 1f); // transparent edge: the dark water colour
            return sum / n;
        }
    }
}

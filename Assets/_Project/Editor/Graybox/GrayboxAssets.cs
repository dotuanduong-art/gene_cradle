using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

namespace Gene.Editor
{
    /// <summary>Asset lookups and small helpers shared by the graybox builder.</summary>
    internal static class GrayboxAssets
    {
        private const string Root = "Assets/_Project";

        public static readonly Color Interactable = new Color32(0x8F, 0xE3, 0xFF, 0xFF);
        public static readonly Color Jade = new Color32(0x3E, 0xF0, 0xC8, 0xFF);

        public static T Load<T>(string path) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new FileNotFoundException($"{path} is missing.");

        public static GameObject Prefab(string path) => Load<GameObject>($"{Root}/{path}");
        public static GameObject WorldPrefab(string name) => Prefab($"World/Prefabs/{name}.prefab");
        public static GameObject SpeciesPrefab(string name) => Prefab($"Enemies/Species/{name}/{name}.prefab");
        public static GameObject BossPrefab(string name) => Prefab($"Enemies/Bosses/{name}/{name}.prefab");
        public static GameObject BackgroundPrefab(string region) => Prefab($"World/Backgrounds/PH_Background_{region}.prefab");
        public static Object AbilityAsset(string name) => Load<Object>($"{Root}/Data/Abilities/Ability_{name}.asset");
        public static Object WorldRulesAsset() => Load<Object>($"{Root}/Data/World/WorldRules.asset");
        public static Sprite Placeholder(string file) => Load<Sprite>($"{Root}/Art/_Placeholder/{file}.png");
        public static TileBase TileAsset() => Load<TileBase>($"{Root}/Art/_Placeholder/PH_Tile.asset");
        public static Sprite TileSprite()
        {
            var sprite = ((Tile)TileAsset()).sprite;
            // Tiled SpriteRenderers need a Full Rect mesh, or Unity warns and may tile wrongly.
            var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(sprite));
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (settings.spriteMeshType == SpriteMeshType.FullRect) return sprite;
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return ((Tile)TileAsset()).sprite;
        }

        /// <summary>Writes a geometric placeholder PNG (Art/_Placeholder/PH_Graybox_*) and returns its sprite.</summary>
        public static Sprite MakePlaceholder(string name, int w, int h, bool ellipse, Color32 color)
        {
            var path = $"{Root}/Art/_Placeholder/PH_Graybox_{name}.png";
            PlaceholderSprites.Write(path, w, h, ellipse, color, false, false);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport); // the Art preset sets PPU 16 and Point filter
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        /// <summary>Gives a flipbook a single clip.</summary>
        public static void AddClip(Gene.Visuals.SpriteFlipbook book, string name, float fps, bool loop, Sprite[] frames)
        {
            var so = new SerializedObject(book);
            var clips = so.FindProperty("_clips");
            clips.arraySize = 1;
            var clip = clips.GetArrayElementAtIndex(0);
            clip.FindPropertyRelative("Name").stringValue = name;
            clip.FindPropertyRelative("Fps").floatValue = fps;
            clip.FindPropertyRelative("Loop").boolValue = loop;
            var list = clip.FindPropertyRelative("Frames");
            list.arraySize = frames.Length;
            for (var i = 0; i < frames.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = frames[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>A soft point light that breathes between two intensities.</summary>
        public static void AddGlow(Transform parent, Color colour, float radius, float min, float max, float period, float phase)
        {
            var go = new GameObject("Glow");
            go.transform.SetParent(parent, false);
            var light = go.AddComponent<UnityEngine.Rendering.Universal.Light2D>();
            light.lightType = UnityEngine.Rendering.Universal.Light2D.LightType.Point;
            light.color = colour;
            light.pointLightOuterRadius = radius;
            light.intensity = max;
            light.falloffIntensity = 0.6f;
            Set(go.AddComponent<Gene.World.GlowPulse>(), ("_min", min), ("_max", max), ("_period", period), ("_phase", phase));
        }

        public static Color Hex(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : throw new FormatException(hex);

        /// <summary>Sets serialized fields by name on a scene object: string, bool, float, Vector2, Color, Object, Object[] (null is skipped).</summary>
        public static void Set(Object target, params (string field, object value)[] values)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in values)
            {
                var p = so.FindProperty(field) ?? throw new MissingFieldException(target.GetType().Name, field);
                switch (value)
                {
                    case string s: p.stringValue = s; break;
                    case bool b: p.boolValue = b; break;
                    case float f: p.floatValue = f; break;
                    case Vector2 v: p.vector2Value = v; break;
                    case Color c: p.colorValue = c; break;
                    case Object o: p.objectReferenceValue = o; break;
                    case Object[] array:
                        p.arraySize = array.Length;
                        for (var i = 0; i < array.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = array[i];
                        break;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

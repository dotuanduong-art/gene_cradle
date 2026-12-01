using System;
using Gene.Combat;
using Gene.Evolution;
using Gene.World;
using UnityEditor;
using UnityEngine;
using static Gene.Editor.EnemyPrefabBuilder;
using Object = UnityEngine.Object;

namespace Gene.Editor
{
    /// <summary>
    /// Builds the world event components as placeholder prefabs under World/Prefabs (D52): palette-coloured geometric sprites and default colliders.
    /// Run again to overwrite; needs the balance imported first. Sizes, offsets, travel distances and default ids are placeholder geometry, not balance;
    /// set ids, targets and plate lists per instance in the room scene.
    /// </summary>
    public static class WorldPrefabBuilder
    {
        private const string SpritesDir = "Assets/_Project/Art/_Placeholder";
        private const string PrefabDir = "Assets/_Project/World/Prefabs";
        private const float Ppu = 16f;

        private static readonly Color32 Collectible = new(0xF5, 0xD5, 0x47, 0xFF);
        private static readonly Color32 Interactable = new(0x8F, 0xE3, 0xFF, 0xFF);
        private static readonly Color32 Danger = new(0xD9, 0x43, 0x4B, 0xFF);
        private static readonly Color32 Jade = new(0x3E, 0xF0, 0xC8, 0xFF);
        private static readonly Color32 Mat = new(0xD9, 0xB3, 0x6C, 0xFF);
        private static readonly Color32 Shadow = new(0x10, 0x1E, 0x2B, 0xFF);

        [MenuItem("Gene/Build World Prefabs")]
        public static void Build()
        {
            var rules = Load<WorldRules>("Assets/_Project/Data/World/WorldRules.asset");
            var combat = Load<CombatRules>("Assets/_Project/Data/Combat/CombatRules.asset");
            var burrow = Load<AbilityData>("Assets/_Project/Data/Abilities/Ability_Burrow.asset");
            var gills = Load<AbilityData>("Assets/_Project/Data/Abilities/Ability_ExtendedGills.asset");

            One("DnaCache", 8, 8, true, Collectible, go =>
            {
                var c = go.AddComponent<CircleCollider2D>();
                c.isTrigger = true;
                c.radius = 0.75f;
                Set(go.AddComponent<DnaCache>(), ("_id", "ch1_secret_00"), ("_rules", rules));
            });
            Shrine("AbilityShrine_Dig", Interactable, burrow);
            Shrine("AbilityShrine_Gills", Jade, gills);

            One("ShortcutDoor", 16, 48, false, Interactable, go =>
            {
                Set(go.AddComponent<ShortcutDoor>(), ("_bossId", "amplectobelua"), ("_blocker", go)); // the door opens by switching itself off
            });

            One("CollapsingMat", 32, 8, false, Mat, go =>
            {
                go.GetComponent<BoxCollider2D>().isTrigger = false;
                Set(go.AddComponent<CollapsingMat>(), ("_rules", rules));
            }, solid: true);

            One("ToxicZone", 32, 16, false, Danger, go =>
            {
                go.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f); // tint, not opaque
                Set(go.AddComponent<ToxicZone>(), ("_rules", rules), ("_combat", combat));
            });

            BuildMudslide(rules, combat);
            BuildBackgroundPass();

            One("LightPlate", 16, 4, false, Interactable, go => go.AddComponent<LightPlate>());
            One("LightDoor", 16, 48, false, Jade, go =>
            {
                Set(go.AddComponent<LightDoor>(), ("_blocker", go)); // plates are wired per room
                go.GetComponent<BoxCollider2D>().isTrigger = false;
            }, solid: true);

            AssetDatabase.SaveAssets();
            Debug.Log($"Built world prefabs under {PrefabDir}.");
        }

        private static void Shrine(string name, Color32 color, AbilityData ability) =>
            One(name, 12, 12, true, color, go =>
            {
                var glow = new GameObject("Glow");
                glow.transform.SetParent(go.transform, false);
                glow.transform.localScale = Vector3.one * 1.4f;
                var renderer = glow.AddComponent<SpriteRenderer>();
                renderer.sprite = go.GetComponent<SpriteRenderer>().sprite;
                renderer.color = new Color(1f, 1f, 1f, 0.4f);
                renderer.sortingOrder = -1;
                Set(go.AddComponent<AbilityShrine>(), ("_ability", ability), ("_glow", glow));
            });

        private static void BuildMudslide(WorldRules rules, CombatRules combat)
        {
            var root = new GameObject("Mudslide");
            try
            {
                var start = root.AddComponent<BoxCollider2D>();
                start.isTrigger = true;
                start.size = new Vector2(2f, 8f);
                var wall = Child(root, "Wall", "EnemyAttack", new Vector2(-8f, 0f), new Vector2(4f, 20f));
                var renderer = wall.AddComponent<SpriteRenderer>();
                renderer.sprite = MakeSprite("Mudslide", 4 * (int)Ppu, 20 * (int)Ppu, false, Danger);
                Set(root.AddComponent<Mudslide>(), ("_rules", rules), ("_combat", combat), ("_wall", wall.transform),
                    ("_endX", 40f), ("_direction", Vector2.right));
                Save(root, $"{PrefabDir}/Mudslide.prefab");
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static void BuildBackgroundPass()
        {
            var root = new GameObject("BackgroundPass");
            try
            {
                var trigger = root.AddComponent<BoxCollider2D>();
                trigger.isTrigger = true;
                trigger.size = new Vector2(4f, 8f);
                var shadow = new GameObject("Shadow");
                shadow.transform.SetParent(root.transform, false);
                var renderer = shadow.AddComponent<SpriteRenderer>();
                renderer.sprite = MakeSprite("BackgroundPass", 64, 24, true, Shadow);
                renderer.sortingOrder = -250; // behind gameplay, between Mid (-300) and Near (-200)
                Set(root.AddComponent<BackgroundPass>(), ("_shadow", shadow.transform), ("_from", new Vector2(-30f, 6f)),
                    ("_to", new Vector2(30f, 6f)), ("_duration", 8f));
                Save(root, $"{PrefabDir}/BackgroundPass.prefab");
            }
            finally { Object.DestroyImmediate(root); }
        }

        // Sprite and a box collider (trigger unless solid) on the root; configure adds the component and wires its data.
        private static void One(string name, int w, int h, bool ellipse, Color32 color, Action<GameObject> configure, bool solid = false)
        {
            var go = new GameObject(name);
            try
            {
                go.AddComponent<SpriteRenderer>().sprite = MakeSprite(name, w, h, ellipse, color);
                if (name != "DnaCache") // the cache adds its own circle
                {
                    var box = go.AddComponent<BoxCollider2D>();
                    box.size = new Vector2(w, h) / Ppu;
                    box.isTrigger = !solid;
                }
                configure(go);
                Save(go, $"{PrefabDir}/{name}.prefab");
            }
            finally { Object.DestroyImmediate(go); }
        }

        private static Sprite MakeSprite(string name, int w, int h, bool ellipse, Color32 color)
        {
            var path = $"{SpritesDir}/PH_World_{name}.png";
            PlaceholderSprites.Write(path, w, h, ellipse, color, false, false);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport); // the Art preset sets PPU 16, Point, uncompressed
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void Set(Object target, params (string field, object value)[] values)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in values)
            {
                var p = so.FindProperty(field) ?? throw new MissingFieldException(target.GetType().Name, field);
                switch (value)
                {
                    case string s: p.stringValue = s; break;
                    case float f: p.floatValue = f; break;
                    case Vector2 v: p.vector2Value = v; break;
                    case GameObject g: p.objectReferenceValue = g; break;
                    case Transform t: p.objectReferenceValue = t; break;
                    case Object o: p.objectReferenceValue = o; break;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

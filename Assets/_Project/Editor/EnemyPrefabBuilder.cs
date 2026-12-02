using System.IO;
using System.Linq;
using Gene.Combat;
using Gene.Enemies;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Gene.Editor
{
    /// <summary>
    /// Builds the ten chapter 1 species as placeholder prefabs (D47): geometric sprite, colliders, components and the data assets wired in.
    /// Run again to overwrite. Needs the balance imported first (Gene/Import Balance). Sizes, colliders, hitbox boxes and patrol radii are placeholder geometry, not balance.
    /// </summary>
    public static class EnemyPrefabBuilder
    {
        private const string SpritesDir = "Assets/_Project/Art/_Placeholder";
        private const string SpeciesDir = "Assets/_Project/Enemies/Species";
        private const string DataDir = "Assets/_Project/Data/Enemies";
        private const float Ppu = 16f;

        private readonly struct Species
        {
            public readonly string Name, DataName, Color;
            public readonly int W, H;
            public readonly bool Ellipse, TopSpikes, Front, Crawls, Flock, Flees;
            public readonly float Patrol;
            public readonly Vector2 MeleeCenter, MeleeSize; // zero size = no strike box

            public Species(string name, string dataName, int w, int h, string color, bool ellipse, bool topSpikes, bool front,
                bool crawls, float patrol, bool flock, bool flees, Vector2 meleeCenter, Vector2 meleeSize)
            {
                Name = name; DataName = dataName; W = w; H = h; Color = color; Ellipse = ellipse; TopSpikes = topSpikes; Front = front;
                Crawls = crawls; Patrol = patrol; Flock = flock; Flees = flees; MeleeCenter = meleeCenter; MeleeSize = meleeSize;
            }
        }

        // Body colours: ArtBible palette Cambri / Thềm Nông.
        private static readonly Species[] All =
        {
            new("Marrella", "Marrella", 8, 6, "#5CC7B8", true, false, false, false, 0f, true, true, default, default),
            new("Isoxys", "Isoxys", 10, 8, "#A8E6CF", true, false, false, false, 0f, true, true, default, default),
            new("Trilobite", "Trilobite", 14, 8, "#D9B36C", true, false, false, true, 3f, false, false, default, default),
            new("Ctenophore", "Ctenophore", 10, 12, "#F2E6B1", true, false, false, false, 1.5f, false, false, default, default),
            new("Ottoia", "Ottoia", 8, 16, "#2F9A9A", false, false, true, false, 0f, false, false, Vector2.zero, new Vector2(2.5f, 3f)),
            new("Hallucigenia", "Hallucigenia", 20, 10, "#1D6B7D", true, true, false, true, 3f, false, false, new Vector2(0f, 0.9f), new Vector2(4f, 1f)),
            new("Wiwaxia", "Wiwaxia", 16, 12, "#D9B36C", true, true, false, true, 3f, false, false, Vector2.zero, new Vector2(3f, 2.5f)),
            new("Leanchoilia", "Leanchoilia", 20, 10, "#5CC7B8", true, false, true, false, 2f, false, false, new Vector2(1.8f, 0f), new Vector2(2.4f, 0.8f)),
            new("Haikouichthys", "HaikouichthysWild", 16, 8, "#A8E6CF", true, false, true, false, 2f, true, false, new Vector2(0.6f, 0f), new Vector2(0.8f, 0.6f)),
            new("Vauxia", "Vauxia", 16, 24, "#1D6B7D", false, false, false, false, 0f, false, false, default, default),
        };

        [MenuItem("Gene/Build Enemy Prefabs")]
        public static void Build()
        {
            var rules = Load<EnemyRules>(DataDir + "/EnemyRules.asset");
            var flock = Load<FlockSettings>(DataDir + "/FlockSettings.asset");
            var lit = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material").Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault(m => m);
            if (!lit) Debug.LogWarning("Sprite-Lit-Default material not found: sprites keep the default material.");

            foreach (var s in All) BuildOne(s, rules, flock, lit);
            AssetDatabase.SaveAssets();
            Debug.Log($"Built {All.Length} enemy prefabs under {SpeciesDir}.");
        }

        private static void BuildOne(Species s, EnemyRules rules, FlockSettings flock, Material lit)
        {
            var data = Load<EnemyData>($"{DataDir}/Enemy_{s.DataName}.asset");
            ColorUtility.TryParseHtmlString(s.Color, out var color);
            var spritePath = $"{SpritesDir}/PH_Enemy_{s.Name}.png";
            PlaceholderSprites.Write(spritePath, s.W, s.H, s.Ellipse, color, s.TopSpikes, s.Front);
            AssetDatabase.ImportAsset(spritePath, ImportAssetOptions.ForceSynchronousImport); // the Art preset sets PPU 16, Point, uncompressed
            var size = new Vector2(s.W, s.H) / Ppu;

            var go = new GameObject(s.Name) { layer = LayerMask.NameToLayer("EnemyBody") };
            try
            {
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
                if (lit) renderer.sharedMaterial = lit;
                go.AddComponent<BoxCollider2D>().size = size;

                if (s.Name == "Vauxia") Assign(go.AddComponent<Vauxia>(), ("_data", data), ("_rules", rules)); // not an Enemy: no body, no health
                else
                {
                    AddEnemy(go, s, data, rules, flock, size, lit);
                    AddFlipbook(go, s.Name);
                }
                Save(go, $"{SpeciesDir}/{s.Name}/{s.Name}.prefab");
            }
            finally { Object.DestroyImmediate(go); }
        }

        private static void AddEnemy(GameObject go, Species s, EnemyData data, EnemyRules rules, FlockSettings flock, Vector2 size, Material lit)
        {
            var body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = s.Crawls ? 1f : 0f;
            body.freezeRotation = true;

            Enemy enemy = s.Name switch
            {
                "Isoxys" => go.AddComponent<Isoxys>(),
                "Trilobite" => go.AddComponent<Trilobite>(),
                "Ottoia" => go.AddComponent<Ottoia>(),
                "Hallucigenia" => go.AddComponent<Hallucigenia>(),
                "Wiwaxia" => go.AddComponent<Wiwaxia>(),
                "Ctenophore" => go.AddComponent<Ctenophore>(),
                _ => go.AddComponent<Enemy>(),
            };
            Assign(enemy, ("_data", data), ("_rules", rules), ("_patrolRadius", s.Patrol));

            if (data.ContactDamage > 0)
            {
                // Hallucigenia: only the spiny back hurts to touch.
                var back = s.Name == "Hallucigenia";
                Child(go, "ContactDamage", "EnemyAttack", back ? new Vector2(0f, size.y * 0.25f) : Vector2.zero,
                    back ? new Vector2(size.x, size.y * 0.5f) : size).AddComponent<ContactDamage>();
            }
            if (data.AttackDamage > 0 && s.MeleeSize != Vector2.zero)
            {
                var hitbox = Child(go, "Hitbox", "EnemyAttack", Vector2.zero, Vector2.one).AddComponent<Hitbox>();
                Assign(go.AddComponent<MeleeAttack>(), ("_hitbox", hitbox), ("_localCenter", s.MeleeCenter), ("_size", s.MeleeSize));
            }
            if (s.Flock) Assign(go.AddComponent<FlockAgent>(), ("_settings", flock), ("_fleesPlayer", s.Flees));
            // TODO(Haikouichthys): its bite should snatch DNA; DNA is not a pickup yet (D47).

            if (s.Name == "Ottoia") // "mud bubbling": a flat copy of the body on top, switched on during the windup
            {
                var bubbles = new GameObject("Bubbles");
                bubbles.transform.SetParent(go.transform, false);
                bubbles.transform.localPosition = new Vector3(0f, size.y * 0.5f, 0f);
                bubbles.transform.localScale = new Vector3(1.5f, 0.25f, 1f);
                var renderer = bubbles.AddComponent<SpriteRenderer>();
                renderer.sprite = go.GetComponent<SpriteRenderer>().sprite;
                if (lit) renderer.sharedMaterial = lit;
                Assign(enemy, ("_bubbles", bubbles));
            }
            if (s.Name == "Ctenophore")
            {
                var glow = new GameObject("Glow");
                glow.transform.SetParent(go.transform, false);
                var light = glow.AddComponent<Light2D>();
                light.lightType = Light2D.LightType.Point;
                light.color = new Color32(0xA8, 0xE6, 0xCF, 0xFF);
                light.pointLightOuterRadius = 2.5f;
            }
        }

        // Drawn species (D59): four looping frames replace the colour block. The collider keeps its graybox size (D60: hitbox unchanged).
        private static readonly (string Species, string Clip, string Prefix, float Fps)[] Drawn =
        {
            ("Marrella", "Swim", "PH_Marrella_Swim", 8f), ("Isoxys", "Swim", "PH_Isoxys_Swim", 7f), ("Trilobite", "Crawl", "PH_Trilobite_Crawl", 6f),
        };

        private static void AddFlipbook(GameObject go, string species)
        {
            foreach (var (name, clip, prefix, fps) in Drawn)
            {
                if (name != species) continue;
                var frames = Enumerable.Range(0, 4).Select(i => AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{prefix}_{i:00}.png")).ToArray();
                go.GetComponent<SpriteRenderer>().sprite = frames[0];
                go.GetComponent<SpriteRenderer>().sharedMaterial = Load<Material>("Assets/_Project/Combat/Feedback/SpriteFlash.mat"); // the bite's white flash needs it
                var book = go.AddComponent<Gene.Visuals.SpriteFlipbook>();
                GrayboxAssets.AddClip(book, clip, fps, true, frames);
                GrayboxAssets.Set(book, ("_startOffsetMax", 0.5f)); // a school must not flap in lockstep
                GrayboxAssets.Set(go.AddComponent<Gene.Visuals.EnemyAnimator>(), ("_book", book), ("_renderer", go.GetComponent<SpriteRenderer>()),
                    ("_body", go.GetComponent<Rigidbody2D>()), ("_clip", clip), ("_flipSpeed", 0.1f));
            }
        }

        internal static GameObject Child(GameObject parent, string name, string layer, Vector2 offset, Vector2 size)
        {
            var child = new GameObject(name) { layer = LayerMask.NameToLayer(layer) };
            child.transform.SetParent(parent.transform, false);
            child.transform.localPosition = offset;
            var box = child.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = size;
            return child;
        }

        internal static void Save(GameObject go, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path)!.Replace('\\', '/'));
            PrefabUtility.SaveAsPrefabAsset(go, path);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path)!.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        internal static T Load<T>(string path) where T : Object =>
            AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new FileNotFoundException($"{path} is missing: run Gene/Import Balance first.");

        internal static void Assign(Object target, params (string field, object value)[] values)
        {
            var so = new SerializedObject(target);
            foreach (var (field, value) in values)
            {
                var property = so.FindProperty(field) ?? throw new System.MissingFieldException(target.GetType().Name, field);
                switch (value)
                {
                    case float f: property.floatValue = f; break;
                    case bool b: property.boolValue = b; break;
                    case Vector2 v: property.vector2Value = v; break;
                    case Object o: property.objectReferenceValue = o; break;
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

using System.Linq;
using Gene.Combat;
using Gene.Enemies;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>
    /// Builds the chapter 1 bosses as placeholder prefabs (D48), reusing EnemyPrefabBuilder's helpers. Run again to overwrite;
    /// needs the balance imported first. Sizes, boxes, the mouth and the arena width are placeholder geometry, not balance.
    /// </summary>
    public static class BossPrefabBuilder
    {
        private const string SpritesDir = "Assets/_Project/Art/_Placeholder";
        private const string BossDir = "Assets/_Project/Enemies/Bosses";
        private const string DataDir = "Assets/_Project/Data/Enemies";
        private const string AttackDir = "Assets/_Project/Data/Bosses";
        private const float Ppu = 16f;

        [MenuItem("Gene/Build Boss Prefabs")]
        public static void Build()
        {
            var lit = AssetDatabase.FindAssets("Sprite-Lit-Default t:Material").Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<Material>).FirstOrDefault(m => m);

            // Hurdia: wide armoured body, the three-part head shield (front) in danger red; crawls the arena floor.
            var hurdia = NewBoss<Hurdia>("Hurdia", 48, 24, "#1D6B7D", true, false, true, 0, true, lit, out var hurdiaSize);
            var pebble = Sprite("PH_Boss_HurdiaPebble", 4, 4, "#D9B36C", true, false, false, 0);
            EnemyPrefabBuilder.Assign(hurdia, ("_arenaWidth", 18f), ("_pebbleSprite", pebble), ("_pebbleRadius", 0.2f));
            Finish(hurdia, "Hurdia");

            // Năm Mắt: five eyes along the top, the proboscis (front) in danger red; swims.
            var opabinia = NewBoss<Opabinia>("Opabinia", 32, 16, "#5CC7B8", true, false, true, 5, false, lit, out var size);
            var mouth = new GameObject("Mouth").transform;
            mouth.SetParent(opabinia.transform, false);
            mouth.localPosition = new Vector2(size.x * 0.5f, -size.y * 0.2f);
            EnemyPrefabBuilder.Assign(opabinia, ("_mouth", mouth),
                ("_grabCenter", new Vector2(size.x * 0.5f + 1.5f, 0f)), ("_grabSize", new Vector2(3f, 1.5f)),
                ("_sweepCenter", new Vector2(size.x * 0.5f + 1f, 0f)), ("_sweepSize", new Vector2(2.5f, size.y)));
            Finish(opabinia, "Opabinia");

            // Amplectobelua: smaller radiodont, grasping claws (front); the partner is linked in the arena scene.
            var amplectobelua = NewBoss<Amplectobelua>("Amplectobelua", 40, 20, "#1D6B7D", true, false, true, 2, false, lit, out _);
            EnemyPrefabBuilder.Assign(amplectobelua, ("_arenaWidth", 30f));
            Finish(amplectobelua, "Amplectobelua");

            // Anomalocaris: fills much of the screen (LDD_Ch1 scale note), claws in front, two stalked eyes. Darkness and the hypoxia line are scene references.
            var anomalocaris = NewBoss<Anomalocaris>("Anomalocaris", 128, 56, "#2F9A9A", true, false, true, 2, false, lit, out var big);
            var round = new GameObject("Mouth").transform;
            round.SetParent(anomalocaris.transform, false);
            round.localPosition = new Vector2(big.x * 0.3f, -big.y * 0.4f);
            EnemyPrefabBuilder.Assign(anomalocaris, ("_arenaWidth", 80f), ("_mouth", round),
                ("_clawCenter", new Vector2(big.x * 0.5f + 1.5f, 0f)), ("_clawSize", new Vector2(3f, big.y)),
                ("_grabCenter", new Vector2(big.x * 0.5f + 1.5f, 0f)), ("_grabSize", new Vector2(3f, 2f)));
            Finish(anomalocaris, "Anomalocaris");

            AssetDatabase.SaveAssets();
            Debug.Log($"Built boss prefabs under {BossDir} (Hurdia {hurdiaSize}, Opabinia {size}, Anomalocaris {big}).");
        }

        private static T NewBoss<T>(string name, int w, int h, string color, bool ellipse, bool spikes, bool front, int eyes, bool crawls,
            Material lit, out Vector2 size) where T : Boss
        {
            size = new Vector2(w, h) / Ppu;
            var go = new GameObject(name) { layer = LayerMask.NameToLayer("EnemyBody") };
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = Sprite("PH_Boss_" + name, w, h, color, ellipse, spikes, front, eyes);
            if (lit) renderer.sharedMaterial = lit;
            go.AddComponent<BoxCollider2D>().size = size;
            var body = go.AddComponent<Rigidbody2D>();
            body.gravityScale = crawls ? 1f : 0f;
            body.freezeRotation = true;

            var boss = go.AddComponent<T>();
            var hitbox = EnemyPrefabBuilder.Child(go, "Hitbox", "EnemyAttack", Vector2.zero, Vector2.one).AddComponent<Hitbox>();
            EnemyPrefabBuilder.Child(go, "ContactDamage", "EnemyAttack", Vector2.zero, size).AddComponent<ContactDamage>();
            var prefix = name.ToLowerInvariant() + "_";
            var attacks = AssetDatabase.FindAssets("t:BossAttack", new[] { AttackDir }).Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<BossAttack>).Where(a => a.Id.StartsWith(prefix)).ToArray();
            if (attacks.Length == 0) throw new System.InvalidOperationException($"No {prefix}* attacks in {AttackDir}: run Gene/Import Balance first.");
            EnemyPrefabBuilder.Assign(boss,
                ("_data", EnemyPrefabBuilder.Load<EnemyData>($"{DataDir}/Enemy_{name}.asset")),
                ("_rules", EnemyPrefabBuilder.Load<EnemyRules>($"{DataDir}/EnemyRules.asset")),
                ("_bossRules", EnemyPrefabBuilder.Load<BossRules>($"{DataDir}/BossRules.asset")),
                ("_hitbox", hitbox), ("_bodySize", size));
            var so = new SerializedObject(boss);
            var list = so.FindProperty("_attacks");
            list.arraySize = attacks.Length;
            for (var i = 0; i < attacks.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = attacks[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            return boss;
        }

        private static void Finish(Boss boss, string name)
        {
            try { EnemyPrefabBuilder.Save(boss.gameObject, $"{BossDir}/{name}/{name}.prefab"); }
            finally { Object.DestroyImmediate(boss.gameObject); }
        }

        private static Sprite Sprite(string file, int w, int h, string color, bool ellipse, bool spikes, bool front, int eyes)
        {
            ColorUtility.TryParseHtmlString(color, out var c);
            var path = $"{SpritesDir}/{file}.png";
            PlaceholderSprites.Write(path, w, h, ellipse, c, spikes, front, eyes);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport); // the Art preset sets PPU 16, Point, uncompressed
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }
    }
}

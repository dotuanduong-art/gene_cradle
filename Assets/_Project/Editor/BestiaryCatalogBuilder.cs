using System.Collections.Generic;
using System.Linq;
using Gene.Enemies;
using Gene.UI;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>
    /// Creates or refreshes Data/UI/Bestiary_Ch1.asset: one entry per enemy or boss prefab under Enemies/ (the species id is its EnemyData Id,
    /// the page sprite is the prefab's SpriteRenderer sprite). Called by Gene/Build UI. The training dummy has no page.
    /// </summary>
    public static class BestiaryCatalogBuilder
    {
        private const string Folder = "Assets/_Project/Data/UI";
        private const string Path = Folder + "/Bestiary_Ch1.asset";
        private const string EnemiesDir = "Assets/_Project/Enemies";
        private const string NoPage = "dummy";

        public static BestiaryCatalog Ensure()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<BestiaryCatalog>(Path);
            if (!catalog)
            {
                if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/_Project/Data", "UI");
                catalog = ScriptableObject.CreateInstance<BestiaryCatalog>();
                AssetDatabase.CreateAsset(catalog, Path);
            }
            catalog.Set(Scan());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return catalog;
        }

        private static List<BestiaryCatalog.Entry> Scan()
        {
            var entries = new Dictionary<string, BestiaryCatalog.Entry>();
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { EnemiesDir }))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                var data = prefab.TryGetComponent<Enemy>(out var enemy) ? enemy.Data
                    : prefab.TryGetComponent<Boss>(out var boss) ? boss.Data : null;
                if (data == null || data.Id == NoPage) continue;
                var renderer = prefab.GetComponentInChildren<SpriteRenderer>(true);
                entries[data.Id] = new BestiaryCatalog.Entry { Id = data.Id, Sprite = renderer ? renderer.sprite : null };
            }
            return entries.Values.OrderBy(e => e.Id).ToList();
        }
    }
}

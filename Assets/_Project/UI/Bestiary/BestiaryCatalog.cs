using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gene.UI
{
    /// <summary>
    /// Which species have a bestiary page and the sprite each page shows (the enemy prefab's SpriteRenderer sprite; static for now,
    /// TODO(art): animated). Written by Gene/Build UI. The page texts are in UI.csv as bestiary.&lt;id&gt;.*
    /// </summary>
    [CreateAssetMenu(menuName = "Gene/Bestiary Catalog")]
    public sealed class BestiaryCatalog : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public string Id;
            public Sprite Sprite;
        }

        [SerializeField] private List<Entry> _entries = new();

        public IReadOnlyList<Entry> Entries => _entries;

        public void Set(IEnumerable<Entry> entries) => _entries = new List<Entry>(entries);
    }
}

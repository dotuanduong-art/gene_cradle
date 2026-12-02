using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>
    /// Gene/Build Tilesets: Rule Tiles for the V1 sand-over-rock terrain (47 blob masks with 3 look-alikes each, plus 3 flat-top variants) and the bacterial mat, from the
    /// PH_Tile_* sprites that tools/art/terrain.py writes. The mask bits and sprite names must match terrain.py. Run again to overwrite.
    /// </summary>
    public static class TilesetBuilder
    {
        private const string SpritesDir = "Assets/_Project/Art/_Placeholder";
        private const string OutDir = "Assets/_Project/World/Tiles";
        public const string SandPath = OutDir + "/RT_Sand_V1.asset";
        public const string MatPath = OutDir + "/RT_Mat_V1.asset";

        private const int N = 1, NE = 2, E = 4, SE = 8, S = 16, SW = 32, W = 64, NW = 128;

        // The order RuleTile.TilingRule.m_NeighborPositions lists the 8 neighbours in (see RuleTile.cs).
        private static readonly (int bit, Vector3Int pos)[] Around =
        {
            (NW, new(-1, 1, 0)), (N, new(0, 1, 0)), (NE, new(1, 1, 0)), (W, new(-1, 0, 0)),
            (E, new(1, 0, 0)), (SW, new(-1, -1, 0)), (S, new(0, -1, 0)), (SE, new(1, -1, 0)),
        };

        [MenuItem("Gene/Build Tilesets")]
        public static void Build()
        {
            Directory.CreateDirectory(OutDir);
            Save(SandTile(), SandPath);
            Save(MatTile(), MatPath);
            AssetDatabase.SaveAssets();
            Debug.Log("Tilesets built under " + OutDir);
        }

        // A corner counts only when both of its edges are set (same reduction as terrain.py).
        private static int Reduce(int m)
        {
            if ((m & N) == 0 || (m & E) == 0) m &= ~NE;
            if ((m & E) == 0 || (m & S) == 0) m &= ~SE;
            if ((m & S) == 0 || (m & W) == 0) m &= ~SW;
            if ((m & W) == 0 || (m & N) == 0) m &= ~NW;
            return m;
        }

        private static RuleTile SandTile()
        {
            var tile = ScriptableObject.CreateInstance<RuleTile>();
            tile.m_DefaultColliderType = UnityEngine.Tilemaps.Tile.ColliderType.Grid;
            tile.m_DefaultSprite = Sprite("PH_Tile_Sand_Flat_0");

            // The flat top has three look-alikes; it must come before the single sprite of the same mask.
            const int flat = E | W | S | SE | SW;
            tile.m_TilingRules.Add(Rule(flat, Sprite("PH_Tile_Sand_Flat_0"), Sprite("PH_Tile_Sand_Flat_1"), Sprite("PH_Tile_Sand_Flat_2")));
            foreach (var mask in Enumerable.Range(0, 256).Select(Reduce).Distinct().OrderBy(m => m))
                tile.m_TilingRules.Add(Rule(mask, Sprite($"PH_Tile_Sand_{mask:000}"), Sprite($"PH_Tile_Sand_{mask:000}_v1"), Sprite($"PH_Tile_Sand_{mask:000}_v2")));
            return tile;
        }

        private static RuleTile MatTile()
        {
            var tile = ScriptableObject.CreateInstance<RuleTile>();
            tile.m_DefaultColliderType = UnityEngine.Tilemaps.Tile.ColliderType.Grid;
            tile.m_DefaultSprite = Sprite("PH_Tile_Mat_0");
            var rule = new RuleTile.TilingRule { m_Output = RuleTile.TilingRuleOutput.OutputSprite.Random, m_ColliderType = UnityEngine.Tilemaps.Tile.ColliderType.Grid };
            rule.m_Sprites = new[] { Sprite("PH_Tile_Mat_0"), Sprite("PH_Tile_Mat_1"), Sprite("PH_Tile_Mat_2") };
            rule.m_Neighbors = Around.Select(_ => 0).ToList(); // 0 = don't care
            tile.m_TilingRules.Add(rule);
            return tile;
        }

        private static RuleTile.TilingRule Rule(int mask, params Sprite[] sprites)
        {
            var rule = new RuleTile.TilingRule
            {
                m_Sprites = sprites,
                m_Output = sprites.Length > 1 ? RuleTile.TilingRuleOutput.OutputSprite.Random : RuleTile.TilingRuleOutput.OutputSprite.Single,
                m_ColliderType = UnityEngine.Tilemaps.Tile.ColliderType.Grid,
            };
            rule.m_Neighbors = Around.Select(a => Condition(mask, a.bit)).ToList();
            return rule;
        }

        // Edges are exact. A corner is exact only when both its edges are set; otherwise it does not matter.
        private static int Condition(int mask, int bit)
        {
            var set = (mask & bit) != 0 ? RuleTile.TilingRuleOutput.Neighbor.This : RuleTile.TilingRuleOutput.Neighbor.NotThis;
            return bit switch
            {
                NE => (mask & N) != 0 && (mask & E) != 0 ? set : 0,
                SE => (mask & E) != 0 && (mask & S) != 0 ? set : 0,
                SW => (mask & S) != 0 && (mask & W) != 0 ? set : 0,
                NW => (mask & W) != 0 && (mask & N) != 0 ? set : 0,
                _ => set,
            };
        }

        private static Sprite Sprite(string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{name}.png") ?? throw new FileNotFoundException($"{name}.png is not an imported sprite.");

        private static void Save(Object asset, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<RuleTile>(path);
            if (existing == null) { AssetDatabase.CreateAsset(asset, path); return; }
            EditorUtility.CopySerialized(asset, existing);
            EditorUtility.SetDirty(existing);
        }
    }
}

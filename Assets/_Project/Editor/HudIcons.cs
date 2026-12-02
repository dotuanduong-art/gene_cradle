using System.IO;
using UnityEditor;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>Writes the HUD placeholder icons Art/_Placeholder/PH_UI_*.png (geometric, via PlaceholderSprites) and imports them as crisp 16 PPU textures.</summary>
    public static class HudIcons
    {
        private const string Dir = "Assets/_Project/Art/_Placeholder";

        public static readonly string[] Names = { "PH_UI_Heart", "PH_UI_Dna", "PH_UI_Lock", "PH_UI_Arrow", "PH_UI_Ability" };

        /// <summary>Creates any missing icon and returns them in <see cref="Names"/> order.</summary>
        public static Texture2D[] Ensure()
        {
            Make("PH_UI_Heart", 12, 12, true, new Color32(0xD9, 0x43, 0x4B, 0xFF), false);
            Make("PH_UI_Dna", 8, 8, true, new Color32(0xF5, 0xD5, 0x47, 0xFF), false);
            Make("PH_UI_Lock", 8, 8, false, new Color32(0x78, 0x82, 0x8C, 0xFF), false);
            Make("PH_UI_Arrow", 8, 8, false, new Color32(0x8F, 0xE3, 0xFF, 0xFF), true); // the red right edge marks the tip
            Make("PH_UI_Ability", 16, 16, false, new Color32(0x8F, 0xE3, 0xFF, 0xFF), false);
            var result = new Texture2D[Names.Length];
            for (var i = 0; i < Names.Length; i++) result[i] = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Dir}/{Names[i]}.png");
            return result;
        }

        private static void Make(string name, int w, int h, bool ellipse, Color32 body, bool front)
        {
            var path = $"{Dir}/{name}.png";
            if (!File.Exists(path))
            {
                PlaceholderSprites.Write(path, w, h, ellipse, body, false, front);
                AssetDatabase.ImportAsset(path);
            }
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            if (importer.filterMode == FilterMode.Point && importer.spritePixelsPerUnit == 16f) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }
}

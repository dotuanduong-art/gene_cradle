using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Gene.Tests.EditMode
{
    // TDD §8 import settings: PPU 16, Point, no mipmaps, no compression, for every texture under Art/.
    public class ArtImportTests
    {
        private const string ArtRoot = "Assets/_Project/Art";
        private const string ProbePath = ArtRoot + "/_Placeholder/__ImportProbe.png";

        private static void AssertPixelArtSettings(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            Assert.AreEqual(16f, importer.spritePixelsPerUnit, path + ": PPU");
            Assert.AreEqual(FilterMode.Point, importer.filterMode, path + ": filter");
            Assert.IsFalse(importer.mipmapEnabled, path + ": mipmaps");
            Assert.AreEqual(TextureImporterCompression.Uncompressed, importer.textureCompression, path + ": compression");
        }

        [Test]
        public void EveryTextureInArt_UsesPixelArtImportSettings()
        {
            var paths = AssetDatabase.FindAssets("t:Texture2D", new[] { ArtRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => AssetImporter.GetAtPath(p) is TextureImporter)
                .ToArray();

            Assert.That(paths.Select(Path.GetFileNameWithoutExtension),
                Is.SupersetOf(new[] { "PH_Grid16", "PH_Player", "PH_Tile" }));
            foreach (var path in paths) AssertPixelArtSettings(path);
        }

        [Test]
        public void NewTextureInArt_GetsPresetAutomatically()
        {
            try
            {
                var texture = new Texture2D(4, 4);
                File.WriteAllBytes(ProbePath, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.ImportAsset(ProbePath, ImportAssetOptions.ForceSynchronousImport);

                AssertPixelArtSettings(ProbePath);
            }
            finally
            {
                AssetDatabase.DeleteAsset(ProbePath);
            }
        }
    }
}

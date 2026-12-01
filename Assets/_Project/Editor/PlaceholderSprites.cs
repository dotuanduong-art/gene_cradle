using System.IO;
using UnityEngine;

namespace Gene.Editor
{
    /// <summary>Geometric placeholder sprites (Art/_Placeholder/PH_*): an ellipse or rectangle in a palette colour, danger red on spikes and the front end.</summary>
    public static class PlaceholderSprites
    {
        public static readonly Color32 Danger = new(0xD9, 0x43, 0x4B, 0xFF);
        private static readonly Color32 Eye = new(0x10, 0x1E, 0x2B, 0xFF);

        /// <summary>Writes the PNG (y = 0 is the bottom row). Spikes: the top two rows every third column; front: the two rightmost columns;
        /// eyes: dark pixels spread along the row a quarter down from the top.</summary>
        public static void Write(string path, int width, int height, bool ellipse, Color32 body, bool topSpikes, bool front, int eyes = 0)
        {
            var pixels = new Color32[width * height];
            for (var y = 0; y < height; y++)
                for (var x = 0; x < width; x++)
                {
                    var dx = (x + 0.5f - width / 2f) / (width / 2f);
                    var dy = (y + 0.5f - height / 2f) / (height / 2f);
                    if (ellipse && dx * dx + dy * dy > 1f) continue;
                    var danger = (topSpikes && y >= height - 2 && x % 3 == 1) || (front && x >= width - 2);
                    pixels[y * width + x] = danger ? Danger : body;
                }

            for (var i = 0; i < eyes; i++)
                pixels[(height * 3 / 4) * width + width * (i + 1) / (eyes + 1)] = Eye;

            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
        }
    }
}

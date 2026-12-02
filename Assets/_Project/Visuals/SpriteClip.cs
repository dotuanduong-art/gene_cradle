using System;
using UnityEngine;

namespace Gene.Visuals
{
    [Serializable]
    public sealed class SpriteClip
    {
        public string Name;
        public Sprite[] Frames;
        public float Fps;
        public bool Loop;
    }
}

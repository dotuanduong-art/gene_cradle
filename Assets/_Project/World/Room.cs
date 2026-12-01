using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gene.World
{
    /// <summary>
    /// One per room scene (Room_&lt;Vùng&gt;_&lt;số&gt;, TDD §7). Its BoxCollider2D (trigger) is the camera bounds.
    /// Rooms are separate coordinate spaces; MapPosition places the bounds on the chapter map.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class Room : MonoBehaviour
    {
        [SerializeField] private string _region;
        [SerializeField] private Vector2 _mapPosition;
        [Tooltip("Global 2D light colour in this room (region palette, LDD §9). Visual, not a balance number.")]
        [SerializeField] private Color _ambient = Color.white;

        /// <summary>The scene name.</summary>
        public string Id => gameObject.scene.name;
        /// <summary>Region Id as in Kinh tế vùng.csv (v1…v5).</summary>
        public string Region => _region;
        /// <summary>Map position of the bounds' bottom-left corner, in units.</summary>
        public Vector2 MapPosition => _mapPosition;
        public Color Ambient => _ambient;
        public BoxCollider2D Bounds => GetComponent<BoxCollider2D>();

        /// <summary>Every T in this room's scene, inactive ones included.</summary>
        public IEnumerable<T> FindAll<T>() where T : Component =>
            gameObject.scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true));
    }
}

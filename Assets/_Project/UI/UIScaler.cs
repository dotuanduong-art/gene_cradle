using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>Keeps the shared PanelSettings at an integer scale so UI pixels line up with the 640x360 game pixels.</summary>
    public sealed class UIScaler : MonoBehaviour
    {
        public const int ReferenceWidth = 640;
        public const int ReferenceHeight = 360;

        [SerializeField] private PanelSettings _panelSettings;

        private Vector2Int _lastScreen;

        /// <summary>Largest whole number of reference screens that fits, at least 1.</summary>
        public static int Factor(int width, int height) =>
            Mathf.Max(1, Mathf.Min(width / ReferenceWidth, height / ReferenceHeight));

        private void Update()
        {
            var size = new Vector2Int(Screen.width, Screen.height);
            if (size == _lastScreen) return;
            _lastScreen = size;
            _panelSettings.scale = Factor(size.x, size.y);
        }
    }
}

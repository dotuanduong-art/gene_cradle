using UnityEngine;
using UnityEngine.UIElements;

namespace Gene.UI
{
    /// <summary>A 1 px circle outline that drains clockwise from the top; the HUD oxygen ring around the player (position set by the HUD).</summary>
    public sealed class RingElement : VisualElement
    {
        private float _fraction = 1f;
        private Color _color = Color.white;

        public RingElement()
        {
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        public void Set(float fraction, Color color)
        {
            if (Mathf.Approximately(fraction, _fraction) && color == _color) return;
            _fraction = fraction;
            _color = color;
            MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext ctx)
        {
            if (_fraction <= 0f) return;
            var painter = ctx.painter2D;
            var size = contentRect.size;
            painter.lineWidth = 1f;
            painter.strokeColor = _color;
            painter.BeginPath();
            var end = -90f + 360f * Mathf.Min(_fraction, 0.9999f);
            painter.Arc(size * 0.5f, Mathf.Min(size.x, size.y) * 0.5f - 1f, Angle.Degrees(-90f), Angle.Degrees(end));
            painter.Stroke();
        }
    }
}

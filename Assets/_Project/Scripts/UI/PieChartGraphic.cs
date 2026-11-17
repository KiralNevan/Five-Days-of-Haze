using UnityEngine;
using UnityEngine.UI;

namespace FiveDaysOfHaze.UI
{
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class PieChartGraphic : MaskableGraphic
    {
        private float[] _fractions = new float[0];
        private Color[] _colors = new Color[0];

        public void SetSlices(float[] fractions, Color[] colors)
        {
            _fractions = fractions ?? new float[0];
            _colors = colors ?? new Color[0];
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            Rect rect = GetPixelAdjustedRect();
            var center = new Vector2(rect.x + rect.width * 0.5f, rect.y + rect.height * 0.5f);
            var radius = Mathf.Min(rect.width, rect.height) * 0.5f;
            if (radius <= 0f)
            {
                return;
            }

            var start = 90f;
            for (var i = 0; i < _fractions.Length; i++)
            {
                var fraction = Mathf.Clamp01(_fractions[i]);
                if (fraction <= 0f)
                {
                    continue;
                }

                Color32 color = i < _colors.Length ? _colors[i] : Color.gray;
                var end = start - fraction * 360f;
                var steps = Mathf.Max(2, Mathf.CeilToInt(fraction * 90f));
                var centerIndex = vh.currentVertCount;
                vh.AddVert(center, color, Vector2.zero);

                for (var s = 0; s <= steps; s++)
                {
                    var angle = Mathf.Lerp(start, end, (float)s / steps) * Mathf.Deg2Rad;
                    var point = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    vh.AddVert(point, color, Vector2.zero);
                }

                for (var s = 0; s < steps; s++)
                {
                    vh.AddTriangle(centerIndex, centerIndex + 1 + s, centerIndex + 2 + s);
                }

                start = end;
            }
        }
    }
}

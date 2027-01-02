using UnityEngine;
using UnityEngine.UI;

namespace Ilhado
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class AuroraWave : MaskableGraphic
    {
        const int points = 96;
        const float thickness = 2.4f;

        readonly Vector2[] line = new Vector2[points];
        float strength;
        float bend;
        float clock;

        public void Show(float signal, float offset, float dt)
        {
            strength = signal;
            bend = offset;
            clock += dt;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();
            Rect box = rectTransform.rect;
            float clean = Mathf.InverseLerp(0.28f, 0.95f, strength);
            float half = box.height * 0.5f - thickness;
            float waves = 3f + Mathf.Clamp(bend, -0.4f, 0.4f) * 5f;
            for (int i = 0; i < points; i++)
            {
                float t = i / (points - 1f);
                float smooth = Mathf.Sin((t * waves - clock * 1.1f) * Mathf.PI * 2f) * 0.72f;
                float rough = Mathf.PerlinNoise(i * 0.61f, clock * 23f) * 2f - 1f + (Mathf.PerlinNoise(i * 0.17f + 40f, clock * 9f) - 0.5f) * 0.8f;
                float taper = Mathf.Clamp01(Mathf.Min(t, 1f - t) * 9f);
                float y = Mathf.Clamp(Mathf.Lerp(rough * 0.62f, smooth, clean), -1f, 1f) * half * taper;
                line[i] = new Vector2(box.xMin + t * box.width, box.center.y + y);
            }
            for (int i = 0; i < points; i++)
            {
                Vector2 way = line[Mathf.Min(i + 1, points - 1)] - line[Mathf.Max(i - 1, 0)];
                Vector2 side = new Vector2(-way.y, way.x).normalized * (thickness * 0.5f);
                helper.AddVert(line[i] + side, color, Vector2.zero);
                helper.AddVert(line[i] - side, color, Vector2.zero);
                if (i == 0) continue;
                int at = i * 2;
                helper.AddTriangle(at - 2, at, at - 1);
                helper.AddTriangle(at, at + 1, at - 1);
            }
        }
    }
}

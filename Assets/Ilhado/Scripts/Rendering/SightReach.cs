using UnityEngine;

namespace Ilhado
{
    public sealed class SightReach
    {
        const float closedDark = 0.72f;
        const float fogOpaque = 2.7f;
        const float closedFloor = 95f;
        const float zoomFloor = 0.02f;

        static readonly float[] bodyReach = { 125f, 170f, 230f, 320f, 420f };
        static readonly float[] itemReach = { 55f, 80f, 105f, 140f, 190f };

        static readonly float[] itemShade = { 12f, 18f, 26f, 40f, 60f };

        readonly float[] reaches = new float[32];
        readonly float[] shades = new float[32];

        Camera adapted;
        float openFar;
        float lastBody;
        float lastItem;

        public bool suspended;
        public float detail { get; private set; } = 1f;

        public void Adapt(Camera view)
        {
            if (view != adapted)
            {
                adapted = view;
                openFar = view.farClipPlane;
                view.layerCullSpherical = true;
                lastBody = lastItem = -1f;
            }
            float zoom = Mathf.Tan(GameSettings.fieldOfView * 0.5f * Mathf.Deg2Rad) / Mathf.Max(zoomFloor, Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad));
            float gain = suspended ? 100f : Mathf.Max(1f, zoom);
            int level = GraphicsOptions.view.value;
            detail = Mathf.Max(1f, zoom) * Mathf.Clamp(GraphicsOptions.viewBias * 0.5f, 0.5f, 1.5f);
            Limit(view, Mathf.Min(bodyReach[level] * gain, openFar), Mathf.Min(itemReach[level] * gain, openFar));
            float far = suspended ? openFar : FarFor(view.transform.position);
            if (Mathf.Abs(view.farClipPlane - far) > 0.5f) view.farClipPlane = far;
        }

        float FarFor(Vector3 eye)
        {
            if (!RenderSettings.fog || !Deadzone.exists || !DeadzoneAtmosphere.enclosed && Deadzone.DarknessAt(eye) < closedDark) return openFar;
            return Mathf.Min(openFar, Mathf.Max(closedFloor, fogOpaque / Mathf.Max(0.0001f, RenderSettings.fogDensity)));
        }

        public void Shade(Light sun)
        {
            if (sun == null) return;
            shades[Layers.item] = suspended ? 0f : itemShade[GraphicsOptions.shadows.value];
            sun.layerShadowCullDistances = shades;
        }

        void Limit(Camera view, float body, float item)
        {
            if (Mathf.Abs(body - lastBody) < 1f && Mathf.Abs(item - lastItem) < 1f) return;
            lastBody = body;
            lastItem = item;
            reaches[Layers.enemy] = body;
            reaches[Layers.item] = item;
            view.layerCullDistances = reaches;
        }
    }
}

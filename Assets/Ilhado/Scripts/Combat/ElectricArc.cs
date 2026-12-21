using UnityEngine;

namespace Ilhado
{
    public class ElectricArc : MonoBehaviour, IPoolable
    {
        const int capacity = 22;
        const int twigCapacity = 6;

        public LineRenderer glow;
        public LineRenderer core;
        public LineRenderer twig;
        public float glowWidth = 0.17f;
        public float coreWidth = 0.035f;
        public float glowPixels = 6f;
        public float corePixels = 1.7f;
        public float roughness = 0.13f;
        public float maxOffset = 0.42f;
        public float refresh = 0.038f;
        public int fallbackRenderHeight = 540;

        readonly Vector3[] points = new Vector3[capacity];
        readonly Vector3[] twigPoints = new Vector3[twigCapacity];
        Vector3 start;
        Vector3 finish;
        float width = 1f;
        float lifetime = 0.25f;
        float elapsed;
        float nextShape;
        int count;
        bool active;
        bool beam;

        public void OnSpawned() => SetVisible(false);

        public void OnDespawned() => SetVisible(false);

        public void Beam(Vector3 from, Vector3 to, Color color, float seconds)
        {
            beam = true;
            Begin(from, to, color, 0.75f, seconds);
        }

        public void Strike(Vector3 from, Vector3 to, Color color, float scale, float seconds)
        {
            beam = false;
            Begin(from, to, color, scale, seconds);
        }

        void Begin(Vector3 from, Vector3 to, Color color, float scale, float seconds)
        {
            start = from;
            finish = to;
            width = scale;
            lifetime = Mathf.Max(0.05f, seconds);
            elapsed = 0f;
            nextShape = 0f;
            active = true;
            Tint(glow, color, 0.85f);
            Tint(core, Color.Lerp(color, Color.white, 0.75f), 1f);
            Tint(twig, Color.Lerp(color, Color.white, 0.3f), 0.9f);
            Shape();
            SetVisible(true);
        }

        static void Tint(LineRenderer line, Color color, float alpha)
        {
            color.a = alpha;
            line.startColor = color;
            line.endColor = color;
        }

        void SetVisible(bool visible)
        {
            active = visible;
            glow.enabled = visible;
            core.enabled = visible;
            twig.enabled = visible;
        }

        void LateUpdate()
        {
            if (!active) return;
            elapsed += Time.deltaTime;
            if (elapsed >= lifetime)
            {
                Pools.Despawn(gameObject);
                return;
            }
            if (elapsed >= nextShape) Shape();
            float fade = 1f - elapsed / lifetime;
            float flicker = Random.Range(0.75f, 1.15f) * Mathf.Sqrt(fade);
            Width(glow, glowWidth * width, glowPixels, flicker, points[0], points[count - 1]);
            Width(core, coreWidth * width, corePixels, Mathf.Sqrt(fade), points[0], points[count - 1]);
            Width(twig, coreWidth * width * 0.8f, corePixels, flicker, twigPoints[0], twigPoints[0]);
            twig.endWidth = 0f;
        }

        void Shape()
        {
            nextShape = elapsed + refresh;
            Vector3 along = finish - start;
            float length = along.magnitude;
            if (length < 0.01f) return;
            ShotPattern.Basis(along / length, out Vector3 right, out Vector3 up);
            count = Mathf.Clamp(Mathf.RoundToInt(length * 2.2f) + 3, 6, capacity);
            float reach = Mathf.Min(maxOffset, length * roughness) * (beam ? 0.3f : 1f);
            Vector2 drift = Random.insideUnitCircle * (reach * 0.7f);
            for (int i = 0; i < count; i++)
            {
                float t = i / (count - 1f);
                float swell = i == 0 || i == count - 1 ? 0f : Mathf.Sin(t * Mathf.PI);
                Vector2 kink = Random.insideUnitCircle * (reach * 0.6f);
                points[i] = start + along * t + (right * (drift.x + kink.x) + up * (drift.y + kink.y)) * (beam ? swell * Mathf.Min(1f, t * length * 0.14f) : Mathf.Sqrt(swell));
            }
            glow.positionCount = count;
            core.positionCount = count;
            glow.SetPositions(points);
            core.SetPositions(points);
            Vector3 root = points[Random.Range(1, count - 1)];
            Vector3 heading = (along / length + (right * Random.Range(-1f, 1f) + up * Random.Range(-1f, 1f)) * 0.9f).normalized;
            float twigLength = Random.Range(0.35f, 0.9f);
            for (int i = 0; i < twigCapacity; i++) twigPoints[i] = root + heading * (twigLength * i / (twigCapacity - 1f)) + Random.insideUnitSphere * (i == 0 ? 0f : 0.07f);
            twig.positionCount = twigCapacity;
            twig.SetPositions(twigPoints);
        }

        void Width(LineRenderer line, float size, float pixels, float strength, Vector3 tail, Vector3 head)
        {
            line.startWidth = Mathf.Max(beam ? size * 0.12f : size, Pixel(tail) * pixels) * strength;
            line.endWidth = Mathf.Max(size, Pixel(head) * pixels) * strength;
        }

        float Pixel(Vector3 point)
        {
            PlayerAgent player = Game.localPlayer;
            Camera view = player != null && player.cameraRig != null ? player.cameraRig.worldCamera : null;
            if (view == null) return 0f;
            int height = Game.pixels != null && Game.pixels.renderHeight > 1 ? Game.pixels.renderHeight : fallbackRenderHeight;
            return Vector3.Distance(view.transform.position, point) * 2f * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) / height;
        }
    }
}

using UnityEngine;

namespace Ilhado
{
    [RequireComponent(typeof(LineRenderer))]
    public class Tracer : MonoBehaviour, IPoolable
    {
        const int capacity = 32;

        public LineRenderer line;
        public LineRenderer core;
        public LineRenderer spark;
        public float lifetime = 0.07f;
        public float width = 0.022f;
        public float coreWidth = 0.008f;
        public float headWidth = 0.16f;
        public float headLength = 1.1f;
        public float minPixelWidth = 7f;
        public float coreMinPixel = 3.2f;
        public float headMinPixel = 6f;
        public float headMaxPixel = 16f;
        public float headFadeDistance = 4f;
        public float glowIntensity = 1f;
        public float coreIntensity = 1f;
        public float tailTravel = 0.7f;
        public float collapseTime = 0.09f;
        public float cornerAngle = 1.5f;
        public float orphanTimeout = 1.5f;
        public int fallbackRenderHeight = 540;
        public bool steady;

        readonly Vector3[] points = new Vector3[capacity];
        readonly Vector3[] drawn = new Vector3[capacity];
        readonly GradientColorKey[] colorKeys = new GradientColorKey[4];
        readonly GradientAlphaKey[] alphaKeys = new GradientAlphaKey[4];
        Gradient glowGradient;
        Gradient coreGradient;
        Gradient headGradient;
        int count;
        Color tint;
        float trailLength;
        float thickness = 1f;
        float brightness = 1f;
        float emphasis = 1f;
        bool flare = true;
        float activeLifetime = 0.07f;
        float elapsed;
        float collapse;
        float idle;
        bool trail;
        bool ending;
        bool showing;
        Vector3 staticFrom;
        Vector3 staticTo;
        Vector3 travel = Vector3.forward;
        bool painted;
        Color paintedTint;
        float paintedBrightness;
        bool viewing;
        Vector3 eye;
        float slope;
        int screenHeight = 1;

        void Awake()
        {
            if (line == null) line = GetComponent<LineRenderer>();
            glowGradient = new Gradient();
            coreGradient = new Gradient();
            headGradient = new Gradient();
            Prepare(line);
            Prepare(core);
            Prepare(spark);
        }

        static void Prepare(LineRenderer renderer)
        {
            if (renderer == null) return;
            if (!renderer.useWorldSpace) renderer.useWorldSpace = true;
            if (renderer.positionCount != 0) renderer.positionCount = 0;
            if (renderer.enabled) renderer.enabled = false;
        }

        public void OnSpawned()
        {
            ResetState();
        }

        public void OnDespawned()
        {
            ResetState();
        }

        public void Show(Vector3 from, Vector3 to, Color color)
        {
            if (line == null) return;
            ResetState();
            activeLifetime = lifetime;
            StartStatic(from, to, color, 1f);
        }

        public void Beam(Vector3 from, Vector3 to, Color color, float widthScale, float strength, float seconds)
        {
            if (line == null) return;
            ResetState();
            thickness = Mathf.Max(0.2f, widthScale);
            activeLifetime = Mathf.Max(0.02f, seconds);
            StartStatic(from, to, color, Mathf.Clamp01(strength));
        }

        void StartStatic(Vector3 from, Vector3 to, Color color, float strength)
        {
            staticFrom = from;
            staticTo = to;
            tint = color;
            brightness = strength;
            flare = false;
            showing = true;
            ApplyColor();
            line.positionCount = 2;
            line.enabled = true;
            if (core != null)
            {
                core.positionCount = 2;
                core.enabled = true;
            }
            DrawStatic(0f);
        }

        public void Begin(Vector3 start, Color color, float length, float widthScale)
        {
            Begin(start, color, length, widthScale, 1f, true);
        }

        public void Begin(Vector3 start, Color color, float length, float widthScale, float strength, bool hotHead)
        {
            if (line == null) return;
            ResetState();
            tint = color;
            trailLength = Mathf.Max(0.5f, length);
            thickness = Mathf.Max(0.2f, widthScale);
            brightness = Mathf.Clamp01(strength);
            flare = hotHead && spark != null;
            trail = true;
            showing = true;
            points[0] = start;
            count = 1;
            ApplyColor();
        }

        public void Emphasize(float amount)
        {
            emphasis = Mathf.Max(0.5f, amount);
        }

        public void Advance(Vector3 head)
        {
            if (!trail) return;
            idle = 0f;
            if (count < 2)
            {
                Push(head);
                return;
            }
            Vector3 anchor = points[count - 2];
            Vector3 current = points[count - 1];
            Vector3 previousSegment = current - anchor;
            Vector3 nextSegment = head - current;
            if (previousSegment.sqrMagnitude > 0.0001f && nextSegment.sqrMagnitude > 0.0001f && Vector3.Angle(previousSegment, nextSegment) > cornerAngle) Push(head);
            else points[count - 1] = head;
        }

        public void Corner(Vector3 point)
        {
            if (!trail) return;
            idle = 0f;
            if (count > 0 && (points[count - 1] - point).sqrMagnitude < 0.0001f) return;
            Push(point);
        }

        public void End(Vector3 head)
        {
            if (!trail)
            {
                Pools.Despawn(gameObject);
                return;
            }
            Advance(head);
            ending = true;
            collapse = 0f;
        }

        void Push(Vector3 point)
        {
            if (count >= capacity)
            {
                for (int i = 1; i < capacity; i++) points[i - 1] = points[i];
                count = capacity - 1;
            }
            points[count++] = point;
        }

        void ResetState()
        {
            count = 0;
            elapsed = 0f;
            collapse = 0f;
            idle = 0f;
            trail = false;
            ending = false;
            showing = false;
            thickness = 1f;
            brightness = 1f;
            emphasis = 1f;
            flare = true;
            Prepare(line);
            Prepare(core);
            Prepare(spark);
        }

        void ApplyColor()
        {
            if (painted && paintedTint.Equals(tint) && paintedBrightness == brightness) return;
            painted = true;
            paintedTint = tint;
            paintedBrightness = brightness;
            Color glow = Vivid(tint);
            Color deep = new Color(glow.r, glow.g * 0.55f, glow.b * 0.4f, 1f);
            Color hot = Color.Lerp(glow, Color.white, 0.35f);
            float a = brightness;
            if (steady)
            {
                Color pale = Color.Lerp(tint, Color.white, 0.72f);
                SetGradient(glowGradient, tint, tint, tint, tint, 0.5f * a, 0.62f * a, 0.8f * a, a);
                line.colorGradient = glowGradient;
                if (core == null) return;
                SetGradient(coreGradient, pale, pale, pale, Color.white, 0.75f * a, 0.9f * a, a, a);
                core.colorGradient = coreGradient;
                return;
            }
            SetGradient(glowGradient, deep, deep, glow, glow, 0f, 0.5f * a * glowIntensity, 0.85f * a * glowIntensity, a * glowIntensity);
            line.colorGradient = glowGradient;
            if (core != null)
            {
                SetGradient(coreGradient, deep, glow, glow, hot, 0f, 0.75f * a * coreIntensity, a * coreIntensity, a * coreIntensity);
                core.colorGradient = coreGradient;
            }
            if (spark != null)
            {
                SetGradient(headGradient, glow, hot, Color.white, Color.white, 0f, 0.6f * a, a, a);
                spark.colorGradient = headGradient;
            }
        }

        void SetGradient(
            Gradient gradient,
            Color tail,
            Color early,
            Color late,
            Color front,
            float tailAlpha,
            float earlyAlpha,
            float lateAlpha,
            float frontAlpha
        )
        {
            colorKeys[0] = new GradientColorKey(tail, 0f);
            colorKeys[1] = new GradientColorKey(early, 0.25f);
            colorKeys[2] = new GradientColorKey(late, 0.7f);
            colorKeys[3] = new GradientColorKey(front, 1f);
            alphaKeys[0] = new GradientAlphaKey(tailAlpha, 0f);
            alphaKeys[1] = new GradientAlphaKey(earlyAlpha, 0.25f);
            alphaKeys[2] = new GradientAlphaKey(lateAlpha, 0.7f);
            alphaKeys[3] = new GradientAlphaKey(frontAlpha, 1f);
            gradient.SetKeys(colorKeys, alphaKeys);
        }

        static Color Vivid(Color color)
        {
            float gray = (color.r + color.g + color.b) / 3f;
            Color vivid = new Color(gray + (color.r - gray) * 1.8f, gray + (color.g - gray) * 1.8f, gray + (color.b - gray) * 1.8f, 1f);
            float peak = Mathf.Max(vivid.r, Mathf.Max(vivid.g, vivid.b));
            if (peak > 0.001f) vivid *= 1f / peak;
            if (vivid.r >= vivid.g && vivid.r >= vivid.b) vivid.g *= 0.82f;
            vivid.r = Mathf.Clamp01(vivid.r);
            vivid.g = Mathf.Clamp01(vivid.g);
            vivid.b = Mathf.Clamp01(vivid.b);
            vivid.a = 1f;
            return vivid;
        }

        void LateUpdate()
        {
            if (!showing || line == null) return;
            float dt = Time.deltaTime;
            if (!trail)
            {
                elapsed += dt;
                if (elapsed >= activeLifetime)
                {
                    Pools.Despawn(gameObject);
                    return;
                }
                DrawStatic(elapsed / Mathf.Max(0.001f, activeLifetime));
                return;
            }
            float length = trailLength;
            float fade = 1f;
            if (ending)
            {
                collapse += dt;
                float remaining = 1f - collapse / Mathf.Max(0.001f, collapseTime);
                if (remaining <= 0f)
                {
                    Pools.Despawn(gameObject);
                    return;
                }
                length *= remaining;
                fade = remaining;
            }
            else
            {
                idle += dt;
                if (idle > orphanTimeout)
                {
                    Pools.Despawn(gameObject);
                    return;
                }
            }
            DrawTrail(length, fade);
        }

        void DrawStatic(float t)
        {
            float tail = t * tailTravel;
            float shrink = 1f - t;
            Vector3 from = Vector3.Lerp(staticFrom, staticTo, tail);
            Look();
            if (line.positionCount != 2) line.positionCount = 2;
            line.SetPosition(0, from);
            line.SetPosition(1, staticTo);
            Widths(from, staticTo, width * thickness, minPixelWidth, out float startWidth, out float endWidth);
            line.startWidth = startWidth * shrink;
            line.endWidth = endWidth * shrink;
            if (core == null) return;
            if (core.positionCount != 2) core.positionCount = 2;
            core.SetPosition(0, from);
            core.SetPosition(1, staticTo);
            Widths(from, staticTo, coreWidth * thickness, coreMinPixel, out startWidth, out endWidth);
            core.startWidth = startWidth * shrink;
            core.endWidth = endWidth * shrink;
        }

        void DrawTrail(float length, float fade)
        {
            if (count < 2)
            {
                Hide();
                return;
            }
            int n = 0;
            drawn[n++] = points[count - 1];
            float remaining = length;
            for (int i = count - 1; i > 0 && remaining > 0f && n < capacity; i--)
            {
                Vector3 a = points[i];
                Vector3 b = points[i - 1];
                float segment = Vector3.Distance(a, b);
                if (segment >= remaining)
                {
                    drawn[n++] = segment > 0.0001f ? Vector3.Lerp(a, b, remaining / segment) : b;
                    remaining = 0f;
                    break;
                }
                drawn[n++] = b;
                remaining -= segment;
            }
            if (n < 2 || (drawn[0] - drawn[n - 1]).sqrMagnitude < 0.0004f)
            {
                Hide();
                return;
            }
            Vector3 front = drawn[0];
            Vector3 back = drawn[1];
            Vector3 tail = drawn[n - 1];
            Vector3 direction = front - back;
            if (direction.sqrMagnitude > 0.000001f) travel = direction.normalized;
            System.Array.Reverse(drawn, 0, n);
            Look();
            if (line.positionCount != n) line.positionCount = n;
            line.SetPositions(drawn);
            float pixels = Mathf.Lerp(0.85f, 1.25f, Mathf.InverseLerp(0.9f, 1.9f, thickness)) * emphasis;
            Widths(tail, front, width * thickness, minPixelWidth * pixels * Mathf.Lerp(0.7f, 1f, brightness), out float startWidth, out float endWidth);
            line.startWidth = startWidth * 0.45f * fade;
            line.endWidth = endWidth * fade;
            if (!line.enabled) line.enabled = true;
            if (core != null)
            {
                if (core.positionCount != n) core.positionCount = n;
                core.SetPositions(drawn);
                Widths(tail, front, coreWidth * thickness, coreMinPixel * pixels, out startWidth, out endWidth);
                core.startWidth = startWidth * 0.55f * fade;
                core.endWidth = endWidth * fade;
                if (!core.enabled) core.enabled = true;
            }
            DrawHead(front, fade);
        }

        void DrawHead(Vector3 front, float fade)
        {
            if (spark == null) return;
            if (!flare)
            {
                if (spark.enabled) spark.enabled = false;
                return;
            }
            float distance = viewing ? Vector3.Distance(eye, front) : 10f;
            float near = Mathf.Clamp01((distance - 0.8f) / Mathf.Max(0.1f, headFadeDistance));
            if (near <= 0.01f)
            {
                if (spark.enabled) spark.enabled = false;
                return;
            }
            float pixel = PixelSize(distance);
            float size = Mathf.Clamp(headWidth * thickness, pixel * headMinPixel, pixel * headMaxPixel) * near * Mathf.Lerp(1f, 1.5f, 1f - fade);
            float stretch = Mathf.Max(size * 1.2f, headLength * Mathf.Lerp(0.6f, 1f, thickness * 0.5f));
            if (spark.positionCount != 2) spark.positionCount = 2;
            spark.SetPosition(0, front - travel * stretch);
            spark.SetPosition(1, front + travel * size * 0.35f);
            spark.startWidth = size * 0.55f;
            spark.endWidth = size;
            if (!spark.enabled) spark.enabled = true;
        }

        void Hide()
        {
            if (line.enabled) line.enabled = false;
            if (core != null && core.enabled) core.enabled = false;
            if (spark != null && spark.enabled) spark.enabled = false;
        }

        void Look()
        {
            PlayerAgent player = Game.localPlayer;
            Camera view = player != null && player.cameraRig != null ? player.cameraRig.worldCamera : null;
            viewing = view != null;
            if (!viewing) return;
            eye = view.transform.position;
            slope = Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            screenHeight = Mathf.Max(1, Game.pixels != null && Game.pixels.renderHeight > 1 ? Game.pixels.renderHeight : fallbackRenderHeight);
        }

        float PixelSize(float distance) => viewing ? distance * 2f * slope / screenHeight : 0.002f * distance;

        void Widths(Vector3 tail, Vector3 front, float baseWidth, float minPixels, out float startWidth, out float endWidth)
        {
            startWidth = baseWidth * 0.5f;
            endWidth = baseWidth;
            if (!viewing) return;
            startWidth = Mathf.Max(startWidth, PixelSize(Vector3.Distance(eye, tail)) * minPixels * 0.75f);
            endWidth = Mathf.Max(endWidth, PixelSize(Vector3.Distance(eye, front)) * minPixels);
        }
    }
}

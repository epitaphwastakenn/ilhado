using UnityEngine;

namespace Ilhado
{
    public class BladeGlow : MonoBehaviour
    {
        public Transform core;
        public MeshRenderer coreBody;
        public LineRenderer halo;
        public LineRenderer haze;
        public Light lamp;
        public ParticleSystem motes;
        public SoundLoop hum;
        public float from = 0.14f;
        public float to = 0.99f;
        public float haloWidth = 0.12f;
        public float hazeWidth = 0.34f;
        public float brightness = 1.6f;
        public float openTime = 0.16f;
        public bool extends = true;

        float extent;
        float power;
        bool lit;
        bool shown = true;

        public void Light(bool on) => lit = on;

        public virtual void Snap()
        {
            extent = 0f;
            power = 0f;
        }

        public virtual void Dress(int layer, bool view)
        {
            foreach (Transform part in GetComponentsInChildren<Transform>(true)) part.gameObject.layer = layer;
            if (view) brightness *= 0.6f;
            Round(halo);
            Round(haze);
        }

        public virtual void Step(bool visible, float effort, float dt)
        {
            if (shown != visible)
            {
                shown = visible;
                if (coreBody != null) coreBody.enabled = visible;
                if (halo != null) halo.enabled = visible;
                if (haze != null) haze.enabled = visible;
                if (motes != null) motes.gameObject.SetActive(visible);
            }
            extent = extends ? Mathf.MoveTowards(extent, lit ? 1f : 0f, dt / Mathf.Max(0.01f, openTime)) : 1f;
            power = Mathf.MoveTowards(power, lit ? 1f : 0f, dt * 5f);
            float flicker = 0.94f + 0.06f * Mathf.PerlinNoise(Time.time * 21f, 0.3f);
            float strength = power * flicker * (1f + effort * 0.35f);
            if (lamp != null)
            {
                lamp.enabled = visible && power > 0.01f;
                lamp.intensity = brightness * strength;
            }
            if (hum != null) hum.Set(lit && visible && power > 0.05f, 0.5f + effort * 0.4f, 1f + effort * 0.32f);
            if (!visible) return;
            if (core != null && extends) core.localScale = new Vector3(1f, Mathf.Max(0.001f, extent), 1f);
            float end = Mathf.Lerp(from, to, extent);
            Stretch(halo, end, haloWidth * strength);
            Stretch(haze, end, hazeWidth * strength);
        }

        public const int stops = 8;

        static readonly float[] marks = { 0f, 0.02f, 0.05f, 0.09f, 0.88f, 0.94f, 0.98f, 1f };
        static readonly float[] widths = { 0.1f, 0.55f, 0.86f, 1f, 1f, 0.84f, 0.5f, 0.08f };

        public static float Stops(int index) => marks[index];

        static void Round(LineRenderer line)
        {
            if (line == null) return;
            line.positionCount = stops;
            var shape = new Keyframe[stops];
            for (int i = 0; i < stops; i++) shape[i] = new Keyframe(marks[i], widths[i]);
            var curve = new AnimationCurve(shape);
            for (int i = 0; i < stops; i++) curve.SmoothTangents(i, 0f);
            line.widthCurve = curve;
        }

        void Stretch(LineRenderer line, float end, float width)
        {
            if (line == null) return;
            float low = from - width * 0.2f;
            float high = end + width * 0.32f;
            for (int i = 0; i < stops; i++) line.SetPosition(i, new Vector3(0f, Mathf.Lerp(low, high, Stops(i)), 0f));
            line.widthMultiplier = width;
        }
    }
}

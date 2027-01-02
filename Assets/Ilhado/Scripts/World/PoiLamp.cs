using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class PoiLamp : MonoBehaviour
    {
        public Light lamp;
        public Renderer glow;
        public ParticleSystem flame;
        public bool nightOnly = true;
        public float flicker;
        public float blinkInterval;
        public Transform spinner;
        public float spinSpeed;

        static readonly List<PoiLamp> placed = new List<PoiLamp>();

        Light[] lights = new Light[0];
        LampShade[] shades = new LampShade[0];
        float[] baseIntensities = new float[0];
        float[] baseRanges = new float[0];
        float offset;
        const float dayShare = 0.4f;
        float checkTimer;
        bool lit = true;
        bool near = true;
        bool busy;
        const float reach = 110f;
        const float roomReach = 52f;
        const float fadeSpan = 12f;
        const float earlier = 8f;
        const float hallStrength = 3.4f;
        const float lensRoom = 2.2f;
        const float smokeReach = 60f;
        bool blinkOn = true;
        bool local;

        void Awake()
        {
            lights = GetComponentsInChildren<Light>(true);
            baseIntensities = new float[lights.Length];
            baseRanges = new float[lights.Length];
            shades = new LampShade[lights.Length];
            bool render = SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;
            for (int i = 0; i < lights.Length; i++)
            {
                baseIntensities[i] = lights[i].intensity;
                baseRanges[i] = lights[i].range;
                if (!render) continue;
                shades[i] = LampShade.Of(lights[i]);
                if (spinner == null) continue;
                shades[i].nearPlane = lensRoom;
                shades[i].beacon = true;
            }
            Vector3 position = transform.position;
            offset = Mathf.Abs(position.x * 0.37f + position.z * 0.71f) % 10f;
            if (render)
            {
                if (flame != null) FlameReach.Add(flame);
                return;
            }
            for (int i = 0; i < lights.Length; i++) lights[i].enabled = false;
            if (flame != null) flame.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            enabled = false;
        }

        public void Belong(float strength, float range)
        {
            local = true;
            for (int i = 0; i < lights.Length; i++)
            {
                baseIntensities[i] = strength > 0f ? strength : baseIntensities[i] * hallStrength;
                if (range > 0f) baseRanges[i] = range;
            }
        }

        void OnEnable() => placed.Add(this);

        void OnDisable() => placed.Remove(this);

        public static void TickAll(float step)
        {
            DayNightCycle cycle = Game.dayNight;
            bool night = cycle != null && cycle.nightBlend > 0.3f;
            float gloom = Weather.gloom;
            float glow = cycle != null ? Mathf.Lerp(dayShare, 1f, Mathf.Max(cycle.nightBlend, Mathf.Max(cycle.caveDarkness, gloom))) : 1f;
            for (int i = 0; i < placed.Count; i++) placed[i].Tick(step, night, gloom, glow);
        }

        void Tick(float step, bool night, float gloom, float glowing)
        {
            checkTimer -= step;
            if (checkTimer <= 0f)
            {
                checkTimer = 0.5f;
                SetLit(!nightOnly || night || gloom > 0.34f + offset * 0.02f);
                SetNear(Near());
                busy = lit && (near || blinkInterval > 0f);
                for (int i = 0; i < shades.Length; i++)
                {
                    if (shades[i] == null) continue;
                    shades[i].steadyPower = lit && blinkInterval <= 0f ? baseIntensities[i] * (local ? 1f : glowing) * (1f - flicker * 0.45f) : 0f;
                    shades[i].steadyRange = baseRanges[i];
                }
            }
            if (!busy) return;
            if (spinner != null && spinSpeed != 0f) spinner.Rotate(0f, spinSpeed * step, 0f, Space.World);
            bool show = true;
            if (blinkInterval > 0f) show = Mathf.Repeat(Time.time + offset, blinkInterval) < blinkInterval * 0.5f;
            if (show != blinkOn)
            {
                blinkOn = show;
                if (glow != null) glow.enabled = show;
            }
            if (!near) return;
            float scale = !show ? 0f : local ? 1f : glowing;
            if (local && Game.localPlayer != null) scale *= Mathf.Clamp01((Horizon() - Vector3.Distance(Game.localPlayer.transform.position, transform.position)) / fadeSpan);
            if (flicker > 0f) scale *= 1f - flicker * Mathf.PerlinNoise(Time.time * 8f + offset, offset);
            for (int i = 0; i < lights.Length; i++)
            {
                if (shades[i] != null) shades[i].Shine(baseIntensities[i] * scale, baseRanges[i]);
                else if (lights[i] != null) lights[i].intensity = baseIntensities[i] * scale;
            }
            if (flame != null && shades.Length > 0 && shades[0] != null && shades[0].distance < smokeReach) FxLights.Submit(lights[0].transform.position, shades[0].range * 0.6f, lights[0].color, shades[0].strength * 0.7f);
        }

        float Horizon() => shades.Length == 0 || shades[0] == null ? reach : shades[0].place == FarLamps.pool ? Mathf.Min(reach, FarLamps.swap.y + fadeSpan) : shades[0].sheltered ? roomReach : reach;

        bool Near()
        {
            if (local && Game.localPlayer != null) return (Game.localPlayer.transform.position - transform.position).sqrMagnitude < (Horizon() + earlier) * (Horizon() + earlier);
            if (!nightOnly || spinner != null || Game.localPlayer == null) return true;
            return (Game.localPlayer.transform.position - transform.position).sqrMagnitude < (shades.Length > 0 && shades[0] != null && shades[0].place == FarLamps.pool ? Horizon() * Horizon() : reach * reach);
        }

        void SetNear(bool on)
        {
            if (near == on) return;
            near = on;
            Switch(on && lit);
        }

        void Switch(bool on)
        {
            for (int i = 0; i < lights.Length; i++)
            {
                if (lights[i] == null) continue;
                lights[i].enabled = on;
                if (shades[i] != null) shades[i].enabled = on;
            }
        }

        void SetLit(bool on)
        {
            if (lit == on) return;
            lit = on;
            blinkOn = on;
            Switch(on && near);
            if (glow != null) glow.enabled = on;
            if (flame == null) return;
            if (on) flame.Play(true);
            else flame.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}

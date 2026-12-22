using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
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

        Light[] lights = new Light[0];
        LampShade[] shades = new LampShade[0];
        float[] baseIntensities = new float[0];
        float[] baseRanges = new float[0];
        float offset;
        const float dayShare = 0.4f;
        float checkTimer;
        bool lit = true;
        bool near = true;
        const float reach = 110f;
        const float lensRoom = 2.2f;
        const float smokeReach = 60f;
        bool blinkOn = true;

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
            if (render) return;
            for (int i = 0; i < lights.Length; i++) lights[i].enabled = false;
            if (flame != null) flame.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            enabled = false;
        }

        void Update()
        {
            checkTimer -= Time.deltaTime;
            if (checkTimer <= 0f)
            {
                checkTimer = 0.5f;
                SetLit(!nightOnly || (Game.dayNight != null && Game.dayNight.nightBlend > 0.3f) || Weather.gloom > 0.34f + offset * 0.02f);
                SetNear(Near());
            }
            if (!lit) return;
            if (spinner != null && spinSpeed != 0f) spinner.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
            bool show = true;
            if (blinkInterval > 0f) show = Mathf.Repeat(Time.time + offset, blinkInterval) < blinkInterval * 0.5f;
            if (show != blinkOn)
            {
                blinkOn = show;
                if (glow != null) glow.enabled = show;
            }
            float scale = show ? 1f : 0f;
            if (Game.dayNight != null) scale *= Mathf.Lerp(dayShare, 1f, Mathf.Max(Game.dayNight.nightBlend, Game.dayNight.caveDarkness, Weather.gloom));
            if (flicker > 0f) scale *= 1f - flicker * Mathf.PerlinNoise(Time.time * 8f + offset, offset);
            for (int i = 0; i < lights.Length; i++)
            {
                if (shades[i] != null) shades[i].Shine(baseIntensities[i] * scale, baseRanges[i]);
                else lights[i].intensity = baseIntensities[i] * scale;
            }
            if (flame != null && shades.Length > 0 && shades[0] != null && shades[0].distance < smokeReach) FxLights.Submit(lights[0].transform.position, shades[0].range * 0.6f, lights[0].color, shades[0].strength * 0.7f);
        }

        bool Near()
        {
            if (!nightOnly || spinner != null || Game.localPlayer == null) return true;
            return (Game.localPlayer.transform.position - transform.position).sqrMagnitude < reach * reach;
        }

        void SetNear(bool on)
        {
            if (near == on) return;
            near = on;
            for (int i = 0; i < lights.Length; i++) lights[i].enabled = on && lit;
        }

        void SetLit(bool on)
        {
            if (lit == on) return;
            lit = on;
            blinkOn = on;
            for (int i = 0; i < lights.Length; i++) lights[i].enabled = on && near;
            if (glow != null) glow.enabled = on;
            if (flame == null) return;
            if (on) flame.Play(true);
            else flame.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }
    }
}

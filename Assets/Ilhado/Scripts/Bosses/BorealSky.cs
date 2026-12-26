using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [DefaultExecutionOrder(-144)]
    [NoAutoStaticsCleanup]
    public class BorealSky : MonoBehaviour
    {
        static readonly int exposureId = Shader.PropertyToID("_Exposure");
        static readonly int tintId = Shader.PropertyToID("_SkyTint");
        static readonly int veilId = Shader.PropertyToID("_Veil");
        static readonly int auroraId = Shader.PropertyToID("_Aurora");
        static readonly int eyeId = Shader.PropertyToID("_Eye");
        static readonly int stepsId = Shader.PropertyToID("_Steps");

        static BorealSky current;
        static float wantedDark;
        static float wantedAurora;
        static float fedAt = -10f;
        static Vector3 center;
        static float spinning;
        static int fedFrame = -1;

        public Renderer dome;
        public Color nightSky = new Color(0.12f, 0.2f, 0.34f, 1f);
        public Color nightFog = new Color(0.035f, 0.075f, 0.115f, 1f);
        public Color glowLow = new Color(0.16f, 0.72f, 0.46f, 1f);
        public Color glowHigh = new Color(0.62f, 0.3f, 0.78f, 1f);
        public float reach = 210f;
        public float near = 80f;
        public float sunLeft = 0.1f;
        public float ambientLeft = 0.42f;

        MaterialPropertyBlock block;
        float dark;
        float aurora;
        float spin;

        public static float gloom { get; private set; }
        public static float opening => 1f - gloom * 0.72f;
        public static Color shine { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            current = null;
            wantedDark = 0f;
            wantedAurora = 0f;
            fedAt = -10f;
            gloom = 0f;
            shine = Color.clear;
            spinning = 0f;
            fedFrame = -1;
        }

        public static void Feed(Vector3 place, float darkness, float light, float turning)
        {
            if (!BossFx.canRender) return;
            bool first = Time.frameCount != fedFrame;
            fedFrame = Time.frameCount;
            wantedDark = first ? darkness : Mathf.Max(wantedDark, darkness);
            wantedAurora = first ? light : Mathf.Max(wantedAurora, light);
            center = place;
            spinning = turning;
            fedAt = Time.time;
            if (current != null || darkness <= 0.01f && light <= 0.01f) return;
            StagFx library = StagFx.instance;
            if (library == null || library.sky == null) return;
            current = Instantiate(library.sky);
        }

        void OnDestroy()
        {
            if (current != this) return;
            current = null;
            gloom = 0f;
            shine = Color.clear;
        }

        void Update()
        {
            bool fed = Time.time - fedAt < 0.3f && Game.worldReady;
            float dt = Time.deltaTime;
            Vector3 eye = OrbitalSky.Eye();
            float away = new Vector2(eye.x - center.x, eye.z - center.z).magnitude;
            float share = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(near, reach, away));
            float cave = Game.dayNight != null ? Game.dayNight.caveDarkness : 0f;
            share *= 1f - cave;
            dark = Mathf.MoveTowards(dark, fed ? wantedDark * share : 0f, dt * 0.42f);
            aurora = Mathf.MoveTowards(aurora, fed ? wantedAurora * Mathf.Lerp(0.35f, 1f, share) * (1f - cave) : 0f, dt * 0.5f);
            spin += dt * spinning;
            gloom = dark;
            if (!fed && dark <= 0.001f && aurora <= 0.001f)
            {
                Destroy(gameObject);
                return;
            }
            Dim();
            Paint();
        }

        void Dim()
        {
            float night = Game.dayNight != null ? Game.dayNight.nightBlend : 0f;
            float ambient = Mathf.Lerp(1f, Mathf.Lerp(ambientLeft, 0.9f, night), dark);
            Color tint = Color.Lerp(Color.white, new Color(0.62f, 0.86f, 1.12f, 1f), dark);
            float beat = 0.5f + 0.5f * Mathf.Sin(Time.time * 0.6f);
            Color lift = Color.Lerp(glowLow, glowHigh, beat) * (0.085f * Mathf.Min(1.6f, aurora) * Mathf.Max(dark, night));
            shine = lift.linear * (1.6f * dark);
            RenderSettings.ambientSkyColor = RenderSettings.ambientSkyColor * tint * ambient + lift;
            RenderSettings.ambientEquatorColor = RenderSettings.ambientEquatorColor * tint * ambient + lift * 0.7f;
            RenderSettings.ambientGroundColor = RenderSettings.ambientGroundColor * tint * ambient + lift * 0.4f;
            Color fog = RenderSettings.fogColor;
            RenderSettings.fogColor = Color.Lerp(fog, new Color(Mathf.Min(fog.r, nightFog.r), Mathf.Min(fog.g, nightFog.g), Mathf.Min(fog.b, nightFog.b), 1f) + lift * 0.5f, dark * 0.9f);
            Light sun = RenderSettings.sun;
            if (sun != null) sun.intensity *= Mathf.Lerp(1f, Mathf.Lerp(sunLeft, 0.7f, night), dark);
            Material sky = RenderSettings.skybox;
            if (sky == null) return;
            if (sky.HasProperty(exposureId)) sky.SetFloat(exposureId, sky.GetFloat(exposureId) * Mathf.Lerp(1f, Mathf.Lerp(0.25f, 0.85f, night), dark));
            if (sky.HasProperty(tintId)) sky.SetColor(tintId, Color.Lerp(sky.GetColor(tintId), nightSky, dark * 0.6f * (1f - night)));
        }

        void Paint()
        {
            if (dome == null) return;
            if (block == null) block = new MaterialPropertyBlock();
            float night = Game.dayNight != null ? Game.dayNight.nightBlend : 0f;
            block.SetFloat(veilId, dark * Mathf.Lerp(0.93f, 0.35f, night));
            block.SetFloat(auroraId, aurora * Mathf.Max(dark, Mathf.Lerp(0.12f, 1f, night)));
            block.SetVector(eyeId, new Vector4(center.x * 0.0015f, center.z * 0.0015f, spin, 0f));
            block.SetFloat(stepsId, GraphicsOptions.effectScale < 0.6f ? 9f : GraphicsOptions.effectScale < 0.9f ? 13f : 18f);
            dome.SetPropertyBlock(block);
            dome.bounds = new Bounds(OrbitalSky.Eye(), Vector3.one * 3000f);
        }
    }
}

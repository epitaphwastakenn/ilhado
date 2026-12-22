using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [DefaultExecutionOrder(-145)]
    [NoAutoStaticsCleanup]
    public class OrbitalSky : MonoBehaviour, IPoolable
    {
        static readonly int exposureId = Shader.PropertyToID("_Exposure");
        static readonly int tintId = Shader.PropertyToID("_SkyTint");
        static readonly int centerId = Shader.PropertyToID("_Center");
        static readonly int stormId = Shader.PropertyToID("_Storm");
        static readonly int glowId = Shader.PropertyToID("_Glow");
        static readonly int shockId = Shader.PropertyToID("_Shock");
        static readonly int boltAId = Shader.PropertyToID("_BoltA");
        static readonly int boltBId = Shader.PropertyToID("_BoltB");
        static readonly int veilId = Shader.PropertyToID("_Veil");
        static readonly int cloudyId = Shader.PropertyToID("_Cloudy");
        static readonly int seedId = Shader.PropertyToID("_Seed");
        static readonly int toneId = Shader.PropertyToID("_Tone");
        static readonly int lightId = Shader.PropertyToID("_LightColor");
        static readonly int detailId = Shader.PropertyToID("_Detail");

        public Renderer dome;
        public Volume mood;
        public Volume flash;
        public Color beamLight = new Color(0.62f, 0.84f, 1f, 1f);
        public Color gloomSky = new Color(0.2f, 0.25f, 0.42f, 1f);
        public Color gloomFog = new Color(0.075f, 0.095f, 0.165f, 1f);
        public float stormReach = 1500f;
        public float daySun = 0.17f;
        public float dayAmbient = 0.5f;
        public float daySky = 0.3f;
        public Color coldCloud = new Color(0.62f, 1.08f, 1.95f, 1f);
        public Color hotCloud = new Color(1.5f, 0.68f, 0.3f, 1f);
        public float eyeReach = 270f;
        public float cloudCut = 0.43f;
        public float beamSun = 1.75f;
        public float nearSun = 0.36f;
        public float beamReach = 190f;
        public float bounce = 0.16f;

        MaterialPropertyBlock block;
        OrbitalData strike;
        bool active;
        static int sharedFrame = -10;
        static float sharedClouds = 1f;
        static float sharedLamps = 1f;

        public static Vector3? watch;

        public static float calm => sharedFrame >= Time.frameCount - 1 ? sharedClouds : 1f;
        public static float lamps => sharedFrame >= Time.frameCount - 1 ? sharedLamps : 1f;

        public float exposure01 { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            watch = null;
            sharedFrame = -10;
            sharedClouds = 1f;
            sharedLamps = 1f;
        }

        static void Share(float clouds, float lights)
        {
            bool first = sharedFrame != Time.frameCount;
            sharedFrame = Time.frameCount;
            sharedClouds = first ? clouds : Mathf.Min(sharedClouds, clouds);
            sharedLamps = first ? lights : Mathf.Min(sharedLamps, lights);
        }

        public void OnSpawned()
        {
            active = false;
            Rest();
        }

        public void OnDespawned()
        {
            active = false;
            Rest();
        }

        void Rest()
        {
            if (dome != null) dome.enabled = false;
            if (mood != null) mood.weight = 0f;
            if (flash != null) flash.weight = 0f;
        }

        public void Begin(OrbitalData data)
        {
            strike = data;
            active = true;
        }

        public static Vector3 Eye()
        {
            if (watch.HasValue) return watch.Value;
            PlayerAgent player = Game.localPlayer;
            if (player != null && player.cameraRig != null && player.cameraRig.worldCamera != null) return player.cameraRig.worldCamera.transform.position;
            return player != null ? player.transform.position : Vector3.zero;
        }

        public float Reach(float distance) => 1f / (1f + Mathf.Pow(distance / beamReach, 1.2f));

        void Update()
        {
            OrbitalSystem system = OrbitalSystem.instance;
            if (!active || system == null || !system.IsSpawned) return;
            float age = system.clock - strike.time;
            if (age > OrbitalPlan.stop + OrbitalPlan.clearTime + 8f)
            {
                active = false;
                Rest();
                return;
            }
            Vector3 eye = Eye();
            float cave = Game.dayNight != null ? Game.dayNight.caveDarkness : 0f;
            float gloom = OrbitalPlan.Gloom(age) * (1f - cave * 0.92f);
            float hush = OrbitalPlan.Hush(age) * (1f - cave * 0.92f);
            float blaze = OrbitalPlan.Blaze(age, strike.seed);
            Vector3 way = strike.target - eye;
            float distance = new Vector2(way.x, way.z).magnitude;
            float night = Game.dayNight != null ? Game.dayNight.nightBlend : 0f;
            Dim(gloom, hush, night, cave);
            Shine(blaze, distance, eye, cave);
            Paint(age, gloom, hush, blaze, night);
            Grade(age, gloom, blaze, distance, cave);
            float clouds = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, OrbitalPlan.ignite * 0.8f, age)) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(OrbitalPlan.stop + 4f, OrbitalPlan.stop + OrbitalPlan.clearTime + 7f, age)));
            Share(clouds, blaze > 0.0005f ? 0f : 1f - gloom * 0.96f);
        }

        void Dim(float gloom, float hush, float night, float cave)
        {
            float quiet = 1f - 0.72f * hush;
            float ambient = Mathf.Lerp(1f, Mathf.Lerp(dayAmbient, 0.8f, night), gloom) * quiet;
            Color tint = Color.Lerp(Color.white, new Color(0.72f, 0.82f, 1.2f, 1f), gloom);
            RenderSettings.ambientSkyColor *= tint * ambient;
            RenderSettings.ambientEquatorColor *= tint * ambient;
            RenderSettings.ambientGroundColor *= tint * ambient;
            Color fog = RenderSettings.fogColor;
            Color dark = gloomFog * Mathf.Lerp(1f, 0.3f, night);
            RenderSettings.fogColor = Color.Lerp(fog, new Color(Mathf.Min(fog.r, dark.r), Mathf.Min(fog.g, dark.g), Mathf.Min(fog.b, dark.b), 1f), gloom * 0.86f) * Mathf.Lerp(1f, 0.6f, hush);
            Light sun = RenderSettings.sun;
            if (sun != null) sun.intensity *= Mathf.Lerp(1f, Mathf.Lerp(daySun, 0.5f, night), gloom) * (1f - 0.85f * hush);
            Material sky = RenderSettings.skybox;
            if (sky == null) return;
            if (sky.HasProperty(exposureId)) sky.SetFloat(exposureId, sky.GetFloat(exposureId) * Mathf.Lerp(1f, Mathf.Lerp(daySky, 0.7f, night), gloom) * quiet);
            if (sky.HasProperty(tintId)) sky.SetColor(tintId, Color.Lerp(sky.GetColor(tintId), gloomSky, gloom * 0.6f * (1f - night)));
        }

        void Shine(float blaze, float distance, Vector3 eye, float cave)
        {
            if (blaze <= 0.0005f) return;
            float reach = Reach(distance);
            Light sun = RenderSettings.sun;
            if (sun != null)
            {
                float height = Mathf.Clamp(distance * 0.62f, 16f, 230f);
                Vector3 from = strike.target + Vector3.up * height;
                Vector3 aim = eye - from;
                if (distance < 3f) aim = new Vector3(0.18f, -1f, 0.12f);
                sun.transform.rotation = Quaternion.LookRotation(aim.normalized, Vector3.up);
                sun.color = beamLight;
                sun.intensity = beamSun * blaze * reach * Mathf.Lerp(nearSun, 1f, Mathf.Clamp01(distance / 70f));
                sun.shadowStrength = 0.94f;
            }
            Color lift = beamLight * (bounce * Mathf.Min(2f, blaze) * reach * (1f - cave));
            RenderSettings.ambientSkyColor += lift;
            RenderSettings.ambientEquatorColor += lift * 0.75f;
            RenderSettings.ambientGroundColor += lift * 0.45f;
            RenderSettings.fogColor += beamLight * (0.05f * Mathf.Min(2.4f, blaze) * Mathf.Lerp(0.4f, 1f, reach));
        }

        void Paint(float age, float gloom, float hush, float blaze, float night)
        {
            if (dome == null) return;
            if (!dome.enabled) dome.enabled = true;
            if (block == null) block = new MaterialPropertyBlock();
            float charge = Mathf.Clamp01(age / OrbitalPlan.ignite);
            float after = age - OrbitalPlan.stop;
            float grown = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / (OrbitalPlan.ignite * 0.9f)));
            float spin = age * 0.22f + charge * charge * 1.9f + Mathf.Max(0f, age - OrbitalPlan.ignite) * 0.55f;
            float eye = Mathf.Lerp(8f, 52f, charge * charge);
            if (age > OrbitalPlan.ignite) eye = 52f + eyeReach * (1f - Mathf.Exp(-(age - OrbitalPlan.ignite) * 0.9f)) + Mathf.Max(0f, after) * 34f;
            float reach = Mathf.Lerp(160f, stormReach, grown);
            float cut = Mathf.Lerp(0.6f, cloudCut, grown) + Mathf.Max(0f, after) * 0.02f;
            float glow = Mathf.Pow(charge, 2.2f) * 0.85f * (1f - hush * 0.8f);
            float pupil = Mathf.Pow(charge, 3f) * 1.5f * (1f + hush * 0.8f);
            if (age >= OrbitalPlan.ignite)
            {
                glow = blaze * 1.5f + (after > 0f ? 0.62f * Mathf.Clamp01(after / 1.1f) * Mathf.Exp(-after * 0.17f) : 0f);
                pupil = blaze * 0.9f;
            }
            block.SetVector(centerId, new Vector4(strike.target.x, strike.target.y, strike.target.z, OrbitalPlan.cloudHeight));
            block.SetVector(stormId, new Vector4(reach, spin, cut, eye));
            block.SetVector(glowId, new Vector4(glow, 120f, 300f, pupil));
            float t = age - OrbitalPlan.ignite;
            if (t > 0f) block.SetVector(shockId, new Vector4(40f + 330f * t * (1f - 0.1f * Mathf.Min(t, 4f)), 60f + 40f * t, 2.2f * Mathf.Exp(-t * 0.95f), 0.1f * Mathf.Exp(-t * 0.8f)));
            else block.SetVector(shockId, new Vector4(0f, 60f, 0f, 0f));
            block.SetColor(lightId, Color.Lerp(coldCloud, hotCloud, Mathf.Clamp01(after / 0.7f)));
            block.SetVector(boltAId, Bolt(age, 0, charge, blaze));
            block.SetVector(boltBId, Bolt(age, 1, charge, blaze));
            block.SetFloat(veilId, gloom * Mathf.Lerp(0.62f, 0.45f, night) + hush * 0.3f);
            block.SetFloat(cloudyId, Mathf.Clamp01(age / 1.4f) * Mathf.Clamp01(1f - (after - 2f) / (OrbitalPlan.clearTime - 2f)));
            block.SetFloat(seedId, strike.seed % 53 * 1.37f);
            block.SetFloat(detailId, GraphicsOptions.effectScale < 0.6f ? 1f : GraphicsOptions.effectScale < 0.9f ? 2f : 3f);
            block.SetColor(toneId, Color.Lerp(new Color(0.62f, 0.66f, 0.8f, 1f), new Color(0.9f, 0.95f, 1.25f, 1f), night));
            dome.SetPropertyBlock(block);
            dome.bounds = new Bounds(Eye(), Vector3.one * 3000f);
        }

        Vector4 Bolt(float age, int lane, float charge, float blaze)
        {
            float period = lane == 0 ? 0.83f : 1.27f;
            float clock = age / period + lane * 0.4f;
            int slot = Mathf.FloorToInt(clock);
            float t = clock - slot;
            float chance = WorldNoise.Hash01(slot, 13 + lane, strike.seed);
            if (charge < 0.18f || chance > 0.34f + charge * 0.5f || age > OrbitalPlan.stop + 2f) return new Vector4(0f, 0f, 120f, 0f);
            float angle = WorldNoise.Hash01(slot, 29 + lane, strike.seed) * Mathf.PI * 2f;
            float away = 70f + 420f * WorldNoise.Hash01(slot, 37 + lane, strike.seed);
            float strength = Mathf.Exp(-t * 9f) + 0.7f * Mathf.Exp(-Mathf.Abs(t - 0.22f) * 26f);
            return new Vector4(Mathf.Cos(angle) * away, Mathf.Sin(angle) * away, 70f + 110f * chance, strength * (1.3f + charge) / (1f + blaze * 0.6f));
        }

        void Grade(float age, float gloom, float blaze, float distance, float cave)
        {
            float open = 1f - cave * 0.85f;
            float reach = Reach(distance);
            if (mood != null) mood.weight = Mathf.Clamp01(gloom * 0.55f + Mathf.Clamp01(blaze) * 0.45f * Mathf.Sqrt(reach)) * open;
            float t = age - OrbitalPlan.ignite;
            exposure01 = t >= 0f && t < 1.2f ? Mathf.Exp(-t * 7.5f) * Mathf.Lerp(0.42f, 1f, Mathf.Sqrt(reach)) : 0f;
            if (flash != null) flash.weight = Mathf.Clamp01(exposure01) * open;
        }
    }
}

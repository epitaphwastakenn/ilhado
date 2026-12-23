using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Random = UnityEngine.Random;

namespace Ilhado
{
    [DefaultExecutionOrder(-100)]
    [NoAutoStaticsCleanup]
    [DisallowMultipleComponent]
    public class DeadzoneAtmosphere : MonoBehaviour
    {
        [Serializable]
        public struct Lamp
        {
            public Light light;
            public LampShade shade;
            public float intensity;
            public float flicker;
            public float speed;
        }

        static readonly int skyTintId = Shader.PropertyToID("_SkyTint");
        static readonly int skyExposureId = Shader.PropertyToID("_Exposure");
        static readonly int skyGroundId = Shader.PropertyToID("_GroundColor");
        static readonly int emissionId = Shader.PropertyToID("_EmissionColor");
        static readonly int powerId = Shader.PropertyToID("_Power");

        public Biome biome;
        public Volume volume;
        public Volume sickness;
        public ParticleSystem motes;
        public ParticleSystem fog;
        public Lamp[] lamps = new Lamp[0];
        public Renderer[] pulses = new Renderer[0];
        public Renderer[] beams = new Renderer[0];
        public Renderer[] details = new Renderer[0];
        public float detailRange = 230f;
        public Color fogColor = new Color(0.46f, 0.52f, 0.3f);
        public Color lightTint = new Color(0.8f, 0.88f, 0.66f);
        public float fogDensity = 0.026f;
        public float caveDensity = 0.034f;
        public float haloReach = 34f;
        public float lampRange = 95f;
        public float clusterRange = 100f;
        public float clearRange = 330f;

        float nightHaze = 0.17f;
        float nightAmbient = 0.15f;
        float nightLamps = 3f;
        float presence;
        float clickTimer;
        float sirenTimer = 40f;
        bool masked;
        SoundLoop drone;
        SoundLoop breath;
        float[] shelter = new float[0];
        bool detailed = true;
        MaterialPropertyBlock block;

        sealed class Cluster
        {
            public Vector3 center;
            public float reach;
            public float share;
            public Renderer[] skins;
            public bool shown = true;
        }

        static readonly List<DeadzoneSet> joined = new List<DeadzoneSet>();
        readonly List<Cluster> clusters = new List<Cluster>();
        int clusterStep;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            joined.Clear();
            veil = 0f;
        }

        public static void Join(DeadzoneSet set) => joined.Add(set);

        void Absorb()
        {
            var moreLamps = new List<Lamp>(lamps);
            var morePulses = new List<Renderer>(pulses);
            for (int i = 0; i < joined.Count; i++)
            {
                DeadzoneSet place = joined[i];
                if (place == null || place.gameObject == gameObject) continue;
                moreLamps.AddRange(place.lamps);
                morePulses.AddRange(place.pulses);
                if (place.details.Length > 0) clusters.Add(new Cluster { center = place.transform.position, reach = place.flat, share = place.title.Length > 0 ? 1f : 0.55f, skins = place.details });
            }
            joined.Clear();
            lamps = moreLamps.ToArray();
            pulses = morePulses.ToArray();
        }

        void Cull(Vector3 eye)
        {
            if (clusters.Count == 0) return;
            float reachable = Mathf.Lerp(clearRange, clusterRange, presence);
            int count = Mathf.Min(clusters.Count, 12);
            for (int n = 0; n < count; n++)
            {
                clusterStep = (clusterStep + 1) % clusters.Count;
                Cluster cluster = clusters[clusterStep];
                float x = cluster.center.x - eye.x;
                float z = cluster.center.z - eye.z;
                float range = Mathf.Max(clusterRange, reachable * cluster.share) + cluster.reach + (cluster.shown ? 10f : 0f);
                bool wanted = x * x + z * z < range * range;
                if (wanted == cluster.shown) continue;
                cluster.shown = wanted;
                for (int i = 0; i < cluster.skins.Length; i++) if (cluster.skins[i] != null) cluster.skins[i].enabled = wanted;
            }
        }

        public float presence01 => presence;
        public static float veil { get; private set; }

        void Start()
        {
            var set = GetComponent<DeadzoneSet>();
            Absorb();
            shelter = new float[lamps.Length];
            for (int i = 0; i < lamps.Length; i++) shelter[i] = lamps[i].light != null ? Deadzone.DarknessAt(lamps[i].light.transform.position) : 0f;
            if (fog != null)
            {
                ParticleSystem.MainModule haze = fog.main;
                haze.simulationSpace = ParticleSystemSimulationSpace.World;
            }
            drone = SoundLoop.Attach(transform, SfxId.DeadzoneDrone);
            drone.transform.localPosition = set != null ? set.core + Vector3.up * 2f : Vector3.up * 2f;
            drone.fadeIn = 1.5f;
            drone.fadeOut = 2f;
            breath = SoundLoop.Attach(transform, SfxId.MaskBreath);
            breath.flat = true;
            breath.fadeIn = 0.4f;
            breath.fadeOut = 0.3f;
        }

        void OnDisable()
        {
            presence = 0f;
            veil = 0f;
        }

        void Update()
        {
            float dt = Time.deltaTime;
            Vector3 eye = Eye(out bool ready);
            float distance = Deadzone.Distance(eye);
            float outside = Deadzone.exists ? -Deadzone.Depth(eye) : float.MaxValue;
            float target = ready && Deadzone.exists ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(16f, -14f, outside)) * Deadzone.Height01(eye) : 0f;
            presence = Mathf.MoveTowards(presence, target, dt * 0.9f);
            veil = presence;
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            Detail(ready ? distance : 0f);
            Tint(eye);
            Drift(motes, eye, presence > 0.25f);
            if (ready) Cull(eye);
            Glow(eye, outside);
            PlayerAgent local = Game.localPlayer;
            float dose = local != null && local.vitals != null && local.isAlive ? local.vitals.dose01 : 0f;
            if (volume != null) volume.weight = presence;
            if (sickness != null) sickness.weight = dose * dose;
            Listen(local, distance, outside, dt);
        }

        static Vector3 Eye(out bool ready)
        {
            PlayerAgent player = Game.localPlayer;
            PlayerCameraRig rig = player != null ? player.cameraRig : null;
            ready = rig != null && rig.worldCamera != null && Game.worldReady;
            return ready ? rig.worldCamera.transform.position : Vector3.zero;
        }

        public static float GloomAt(Vector3 point) => Mathf.Max(Dark(Game.dayNight), Deadzone.DarknessAt(point));

        static float Dark(DayNightCycle cycle) => cycle != null ? 1f - Mathf.Pow(1f - cycle.nightBlend, 1.8f) : 0f;

        Color Sheen() => biome == Biome.Tundra ? new Color(0.3f, 0.76f, 0.95f) : biome == Biome.Desert ? new Color(0.92f, 0.8f, 0.34f) : new Color(0.46f, 0.95f, 0.3f);

        void Tint(Vector3 eye)
        {
            if (presence <= 0.001f) return;
            DayNightCycle cycle = Game.dayNight;
            float dark = Dark(cycle);
            float cave = Deadzone.DarknessAt(eye);
            Color sheen = Sheen();
            Color haze = fogColor * (Mathf.Lerp(1f, 0.05f, dark) * Mathf.Lerp(1f, 0.22f, cave)) + sheen * (nightHaze * dark * Mathf.Lerp(1f, 0.45f, cave));
            haze.a = 1f;
            float amount = presence * 0.88f;
            RenderSettings.fogColor = Color.Lerp(RenderSettings.fogColor, haze, amount);
            RenderSettings.fogDensity = Mathf.Lerp(RenderSettings.fogDensity, Mathf.Lerp(fogDensity, caveDensity, cave), amount);
            Color filter = Color.Lerp(Color.white, lightTint, presence * (1f - cave * 0.75f)) * Mathf.Lerp(1f, 1.3f, presence);
            float dim = Mathf.Lerp(1f, 0.34f, cave * presence);
            Color lift = sheen * (nightAmbient * presence * Mathf.Max(dark, cave));
            RenderSettings.ambientSkyColor = RenderSettings.ambientSkyColor * filter * dim + lift;
            RenderSettings.ambientEquatorColor = RenderSettings.ambientEquatorColor * filter * dim + lift;
            RenderSettings.ambientGroundColor = RenderSettings.ambientGroundColor * filter * dim + lift * 0.7f;
            if (cycle != null && cycle.sun != null)
            {
                cycle.sun.intensity *= Mathf.Lerp(1f, 0.74f, presence);
                cycle.sun.color = Color.Lerp(cycle.sun.color, cycle.sun.color * lightTint, presence);
            }
            Material sky = RenderSettings.skybox;
            if (sky == null) return;
            sky.SetColor(skyTintId, Color.Lerp(sky.GetColor(skyTintId), fogColor * 0.9f, amount * 0.9f));
            sky.SetFloat(skyExposureId, sky.GetFloat(skyExposureId) * Mathf.Lerp(1f, 0.62f, presence));
            sky.SetColor(skyGroundId, Color.Lerp(sky.GetColor(skyGroundId), haze, amount));
        }

        void Detail(float distance)
        {
            bool wanted = distance < detailRange + (detailed ? 12f : 0f);
            if (wanted == detailed) return;
            detailed = wanted;
            for (int i = 0; i < details.Length; i++) if (details[i] != null) details[i].enabled = wanted;
        }

        static void Drift(ParticleSystem system, Vector3 eye, bool wanted)
        {
            if (system == null) return;
            if (wanted) system.transform.position = eye;
            if (wanted && !system.isEmitting) system.Play(true);
            else if (!wanted && system.isEmitting) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        void Glow(Vector3 eye, float outside)
        {
            bool near = outside < lampRange;
            if (fog != null)
            {
                if (near) fog.transform.position = new Vector3(eye.x, Game.terrain != null ? Game.terrain.GetHeight(eye.x, eye.z) + 0.7f : eye.y - 1f, eye.z);
                if (near && !fog.isEmitting) fog.Play(true);
                else if (!near && fog.isEmitting) fog.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            }
            float time = Time.time;
            float dark = Dark(Game.dayNight);
            for (int i = 0; i < lamps.Length; i++)
            {
                Lamp lamp = lamps[i];
                if (lamp.light == null) continue;
                bool lit = near && (lamp.light.transform.position - eye).sqrMagnitude < lampRange * lampRange;
                if (lamp.light.enabled != lit) lamp.light.enabled = lit;
                if (!lit) continue;
                float wave = Mathf.PerlinNoise(time * lamp.speed + i * 7.3f, i * 3.1f);
                float broken = lamp.flicker > 0.6f && Mathf.PerlinNoise(time * 7f + i, 9.7f) < 0.34f ? 0.08f : 1f;
                float force = Mathf.Lerp(1f, nightLamps, Mathf.Max(dark, i < shelter.Length ? shelter[i] : 0f));
                lamp.light.intensity = lamp.intensity * force * (1f - lamp.flicker * wave * 0.8f) * broken * (lamp.shade != null ? lamp.shade.gain : 1f);
            }
            if (block == null) block = new MaterialPropertyBlock();
            float night = Game.dayNight != null ? Game.dayNight.nightBlend : 0f;
            block.Clear();
            block.SetFloat(powerId, Mathf.Lerp(0.4f, 1f, night) * (0.9f + 0.1f * Mathf.Sin(time * 1.3f)));
            for (int i = 0; i < beams.Length; i++) if (beams[i] != null) beams[i].SetPropertyBlock(block);
            if (pulses.Length == 0 || !near) return;
            block.Clear();
            block.SetColor(emissionId, Color.white * (Mathf.Lerp(0.62f, 0.5f, night) + 0.13f * Mathf.Sin(time * 1.7f)));
            for (int i = 0; i < pulses.Length; i++)
            {
                if (pulses[i] != null) pulses[i].SetPropertyBlock(block);
            }
        }

        void Listen(PlayerAgent local, float distance, float outside, float dt)
        {
            bool alive = local != null && local.isAlive;
            bool near = outside < 60f;
            if (drone != null) drone.Set(near, 1f, 1f);
            bool wearing = alive && Deadzone.Wearing(local);
            if (wearing != masked)
            {
                masked = wearing;
                if (alive && near) Sfx.Play(wearing ? SfxId.MaskOn : SfxId.MaskOff);
            }
            float effort = alive && local.vitals != null ? 1f - local.vitals.stamina01 : 0f;
            if (breath != null) breath.Set(wearing && presence > 0.2f, Mathf.Lerp(0.6f, 1f, effort) * presence, Mathf.Lerp(0.94f, 1.35f, effort));
            sirenTimer -= dt;
            if (sirenTimer <= 0f)
            {
                sirenTimer = Random.Range(75f, 150f);
                if (distance < 420f) Sfx.PlayAt(SfxId.Siren, transform.position + Vector3.up * 12f, 0.55f, Random.Range(0.86f, 0.94f));
            }
            if (!alive || presence <= 0f) return;
            clickTimer -= dt;
            if (clickTimer > 0f) return;
            float exposure = Deadzone.Exposure01(local.transform.position);
            float rate = Mathf.Lerp(0.8f, 15f, exposure * exposure) * presence;
            clickTimer = -Mathf.Log(Mathf.Max(0.0001f, Random.value)) / Mathf.Max(0.2f, rate);
            Sfx.Play(SfxId.GeigerTick, 0.6f + 0.4f * exposure, Random.Range(0.94f, 1.07f));
        }
    }
}

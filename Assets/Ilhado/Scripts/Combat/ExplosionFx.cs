using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public struct BlastGround
    {
        public bool near;
        public bool terrain;
        public bool water;
        public ShotSurface surface;
        public Collider collider;
        public Vector3 point;
        public Vector3 normal;
        public Color dustLight;
        public Color dustDark;
        public Color chunkLight;
        public Color chunkDark;
    }

    [NoAutoStaticsCleanup]
    public class ExplosionFx : MonoBehaviour, IPoolable
    {
        static readonly int planeId = Shader.PropertyToID("_GroundPlane");
        static readonly int softId = Shader.PropertyToID("_GroundSoft");

        public ParticleSystem[] systems = new ParticleSystem[0];
        public ParticleSystem[] trailing = new ParticleSystem[0];
        public ParticleSystem[] grounded = new ParticleSystem[0];
        public ParticleSystem[] dust = new ParticleSystem[0];
        public ParticleSystem[] chunks = new ParticleSystem[0];
        public ParticleSystem[] drifting = new ParticleSystem[0];
        public Renderer[] volumes = new Renderer[0];
        public Light flash;
        public AnimationCurve flashCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        public float flashPeak = 40f;
        public float flashRange = 26f;
        public float flashSeconds = 0.9f;
        public float smokeLight = 0.9f;
        public float lifetime = 6f;

        float age;
        float size = 1f;
        bool playing;
        bool waiting;
        MaterialPropertyBlock block;

        void Awake()
        {
            if (flash != null) flash.enabled = false;
        }

        public void OnSpawned()
        {
            playing = false;
            waiting = true;
            age = 0f;
        }

        public void OnDespawned()
        {
            playing = false;
            if (flash != null) flash.enabled = false;
            Silence(systems);
            Silence(trailing);
        }

        public void Sample()
        {
            waiting = false;
            playing = false;
            if (flash != null) flash.enabled = false;
            for (int i = 0; i < systems.Length; i++) systems[i].Emit(1);
            for (int i = 0; i < trailing.Length; i++) trailing[i].Emit(1);
        }

        static void Silence(ParticleSystem[] list)
        {
            for (int i = 0; i < list.Length; i++) list[i].Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        public void Play(BlastGround ground, float scale)
        {
            size = scale;
            age = 0f;
            playing = true;
            waiting = false;
            for (int i = 0; i < dust.Length; i++) Tint(dust[i], ground.dustLight, ground.dustDark, 1f);
            for (int i = 0; i < chunks.Length; i++) Tint(chunks[i], ground.chunkLight, ground.chunkDark, 0f);
            Vector3 wind = FireWind.now;
            for (int i = 0; i < drifting.Length; i++)
            {
                ParticleSystem.VelocityOverLifetimeModule drift = drifting[i].velocityOverLifetime;
                drift.x = new ParticleSystem.MinMaxCurve(wind.x * 0.35f, wind.x * 0.75f);
                drift.z = new ParticleSystem.MinMaxCurve(wind.z * 0.35f, wind.z * 0.75f);
            }
            Settle(ground, scale);
            for (int i = 0; i < systems.Length; i++)
            {
                systems[i].Clear(false);
                if (!ground.near && System.Array.IndexOf(grounded, systems[i]) >= 0) continue;
                systems[i].Play(false);
            }
            if (flash != null) flash.enabled = true;
            Shine();
            Pools.DespawnAfter(gameObject, lifetime);
        }

        void Settle(BlastGround ground, float scale)
        {
            if (block == null) block = new MaterialPropertyBlock();
            bool solid = ground.near && !ground.water;
            Vector3 normal = solid ? ground.normal : Vector3.up;
            block.SetVector(planeId, new Vector4(normal.x, normal.y, normal.z, Vector3.Dot(normal, ground.point)));
            block.SetFloat(softId, ground.near ? 0.85f * Mathf.Clamp(scale, 0.5f, 2f) : 0f);
            for (int i = 0; i < volumes.Length; i++) volumes[i].SetPropertyBlock(block);
        }

        static void Tint(ParticleSystem system, Color light, Color dark, float alpha)
        {
            light.a = alpha;
            dark.a = alpha;
            ParticleSystem.MainModule main = system.main;
            main.startColor = new ParticleSystem.MinMaxGradient(light, dark);
        }

        void Update()
        {
            if (waiting) Play(Explosions.Probe(transform.position), transform.localScale.x);
            if (!playing) return;
            age += Time.deltaTime;
            Shine();
        }

        void Shine()
        {
            if (flash == null) return;
            float t = age / Mathf.Max(0.01f, flashSeconds);
            if (t >= 1f)
            {
                flash.enabled = false;
                playing = false;
                return;
            }
            float strength = Mathf.Max(0f, flashCurve.Evaluate(t)) * (0.86f + 0.28f * Mathf.PerlinNoise(Time.time * 17f, size * 9.7f));
            float reach = flashRange * Mathf.Clamp(size, 0.4f, 2.6f);
            flash.intensity = flashPeak * strength * Mathf.Clamp(size * size, 0.3f, 4f);
            flash.range = reach;
            FxLights.Submit(flash.transform.position, reach, flash.color, flash.intensity * smokeLight);
        }
    }
}

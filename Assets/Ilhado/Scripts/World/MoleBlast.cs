using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class MoleBlast : MonoBehaviour, IPoolable
    {
        static readonly int powerId = Shader.PropertyToID("_Power");
        static readonly int centerId = Shader.PropertyToID("_Center");
        const int probes = 24;
        static readonly float[] reaches = new float[probes];

        public ParticleSystem[] systems = new ParticleSystem[0];
        public Transform[] tongues = new Transform[0];
        public Transform roof;
        public ParticleSystem[] dusty = new ParticleSystem[0];
        public Renderer shell;
        public Volume glare;
        public Light flash;
        public float flashPeak = 900f;
        public float duration = 14f;
        public float tongueReach = 24f;
        public float smokeLight = 34f;
        public Color hotLight = new Color(1f, 0.5f, 0.2f, 1f);

        MaterialPropertyBlock block;
        MoleThin thin;
        ParticleSystem[][] tongueFx;
        float[][] tongueSpeed;
        float[] tongueRoom;
        float seen;
        float power = 1f;

        void Awake()
        {
            thin = new MoleThin(this);
            tongueFx = new ParticleSystem[tongues.Length][];
            tongueSpeed = new float[tongues.Length][];
            tongueRoom = new float[tongues.Length];
            for (int i = 0; i < tongues.Length; i++)
            {
                tongueFx[i] = tongues[i].GetComponentsInChildren<ParticleSystem>(true);
                tongueSpeed[i] = System.Array.ConvertAll(tongueFx[i], system => system.main.startSpeedMultiplier);
            }
        }

        public void OnSpawned()
        {
            thin.Apply();
            MoleTone.Learn(transform.position);
            MoleTone.Stain(dusty);
            if (flash != null) flash.enabled = false;
            if (shell != null) shell.enabled = false;
            if (glare != null) glare.weight = 0f;
        }

        public void OnDespawned()
        {
            if (glare != null) glare.weight = 0f;
            thin.Silence();
        }

        public void Begin(Vector3 forward, float room)
        {
            float size = transform.localScale.x;
            float wide = Mathf.Lerp(0.82f, 1.32f, Mathf.InverseLerp(3f, 10f, room));
            for (int i = 0; i < systems.Length; i++) systems[i].transform.localScale = Vector3.one * wide;
            transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
            Vector3 heart = transform.position + Vector3.up * (1.7f * size);
            bool roofed = Physics.Raycast(heart, Vector3.up, out RaycastHit top, 16f, Layers.worldMask, QueryTriggerInteraction.Ignore);
            if (roof != null) roof.position = heart + Vector3.up * (roofed ? Mathf.Max(0.4f, top.distance - 0.7f) : 7f);
            power = Mathf.Lerp(0.42f, 1f, Mathf.InverseLerp(3f, 9f, room));
            Aim(heart, size);
            for (int i = 0; i < systems.Length; i++) systems[i].Play(true);
            PlayerAgent local = Game.localPlayer;
            seen = 0f;
            if (local == null || local.cameraRig == null || local.cameraRig.worldCamera == null) return;
            Vector3 eye = local.cameraRig.worldCamera.transform.position;
            float near = 1f - Mathf.Clamp01((Vector3.Distance(eye, heart) - 6f) / 46f);
            bool hidden = Physics.Linecast(eye, heart, Layers.worldMask, QueryTriggerInteraction.Ignore);
            bool inside = Game.terrain != null && Game.terrain.IsInsideCave(eye);
            seen = near * (hidden ? inside ? 0.45f : 0f : 1f) * Mathf.Lerp(0.5f, 1f, size);
        }

        void Aim(Vector3 heart, float size)
        {
            for (int i = 0; i < probes; i++)
            {
                Vector3 way = Quaternion.Euler(0f, i * 360f / probes, 0f) * Vector3.forward;
                reaches[i] = Physics.SphereCast(heart, 0.5f, way, out RaycastHit hit, tongueReach, Layers.worldMask, QueryTriggerInteraction.Ignore) ? hit.distance : tongueReach;
            }
            for (int k = 0; k < tongues.Length; k++)
            {
                int best = 0;
                for (int i = 1; i < probes; i++)
                {
                    if (reaches[i] > reaches[best]) best = i;
                }
                float reach = reaches[best];
                tongueRoom[k] = reach;
                tongues[k].SetPositionAndRotation(heart, Quaternion.Euler(0f, best * 360f / probes, 0f));
                for (int i = -3; i <= 3; i++) reaches[(best + i + probes) % probes] = 0f;
                if (reach < 5f) continue;
                float pace = Mathf.Lerp(0.45f, 1.15f, Mathf.Clamp01(reach / tongueReach)) * Mathf.Lerp(0.6f, 1f, size);
                for (int i = 0; i < tongueFx[k].Length; i++)
                {
                    ParticleSystem.MainModule main = tongueFx[k][i].main;
                    main.startSpeedMultiplier = tongueSpeed[k][i] * pace;
                    tongueFx[k][i].Play(false);
                }
            }
        }

        public void Pose(float age)
        {
            float size = transform.localScale.x;
            Vector3 heart = transform.position + Vector3.up * (1.9f * size);
            float burn = Mathf.Exp(-age * 7f) + 0.17f * Mathf.Exp(-age * 0.42f) * (0.75f + 0.5f * Mathf.PerlinNoise(age * 9f, 1.1f));
            burn *= power;
            if (flash != null)
            {
                flash.enabled = burn > 0.002f;
                flash.intensity = flashPeak * burn * size;
                FxLights.Submit(heart, 30f, hotLight, smokeLight * burn * size);
            }
            for (int i = 0; i < tongues.Length; i++)
            {
                if (tongueRoom[i] < 5f || age > 2.6f) continue;
                float along = Mathf.Min(tongueRoom[i] - 1f, tongueRoom[i] * (1f - Mathf.Exp(-age * 3f)));
                FxLights.Submit(tongues[i].position + tongues[i].forward * along, 12f, hotLight, smokeLight * 0.5f * Mathf.Exp(-age * 1.6f) * size);
            }
            Swell(heart, age, size);
            if (glare != null) glare.weight = seen * (age < 0.05f ? 1f : Mathf.Exp(-(age - 0.05f) * 5.5f));
        }

        static bool Indoors()
        {
            PlayerAgent local = Game.localPlayer;
            return local != null && local.cameraRig != null && local.cameraRig.worldCamera != null && Game.terrain != null && Game.terrain.IsInsideCave(local.cameraRig.worldCamera.transform.position);
        }

        void Swell(Vector3 heart, float age, float size)
        {
            if (shell == null) return;
            const float life = 1.15f;
            shell.enabled = age >= 0f && age < life && Indoors();
            if (!shell.enabled) return;
            block ??= new MaterialPropertyBlock();
            float radius = (1.5f + 40f * (1f - Mathf.Exp(-age * 1.9f))) * Mathf.Lerp(0.7f, 1f, size);
            shell.transform.position = heart;
            shell.transform.localScale = Vector3.one * ((radius + 6f) / Mathf.Max(0.01f, size));
            float left = 1f - age / life;
            block.SetFloat(powerId, left * left);
            block.SetVector(centerId, new Vector4(heart.x, heart.y, heart.z, radius));
            shell.SetPropertyBlock(block);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => System.Array.Clear(reaches, 0, probes);
    }
}

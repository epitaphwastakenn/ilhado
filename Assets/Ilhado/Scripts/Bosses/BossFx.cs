using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    [CreateAssetMenu(menuName = "Ilhado/Boss Fx")]
    public class BossFx : ScriptableObject
    {
        public const string resourcePath = "BossFx";
        public const float nearSoundDistance = 20f;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
        public static event Action<BossTelegraphData> telegraphShown;
        public static event Action<Vector3, float, float> shockwaveShown;

        static BossFx cached;
        static bool searched;
        static MaterialPropertyBlock block;
        static ConditionalWeakTable<GameObject, TintTargets> tintCache = new ConditionalWeakTable<GameObject, TintTargets>();

        sealed class TintTargets
        {
            public ParticleSystem[] systems;
            public Renderer[] renderers;
        }

        public GameObject telegraphCircle;
        public GameObject telegraphLine;
        public GameObject telegraphCone;
        public GameObject hazard;
        public GameObject shockwave;
        public GameObject orb;
        public GameObject orbPop;
        public GameObject hit;
        public GameObject roar;
        public GameObject arrival;
        public GameObject death;
        public GameObject summon;
        public GameObject dust;
        public GameObject shield;
        public GameObject weakSpot;
        public Material flashMaterial;
        public float soundRange = 230f;

        public static BossFx instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<BossFx>(resourcePath);
                }
                return cached;
            }
        }

        public static bool canRender => SystemInfo.graphicsDeviceType != GraphicsDeviceType.Null;

        public static void ShowTelegraph(BossTelegraphData data)
        {
            telegraphShown?.Invoke(data);
            if (!canRender) return;
            BossFx library = instance;
            if (library == null) return;
            GameObject prefab;
            switch (data.shape)
            {
                case BossTelegraphShape.Line:
                    prefab = library.telegraphLine;
                    break;
                case BossTelegraphShape.Cone:
                    prefab = library.telegraphCone;
                    break;
                case BossTelegraphShape.Hazard:
                    prefab = library.hazard != null ? library.hazard : library.telegraphCircle;
                    break;
                default:
                    prefab = library.telegraphCircle;
                    break;
            }
            GameObject spawned = Pools.Spawn(prefab, data.origin, Quaternion.identity);
            BossTelegraph telegraph = spawned != null ? spawned.GetComponent<BossTelegraph>() : null;
            if (telegraph != null) telegraph.Show(data);
        }

        public static void LaunchShockwave(Vector3 center, float maxRadius, float speed, Color color)
        {
            shockwaveShown?.Invoke(center, maxRadius, speed);
            if (!canRender) return;
            BossFx library = instance;
            if (library == null) return;
            GameObject spawned = Pools.Spawn(library.shockwave, center, Quaternion.identity);
            BossShockwave wave = spawned != null ? spawned.GetComponent<BossShockwave>() : null;
            if (wave != null) wave.Launch(center, maxRadius, speed, color);
        }

        public static GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation, float scale)
        {
            if (!canRender || prefab == null) return null;
            return Vfx.Spawn(prefab, position, rotation, Mathf.Max(0.05f, scale));
        }

        public static GameObject SpawnTinted(GameObject prefab, Vector3 position, float scale, Color color)
        {
            GameObject spawned = Spawn(prefab, position, Quaternion.identity, scale);
            if (spawned != null) Tint(spawned, color);
            return spawned;
        }

        public static void Tint(GameObject target, Color color)
        {
            if (target == null) return;
            if (!tintCache.TryGetValue(target, out TintTargets cachedTargets))
            {
                cachedTargets = new TintTargets { systems = target.GetComponentsInChildren<ParticleSystem>(true), renderers = target.GetComponentsInChildren<Renderer>(true) };
                tintCache.Add(target, cachedTargets);
            }
            ParticleSystem[] systems = cachedTargets.systems;
            for (int i = 0; i < systems.Length; i++)
            {
                if (systems[i] == null) continue;
                ParticleSystem.MainModule main = systems[i].main;
                main.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(color, Color.white, 0.3f), color);
            }
            if (block == null) block = new MaterialPropertyBlock();
            Renderer[] renderers = cachedTargets.renderers;
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null || renderer is ParticleSystemRenderer) continue;
                renderer.GetPropertyBlock(block);
                block.SetColor(baseColorId, color);
                renderer.SetPropertyBlock(block);
            }
        }

        public static float ListenerDistance(Vector3 position)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null) return float.MaxValue;
            Vector3 listener = local.cameraRig != null && local.cameraRig.isActive ? local.cameraRig.eyePosition : local.transform.position;
            return Vector3.Distance(listener, position);
        }

        public static void Sound(SfxId id, Vector3 position, float volume, float pitch, float range)
        {
            float distance = ListenerDistance(position);
            if (distance > range) return;
            if (distance <= nearSoundDistance)
            {
                Sfx.PlayAt(id, position, volume, pitch);
                return;
            }
            float t = Mathf.Clamp01((distance - nearSoundDistance) / Mathf.Max(1f, range - nearSoundDistance));
            Sfx.Play(id, volume * Mathf.Lerp(0.7f, 0.06f, t), pitch);
        }

        public static void Shake(Vector3 position, float radius, float trauma)
        {
            PlayerAgent local = Game.localPlayer;
            if (local == null || local.cameraRig == null || radius <= 0f || trauma <= 0f) return;
            float distance = Vector3.Distance(local.transform.position, position);
            if (distance >= radius) return;
            local.cameraRig.AddShake(trauma * (1f - distance / radius));
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            telegraphShown = null;
            shockwaveShown = null;
            cached = null;
            searched = false;
            block = null;
            tintCache = new ConditionalWeakTable<GameObject, TintTargets>();
        }
    }
}

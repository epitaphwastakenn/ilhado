using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class WorldAmbience : MonoBehaviour
    {
        public GameObject snowPrefab;
        public GameObject dustPrefab;
        public GameObject fireflyPrefab;

        static readonly int baseColorId = Shader.PropertyToID("_BaseColor");

        public float nightFlake = 0.09f;

        Material flakeMaterial;
        float appliedShade = -1f;
        ParticleSystem snow;
        ParticleSystem dust;
        ParticleSystem fireflies;

        void Start()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                enabled = false;
                return;
            }
            snow = Spawn(snowPrefab);
            dust = Spawn(dustPrefab);
            fireflies = Spawn(fireflyPrefab);
            Tint(snow);
            Tint(dust);
        }

        void OnDestroy()
        {
            if (flakeMaterial != null) Destroy(flakeMaterial);
        }

        void Tint(ParticleSystem system)
        {
            var target = system != null ? system.GetComponent<ParticleSystemRenderer>() : null;
            if (target == null || target.sharedMaterial == null) return;
            if (flakeMaterial == null) flakeMaterial = new Material(target.sharedMaterial) { name = "ParticulaAmbiente" };
            target.sharedMaterial = flakeMaterial;
        }

        void Shade(float night)
        {
            float shade = Mathf.Lerp(1f, nightFlake, night);
            if (flakeMaterial == null || Mathf.Abs(shade - appliedShade) < 0.004f) return;
            appliedShade = shade;
            flakeMaterial.SetColor(baseColorId, new Color(shade, shade, shade, 1f));
        }

        void LateUpdate()
        {
            Transform target = ResolveTarget();
            TerrainGenerator terrain = Game.terrain;
            bool ready = target != null && terrain != null && terrain.isGenerated;
            Vector3 position = target != null ? target.position : Vector3.zero;
            Biome biome = ready ? terrain.biome : Biome.Island;
            float night = Game.dayNight != null ? Game.dayNight.nightBlend : 0f;
            Shade(night);
            Drive(snow, ready && biome == Biome.Tundra, position);
            Drive(dust, ready && biome == Biome.Desert && night < 0.5f, position);
            Drive(fireflies, ready && biome == Biome.Island && night > 0.55f, position);
        }

        ParticleSystem Spawn(GameObject prefab)
        {
            if (prefab == null) return null;
            GameObject instance = Instantiate(prefab, transform);
            instance.name = prefab.name;
            var system = instance.GetComponent<ParticleSystem>();
            if (system != null) system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return system;
        }

        static void Drive(ParticleSystem system, bool active, Vector3 position)
        {
            if (system == null) return;
            if (active) system.transform.position = position;
            if (active && !system.isEmitting) system.Play(true);
            else if (!active && system.isEmitting) system.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        static Transform ResolveTarget()
        {
            PlayerAgent player = Game.localPlayer;
            if (player != null && player.cameraRig != null && player.cameraRig.worldCamera != null) return player.cameraRig.worldCamera.transform;
            SessionManager session = Game.session;
            if (session != null && session.menuCamera != null && session.menuCamera.enabled) return session.menuCamera.transform;
            return null;
        }
    }
}

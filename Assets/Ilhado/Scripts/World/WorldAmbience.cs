using UnityEngine;
using UnityEngine.Rendering;

namespace Ilhado
{
    public class WorldAmbience : MonoBehaviour
    {
        public GameObject snowPrefab;
        public GameObject dustPrefab;
        public GameObject fireflyPrefab;

        ParticleSystem fireflies;

        void Start()
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                enabled = false;
                return;
            }
            fireflies = Spawn(fireflyPrefab);
        }

        void LateUpdate()
        {
            Transform target = ResolveTarget();
            TerrainGenerator terrain = Game.terrain;
            DayNightCycle cycle = Game.dayNight;
            bool ready = target != null && terrain != null && terrain.isGenerated && cycle != null;
            Vector3 position = target != null ? target.position : Vector3.zero;
            bool outside = ready && cycle.indoor < 0.3f && cycle.caveDarkness < 0.05f && position.y > terrain.seaLevel + 0.6f;
            bool calm = Weather.kind == WeatherKind.Clear || Weather.intensity01 < 0.1f;
            Drive(fireflies, outside && calm && terrain.biome == Biome.Island && cycle.nightBlend > 0.55f, position);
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

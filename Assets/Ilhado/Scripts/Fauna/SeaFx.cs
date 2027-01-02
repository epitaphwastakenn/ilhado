using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class SeaFx
    {
        static GameObject blow;
        static GameObject ink;
        static GameObject crash;
        static bool loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            blow = ink = crash = null;
            loaded = false;
        }

        static void Load()
        {
            if (loaded) return;
            loaded = true;
            blow = Resources.Load<GameObject>("Mar/Sopro");
            ink = Resources.Load<GameObject>("Mar/Tinta");
            crash = Resources.Load<GameObject>("Mar/Estouro");
        }

        static bool Spawn(GameObject prefab, Vector3 position, float scale)
        {
            if (prefab == null || !CombatLibrary.canRender) return false;
            Vfx.Spawn(prefab, position, Quaternion.identity, scale);
            return true;
        }

        public static void Blow(Vector3 position, float tall)
        {
            Load();
            if (!Spawn(blow, position, tall)) WaterFx.SplashAt(position, Mathf.Clamp01(tall * 0.3f));
        }

        public static void Ink(Vector3 position, float size)
        {
            Load();
            if (!Spawn(ink, position, size)) WaterFx.Puff(position, size * 2f);
        }

        public static void Crash(Vector3 position, float size)
        {
            Load();
            if (!Spawn(crash, position, size)) WaterFx.SplashAt(position, 1f);
        }
    }
}

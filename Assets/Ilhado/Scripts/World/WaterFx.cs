using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class WaterFx : MonoBehaviour
    {
        public GameObject splashSmall;
        public GameObject splashBig;
        public GameObject bubblePuff;
        public GameObject bubbleStream;
        public GameObject motes;
        public GameObject boatLid;

        public static WaterFx instance { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            instance = null;
        }

        void Awake()
        {
            instance = this;
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
        }

        public static void Splash(Vector3 position, float power)
        {
            if (instance == null || !WaterSurface.isReady) return;
            position.y = WaterSurface.HeightAt(position);
            SplashAt(position, power);
        }

        public static void SplashAt(Vector3 position, float power)
        {
            if (instance == null) return;
            bool big = power > 0.55f;
            GameObject prefab = big ? instance.splashBig : instance.splashSmall;
            if (prefab != null && CombatLibrary.canRender) Vfx.Spawn(prefab, position, Quaternion.identity, big ? Mathf.Lerp(0.7f, 1.35f, power) : Mathf.Lerp(0.5f, 1.1f, power / 0.55f));
            WaterRings.Add(position, 0.6f + power);
        }

        public static void Puff(Vector3 position, float scale)
        {
            if (instance == null || instance.bubblePuff == null || !CombatLibrary.canRender) return;
            Vfx.Spawn(instance.bubblePuff, position, Quaternion.identity, scale);
        }
    }
}

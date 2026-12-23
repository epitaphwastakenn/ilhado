using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class MeleeLibrary : ScriptableObject
    {
        public const string resourcePath = "Laminas";

        static MeleeLibrary cached;
        static bool searched;

        public SlashRibbon ribbon;
        public BladeGlow[] glows = new BladeGlow[0];
        public BladeWave wave;
        public GameObject cutSpark;
        public GameObject lightSpark;
        public GameObject parrySpark;
        public GameObject blockSpark;
        public GameObject chargeGlint;
        public GameObject slamDust;
        public GameObject lightRing;
        public GameObject venomHit;
        public GameObject venomBurst;
        public GameObject venomCloud;

        public static MeleeLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<MeleeLibrary>(resourcePath);
                }
                return cached;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}

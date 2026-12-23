using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class ShotFxLibrary : ScriptableObject
    {
        public const string resourcePath = "ShotFx";

        static ShotFxLibrary cached;
        static bool searched;

        public GameObject impactStone;
        public GameObject impactSand;
        public GameObject impactSnow;
        public GameObject impactCreature;
        public GameObject flashViewShotgun;
        public GameObject flashViewBrake;
        public GameObject flashWorldShotgun;
        public GameObject flashWorldBrake;
        public GameObject shellViewHull;
        public GameObject shellWorld;
        public GameObject shellWorldHull;
        public GameObject bulletHole;
        public GameObject impactFlash;
        public StuckBolt stuckBolt;

        public static ShotFxLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<ShotFxLibrary>(resourcePath);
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

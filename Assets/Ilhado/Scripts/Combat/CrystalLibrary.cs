using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class CrystalLibrary : ScriptableObject
    {
        public const string resourcePath = "Cristal";

        static CrystalLibrary cached;
        static bool searched;

        public GameObject flashView;
        public GameObject flashWorld;
        public GameObject snapView;
        public GameObject snapWorld;
        public GameObject hit;
        public Tracer beam;
        public ShotTrail motes;

        public static CrystalLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<CrystalLibrary>(resourcePath);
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

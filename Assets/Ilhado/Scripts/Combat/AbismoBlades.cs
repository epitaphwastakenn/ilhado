using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class AbismoBlades : ScriptableObject
    {
        public const string resourcePath = "LaminasAbismo";

        static AbismoBlades cached;
        static bool searched;

        public BladeSoul[] souls = new BladeSoul[0];
        public BladeShield shield;
        public GeodeSpire spire;
        public BladeSwell toll;
        public BladeSwell chime;
        public BladeSwell flash;
        public BladeSwell whirl;
        public LumeWisp wisp;
        public GameObject[] hits = new GameObject[0];
        public Material[] trails = new Material[0];

        public static AbismoBlades instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<AbismoBlades>(resourcePath);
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

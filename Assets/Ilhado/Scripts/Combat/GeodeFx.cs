using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class GeodeFx : ScriptableObject
    {
        public const string resourcePath = "GeodeFx";

        static GeodeFx cached;
        static bool searched;

        public GameObject[] spikes = new GameObject[0];
        public GameObject plant;
        public GameObject burst;

        public static GeodeFx instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<GeodeFx>(resourcePath);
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

using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public sealed class VolcanoLibrary : ScriptableObject
    {
        public const string resourcePath = "VolcanoFx";

        static VolcanoLibrary cached;
        static bool searched;

        public GameObject view;
        public GameObject bomb;
        public GameObject deposit;
        public GameObject chips;
        public Material lava;

        public static VolcanoLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<VolcanoLibrary>(resourcePath);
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

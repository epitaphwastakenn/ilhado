using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class CavernLibrary : ScriptableObject
    {
        public const string resourcePath = "Caverna";

        static CavernLibrary cached;
        static bool searched;

        public Material air;
        public Material stone;
        public Material roof;
        public Material veil;
        public Material veilCore;
        public Material star;
        public Material fall;
        public Material mist;
        public Material shaft;
        public Material draft;
        public Material dust;
        public Material lens;

        public static CavernLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<CavernLibrary>(resourcePath);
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

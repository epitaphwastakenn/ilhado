using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class TreasureLibrary : ScriptableObject
    {
        public const string resourcePath = "Tesouro";

        static TreasureLibrary cached;
        static bool searched;

        public GameObject bottle;
        public GameObject mark;
        public GameObject chest;
        public GameObject dig;
        public GameObject burst;
        public GameObject unearth;

        public static TreasureLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<TreasureLibrary>(resourcePath);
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

using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class LumeLibrary : ScriptableObject
    {
        public const string resourcePath = "LumeFx";

        static LumeLibrary cached;
        static bool searched;

        public GameObject jellyBell;
        public GameObject arc;
        public GameObject spark;

        public static LumeLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<LumeLibrary>(resourcePath);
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

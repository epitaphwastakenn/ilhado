using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SupplyLibrary : ScriptableObject
    {
        public const string resourcePath = "CargaFx";

        static SupplyLibrary cached;
        static bool searched;

        public GameObject plane;
        public GameObject parcel;
        public GameObject crate;
        public GameObject plume;
        public GameObject dust;
        public GameObject mouth;
        public GameObject flare;

        public static SupplyLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<SupplyLibrary>(resourcePath);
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

using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FireLibrary : ScriptableObject
    {
        public const string resourcePath = "FireFx";

        static FireLibrary cached;
        static bool searched;

        public GameObject blastSmall;
        public GameObject blastLarge;
        public GameObject blastHeavy;
        public GameObject blastWater;
        public GameObject scorch;
        public GameObject emitters;
        public GameObject fireLight;
        public GameObject charredTree;
        public GameObject groundTile;
        public Material treeBurn;
        public GameObject plane;
        public GameObject bomb;
        public GameObject strikeCircle;
        public GameObject speaker;
        public GameObject closeFire;

        public static FireLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<FireLibrary>(resourcePath);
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

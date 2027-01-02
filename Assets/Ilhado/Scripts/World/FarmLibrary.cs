using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class FarmLibrary : ScriptableObject
    {
        public const string resourcePath = "RocaFx";

        static FarmLibrary cached;
        static bool searched;

        public Mesh[] crops = new Mesh[0];
        public Mesh[] glows = new Mesh[0];
        public Mesh soilDry;
        public Mesh soilWet;
        public Mesh frame;
        public Material plant;
        public Material glow;
        public Material frameGood;
        public Material frameBad;
        public GameObject dirt;
        public GameObject water;
        public GameObject leaves;
        public GameObject crow;
        public GameObject rabbit;

        public Mesh Crop(int crop, int stage)
        {
            int at = (crop - 1) * CropBook.stages + stage;
            return at >= 0 && at < crops.Length ? crops[at] : null;
        }

        public Mesh Glow(int crop, int stage)
        {
            int at = (crop - 1) * CropBook.stages + stage;
            return at >= 0 && at < glows.Length ? glows[at] : null;
        }

        public static FarmLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<FarmLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public static void Lend(FarmLibrary library) => cached = library;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}

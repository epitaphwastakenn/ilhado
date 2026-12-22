using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class SceneryLibrary : ScriptableObject
    {
        public const string resourcePath = "SceneryFx";

        static SceneryLibrary cached;
        static bool searched;

        public Mesh[] clouds = new Mesh[0];
        public Material cloud;
        public Mesh[] tufts = new Mesh[0];
        public Material tuft;
        public Material ground;

        public static SceneryLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<SceneryLibrary>(resourcePath);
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

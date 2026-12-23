using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class WeatherLibrary : ScriptableObject
    {
        public const string resourcePath = "WeatherFx";

        static WeatherLibrary cached;
        static bool searched;

        public GameObject view;
        public GameObject[] bolts = new GameObject[0];
        public GameObject omen;
        public GameObject impact;
        public GameObject tornado;

        public static WeatherLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<WeatherLibrary>(resourcePath);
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

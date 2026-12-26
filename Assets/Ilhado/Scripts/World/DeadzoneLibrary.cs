using System;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class DeadzoneLibrary : ScriptableObject
    {
        public const string resourcePath = "ZonaMorta";

        static DeadzoneLibrary cached;
        static bool searched;

        public GameObject[] sets = new GameObject[0];
        public GameObject[] motes = new GameObject[0];
        public GameObject coreGlow;
        public Place[] places = new Place[0];

        [Serializable]
        public struct Place
        {
            public GameObject[] districts;
            public GameObject[] litter;
            public GameObject[] border;
        }

        public static DeadzoneLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<DeadzoneLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public static void Keep(DeadzoneLibrary loaded)
        {
            if (loaded == null) return;
            cached = loaded;
            searched = true;
        }

        public GameObject SetFor(Biome biome) => (int)biome < sets.Length ? sets[(int)biome] : null;

        public Place PlacesFor(Biome biome) => (int)biome < places.Length ? places[(int)biome] : default;

        public GameObject MotesFor(Biome biome) => (int)biome < motes.Length ? motes[(int)biome] : null;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
        }
    }
}

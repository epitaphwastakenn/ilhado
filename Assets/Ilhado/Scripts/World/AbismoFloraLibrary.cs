using System;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [Serializable]
    public class AbismoSprig
    {
        public string id;
        public GameObject prefab;
        public Mesh near;
        public Mesh middle;
        public Mesh far;
        public float trunk;
        public float crown;
        public float height;
        public float length;
        public float span;
    }

    [NoAutoStaticsCleanup]
    public class AbismoFloraLibrary : ScriptableObject
    {
        public const string resourcePath = "AbismoFlora";

        static AbismoFloraLibrary cached;
        static bool searched;

        public Material flora;
        public Material crystal;
        public Material halo;
        public Material mote;
        public Material moth;
        public Mesh quad;
        public Mesh mothWings;
        public GameObject spores;
        public Mesh[] tufts = new Mesh[0];
        public AbismoSprig[] sprigs = new AbismoSprig[0];

        Dictionary<string, AbismoSprig> byId;

        public static AbismoFloraLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<AbismoFloraLibrary>(resourcePath);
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

        public AbismoSprig Find(string id)
        {
            if (byId == null)
            {
                byId = new Dictionary<string, AbismoSprig>();
                for (int i = 0; i < sprigs.Length; i++) byId[sprigs[i].id] = sprigs[i];
            }
            return byId.TryGetValue(id, out AbismoSprig sprig) ? sprig : null;
        }
    }
}

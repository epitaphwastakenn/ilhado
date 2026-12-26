using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class AbismoLibrary : ScriptableObject
    {
        public const string resourcePath = "Abismo";
        public const string mirrorSuffix = "_espelho";

        static readonly Dictionary<string, GameObject> byId = new Dictionary<string, GameObject>();
        static readonly Dictionary<string, AbismoSet> sets = new Dictionary<string, AbismoSet>();
        static AbismoLibrary cached;
        static bool searched;
        static bool indexed;

        public GameObject[] pieces = new GameObject[0];
        public GameObject draft;
        public ParticleSystem smoke;

        public static AbismoLibrary instance
        {
            get
            {
                if (cached == null && !searched)
                {
                    searched = true;
                    cached = Resources.Load<AbismoLibrary>(resourcePath);
                }
                return cached;
            }
        }

        public static IEnumerator<LoadPause> Prepare()
        {
            if (!indexed && cached == null && !searched)
            {
                ResourceRequest request = Resources.LoadAsync<AbismoLibrary>(resourcePath);
                yield return LoadPause.Wait(request);
                cached = request.asset as AbismoLibrary;
                searched = true;
            }
            Index();
        }

        static void Index()
        {
            if (indexed) return;
            AbismoLibrary library = instance;
            indexed = true;
            byId.Clear();
            sets.Clear();
            for (int i = 0; library != null && i < library.pieces.Length; i++)
            {
                GameObject piece = library.pieces[i];
                if (piece == null) continue;
                byId[piece.name] = piece;
                sets[piece.name] = piece.GetComponent<AbismoSet>();
            }
        }

        public static void Add(IReadOnlyList<GameObject> extra)
        {
            Index();
            for (int i = 0; i < extra.Count; i++)
            {
                byId[extra[i].name] = extra[i];
                sets[extra[i].name] = extra[i].GetComponent<AbismoSet>();
            }
        }

        public static GameObject PieceFor(string id)
        {
            Index();
            return !string.IsNullOrEmpty(id) && byId.TryGetValue(id, out GameObject piece) ? piece : null;
        }

        public static AbismoSet SetFor(string id)
        {
            Index();
            return !string.IsNullOrEmpty(id) && sets.TryGetValue(id, out AbismoSet set) ? set : null;
        }

        public static GameObject[] Variants(string id)
        {
            var found = new List<GameObject>();
            GameObject main = PieceFor(id);
            if (main is null) return found.ToArray();
            found.Add(main);
            for (int k = 2; k < 10; k++)
            {
                GameObject other = PieceFor(id + "_" + k);
                if (other is null) break;
                found.Add(other);
            }
            return found.ToArray();
        }

        public static GameObject Choose(string id, int seed, bool mirrored)
        {
            GameObject[] variants = Variants(id);
            if (variants.Length == 0) return null;
            GameObject piece = variants[Mathf.Abs(seed) % variants.Length];
            GameObject twin = mirrored ? PieceFor(piece.name + mirrorSuffix) : null;
            return twin != null ? twin : piece;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
            indexed = false;
            byId.Clear();
            sets.Clear();
        }
    }
}

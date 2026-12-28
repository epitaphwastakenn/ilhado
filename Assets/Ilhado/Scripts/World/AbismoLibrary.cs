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

        public static bool HasTwin(string id) => id == "vila" || id.StartsWith("vila_") || id.StartsWith("casa_");

        static readonly Dictionary<string, GameObject> byId = new Dictionary<string, GameObject>();
        static readonly Dictionary<string, AbismoSet> sets = new Dictionary<string, AbismoSet>();
        static AbismoLibrary cached;
        static bool searched;
        static bool indexed;

        public GameObject[] pieces = new GameObject[0];
        public GameObject draft;
        public ParticleSystem smoke;
        public Material matter;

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
                yield return LoadPause.Run(LoadAssets.Urgent<AbismoLibrary>(resourcePath, loaded => cached = loaded));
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

        static string Pick(string id, int seed, bool mirrored)
        {
            Index();
            if (string.IsNullOrEmpty(id) || !byId.ContainsKey(id)) return null;
            int count = 1;
            while (count < 9 && byId.ContainsKey(id + "_" + (count + 1))) count++;
            int chosen = Mathf.Abs(seed) % count;
            string name = chosen == 0 ? id : id + "_" + (chosen + 1);
            return mirrored && byId.ContainsKey(name + mirrorSuffix) ? name + mirrorSuffix : name;
        }

        public static GameObject Choose(string id, int seed, bool mirrored) => PieceFor(Pick(id, seed, mirrored));

        public static AbismoSet ChooseSet(string id, int seed, bool mirrored) => SetFor(Pick(id, seed, mirrored));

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

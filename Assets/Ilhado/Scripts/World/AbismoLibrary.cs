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

        public static bool Reversed(string part, bool mirrored) => part.EndsWith(mirrored ? ".letraN" : ".letraE", System.StringComparison.Ordinal);

        public static bool HasTwin(string id) => id == "vila" || id.StartsWith("vila_") || id.StartsWith("casa_") || byId.ContainsKey(id + mirrorSuffix);

        public static string PathFor(Biome biome) => biome == Biome.Cavern ? resourcePath : biome == Biome.Tundra ? "PecasTundra" : biome == Biome.Desert ? "PecasDeserto" : "PecasIlha";

        public static string FolderFor(Biome biome) => biome == Biome.Cavern ? "ABISMO" : biome == Biome.Tundra ? "TUNDRA" : biome == Biome.Desert ? "DESERTO" : "ILHA";

        static readonly Dictionary<string, GameObject> byId = new Dictionary<string, GameObject>();
        static readonly Dictionary<string, AbismoSet> sets = new Dictionary<string, AbismoSet>();
        static AbismoLibrary cached;
        static bool searched;
        static bool indexed;
        static AbismoLibrary sea;
        public const string seaPath = "PecasMar";
        public const string seaFolder = "MAR";
        static Biome shelf = Biome.Cavern;
        static readonly List<GameObject> loose = new List<GameObject>();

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
                    cached = Resources.Load<AbismoLibrary>(PathFor(shelf));
                }
                return cached;
            }
        }

        public static IEnumerator<LoadPause> Prepare(Biome biome, int worldGeneration)
        {
            if (sea != null) indexed = false;
            sea = null;
            bool wanted = biome == Biome.Cavern || PieceCatalog.Open(biome, worldGeneration);
            if (biome != shelf || !wanted && cached != null)
            {
                bool full = cached != null && cached.pieces.Length > 0;
                shelf = biome;
                cached = null;
                searched = false;
                indexed = false;
                byId.Clear();
                sets.Clear();
                if (full && Application.isPlaying) yield return LoadPause.Wait(Resources.UnloadUnusedAssets());
            }
            if (!wanted) yield break;
            if (!indexed && cached == null && !searched)
            {
                yield return LoadPause.Run(LoadAssets.Urgent<AbismoLibrary>(PathFor(biome), loaded => cached = loaded));
                searched = true;
            }
            Index();
        }

        public static IEnumerator<LoadPause> PrepareSea(bool gradual)
        {
            if (gradual) yield return LoadPause.Run(LoadAssets.Urgent<AbismoLibrary>(seaPath, loaded => sea = loaded));
            else sea = Resources.Load<AbismoLibrary>(seaPath);
            if (sea == null) yield break;
            if (cached == null)
            {
                cached = sea;
                searched = true;
            }
            indexed = false;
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
                Keep(piece);
            }
            for (int i = 0; sea != null && sea != library && i < sea.pieces.Length; i++) if (sea.pieces[i] != null) Keep(sea.pieces[i]);
            for (int i = 0; i < loose.Count; i++) Keep(loose[i]);
        }

        static void Keep(GameObject piece)
        {
            var set = piece.GetComponent<AbismoSet>();
            set.label = piece.name;
            set.Ground();
            byId[piece.name] = piece;
            sets[piece.name] = set;
        }

        public static void Add(IReadOnlyList<GameObject> extra)
        {
            loose.RemoveAll(piece => piece == null);
            for (int i = 0; i < extra.Count; i++) loose.RemoveAll(piece => piece.name == extra[i].name);
            loose.AddRange(extra);
            if (indexed) for (int i = 0; i < extra.Count; i++) Keep(extra[i]);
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
            loose.Clear();
            shelf = Biome.Cavern;
        }
    }
}

using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public class CosmeticLibrary : ScriptableObject
    {
        public const string resourcePath = "Cosmeticos";

        static CosmeticLibrary cached;
        static bool searched;
        static int[] ready = new int[Cosmetics.slotCount];
        static float[] backTops = new float[0];

        public Mesh[] hats = new Mesh[0];
        public Mesh[] backs = new Mesh[0];
        public Mesh[] waists = new Mesh[0];
        public GameObject[] effects = new GameObject[0];
        public Mesh[] chests = new Mesh[0];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            cached = null;
            searched = false;
            ready = new int[Cosmetics.slotCount];
            backTops = new float[0];
        }

        public static CosmeticLibrary instance
        {
            get
            {
                if (!searched)
                {
                    searched = true;
                    cached = Resources.Load<CosmeticLibrary>(resourcePath);
                    if (cached != null) cached.Survey();
                }
                return cached;
            }
        }

        public static bool Has(CosmeticSlot slot, int variant) => variant > 0 && (ready[(int)slot] & 1 << variant) != 0;

        public static float BackTop(int variant) => variant < backTops.Length ? backTops[variant] : 0f;

        Mesh[] Pieces(CosmeticSlot slot) => slot == CosmeticSlot.Hat ? hats : slot == CosmeticSlot.Back ? backs : slot == CosmeticSlot.Chest ? chests : waists;

        public Mesh Piece(CosmeticSlot slot, int variant) => Pieces(slot)[variant];

        public GameObject Effect(int variant) => variant > 0 && variant < effects.Length ? effects[variant] : null;

        void Survey()
        {
            var found = new int[Cosmetics.slotCount];
            foreach (CosmeticSlot slot in Cosmetics.rigid)
            {
                Mesh[] pieces = Pieces(slot);
                for (int i = 1; i < pieces.Length; i++) if (pieces[i] != null) found[(int)slot] |= 1 << i;
            }
            var tops = new float[backs.Length];
            for (int i = 1; i < tops.Length; i++) if (backs[i] != null) tops[i] = Mathf.Clamp(backs[i].bounds.max.y, 1.3f, 1.55f);
            backTops = tops;
            ready = found;
        }
    }
}

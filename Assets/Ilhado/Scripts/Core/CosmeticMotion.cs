using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public enum CosmeticSway : byte
    {
        None,
        Tail,
        Cape,
        Plush,
        Wings
    }

    [NoAutoStaticsCleanup]
    public static class CosmeticMotion
    {
        static readonly CosmeticSway[] backs = { CosmeticSway.None, CosmeticSway.None, CosmeticSway.Wings, CosmeticSway.Wings, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Cape, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Wings, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Wings, CosmeticSway.None, CosmeticSway.None };
        static readonly CosmeticSway[] waists = { CosmeticSway.None, CosmeticSway.Tail, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Tail, CosmeticSway.Tail, CosmeticSway.None, CosmeticSway.Cape, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.Plush };

        static T At<T>(T[] table, int variant) => variant < table.Length ? table[variant] : default;

        public static CosmeticSway Of(CosmeticSlot slot, int variant)
        {
            switch (slot)
            {
                case CosmeticSlot.Back: return At(backs, variant);
                case CosmeticSlot.Waist: return At(waists, variant);
                case CosmeticSlot.Chest: return At(CosmeticChests.kinds, variant);
                default: return CosmeticSway.None;
            }
        }

        public static float Amount(CosmeticSlot slot, int variant)
        {
            switch (slot)
            {
                case CosmeticSlot.Back: return At(CosmeticBacks.sways, variant);
                case CosmeticSlot.Waist: return At(CosmeticWaists.sways, variant);
                case CosmeticSlot.Chest: return At(CosmeticChests.sways, variant);
                default: return 0f;
            }
        }

        public static Vector3 Pivot(CosmeticSlot slot, int variant)
        {
            switch (slot)
            {
                case CosmeticSlot.Back: return At(CosmeticBacks.pivots, variant);
                case CosmeticSlot.Waist: return At(CosmeticWaists.pivots, variant);
                case CosmeticSlot.Chest: return At(CosmeticChests.pivots, variant);
                default: return Vector3.zero;
            }
        }
    }
}

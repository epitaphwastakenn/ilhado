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
        static readonly CosmeticSway[] backs = { CosmeticSway.None, CosmeticSway.None, CosmeticSway.Wings, CosmeticSway.Wings, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Cape, CosmeticSway.None };
        static readonly CosmeticSway[] waists = { CosmeticSway.None, CosmeticSway.Tail, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.None, CosmeticSway.None, CosmeticSway.Plush, CosmeticSway.Plush, CosmeticSway.None, CosmeticSway.None };

        public static CosmeticSway Of(CosmeticSlot slot, int variant) => slot == CosmeticSlot.Back ? backs[variant] : slot == CosmeticSlot.Waist ? waists[variant] : CosmeticSway.None;

        public static float Amount(CosmeticSlot slot, int variant) => slot == CosmeticSlot.Back ? CosmeticBacks.sways[variant] : slot == CosmeticSlot.Waist ? CosmeticWaists.sways[variant] : 0f;

        public static Vector3 Pivot(CosmeticSlot slot, int variant) => slot == CosmeticSlot.Back ? CosmeticBacks.pivots[variant] : slot == CosmeticSlot.Waist ? CosmeticWaists.pivots[variant] : Vector3.zero;
    }
}

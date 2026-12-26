using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class CosmeticTints
    {
        const float paleFrom = 0.78f;
        const float darkBelow = 0.24f;

        static readonly Dictionary<int, Color32> originals = Gather();

        static Dictionary<int, Color32> Gather()
        {
            var all = new Dictionary<int, Color32>();
            foreach ((CosmeticSlot slot, int variant, Color32 color)[] list in new[] { CosmeticTintsTRAJEPECAS.list, CosmeticTintsCAMISAS.list, CosmeticTintsJAQUETAS.list, CosmeticTintsCALCAS.list })
            {
                foreach ((CosmeticSlot slot, int variant, Color32 color) in list) all[Key(slot, variant)] = color;
            }
            return all;
        }

        static int Key(CosmeticSlot slot, int variant) => (int)slot << 8 | variant;

        public static bool Has(CosmeticSlot slot, int variant) => originals.ContainsKey(Key(slot, variant));

        public static Color Original(CosmeticSlot slot, int variant) => originals.TryGetValue(Key(slot, variant), out Color32 color) ? color : (Color32)Color.HSVToRGB(Mathf.Repeat(variant * 0.381966f + (int)slot * 0.23f, 1f), 0.45f, 0.72f);

        public static Color ColorOf(in CharacterProfile profile, CosmeticSlot slot) => CharacterTraits.Of(Cosmetics.ColorOf(slot)).ColorAt(profile[Cosmetics.ColorOf(slot)], Original(slot, profile[Cosmetics.TraitOf(slot)]));

        static bool IsAdaptive(CosmeticSlot slot, int variant)
        {
            const int lastTop = 8;
            const int lastJacket = 5;
            const int lastPants = 10;
            const int lastShoes = 9;
            return variant <= (slot == CosmeticSlot.Top ? lastTop : slot == CosmeticSlot.Jacket ? lastJacket : slot == CosmeticSlot.Pants ? lastPants : lastShoes);
        }

        public static Color32 Trim(CosmeticSlot slot, int variant, Color color)
        {
            if (!IsAdaptive(slot, variant)) return CharacterLook.Tint(color, 0.24f);
            float light = color.grayscale;
            if (light > paleFrom) return (Color32)Color.Lerp(color, new Color(0.62f, 0.67f, 0.78f), 0.32f);
            return CharacterLook.Tint(color, light < darkBelow ? 0.2f : 0.26f);
        }

        public static Color32 Dark(CosmeticSlot slot, int variant, Color color)
        {
            if (!IsAdaptive(slot, variant)) return CharacterLook.Shade(color, 0.62f);
            float light = color.grayscale;
            if (light > paleFrom) return (Color32)Color.Lerp(CharacterLook.Shade(color, 0.72f), new Color(0.5f, 0.54f, 0.66f), 0.3f);
            return CharacterLook.Shade(color, light < darkBelow ? 0.52f : 0.66f);
        }
    }
}

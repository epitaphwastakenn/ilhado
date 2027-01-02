using UnityEngine;

namespace Ilhado
{
    public enum MealEffect : byte
    {
        None,
        Vigor,
        Warmth,
        Fresh,
        Mending,
        Swift,
        Hearty
    }

    public static class Meals
    {
        public const string burntId = "prato_queimado";
        public const float swiftPercent = 10f;
        public const float heartyPercent = 50f;
        public const float comfortPercent = 25f;
        public const float vigorRegen = 1.7f;
        public const float mendingPerSecond = 0.6f;

        public static string NameOf(MealEffect effect)
        {
            switch (effect)
            {
                case MealEffect.Vigor: return "Fôlego";
                case MealEffect.Warmth: return "Quentinho";
                case MealEffect.Fresh: return "Refrescado";
                case MealEffect.Mending: return "Revigorado";
                case MealEffect.Swift: return "Pé Leve";
                case MealEffect.Hearty: return "Barriga Cheia";
                default: return "";
            }
        }

        public static string Explain(MealEffect effect)
        {
            switch (effect)
            {
                case MealEffect.Vigor: return "estamina volta bem mais rápido";
                case MealEffect.Warmth: return "o frio não dá mais fome";
                case MealEffect.Fresh: return "o calor não dá mais sede";
                case MealEffect.Mending: return "a vida volta devagar";
                case MealEffect.Swift: return "anda 10% mais rápido";
                case MealEffect.Hearty: return "a fome demora o dobro";
                default: return "";
            }
        }

        public static Color ColorOf(MealEffect effect)
        {
            switch (effect)
            {
                case MealEffect.Vigor: return new Color(0.98f, 0.82f, 0.3f);
                case MealEffect.Warmth: return new Color(1f, 0.55f, 0.25f);
                case MealEffect.Fresh: return new Color(0.4f, 0.82f, 0.98f);
                case MealEffect.Mending: return new Color(0.95f, 0.42f, 0.5f);
                case MealEffect.Swift: return new Color(0.6f, 0.92f, 0.45f);
                default: return new Color(0.9f, 0.7f, 0.46f);
            }
        }

        static readonly System.Collections.Generic.HashSet<string> crunchy = new System.Collections.Generic.HashSet<string> { "pao", "pao_na_chapa", "torrada_geleia", "sanduiche", "hamburguer", "batata_frita", "pipoca", "biscoito", "salada", "churrasco", "caranguejada", "caramelo_cristal", "cocada", "maca", "cenoura", "alface", burntId };

        public static SfxId BiteOf(ItemDefinition item) => crunchy.Contains(item.id) || item.id.StartsWith("pizza") ? SfxId.BiteCrunch : item.mealEffect != MealEffect.None ? SfxId.BiteSoft : SfxId.Eat;

        public static bool Shares(ItemDefinition item) => item != null && item.portions > 1;

        public static int Left(ItemDefinition item, ItemStack stack) => Shares(item) ? Mathf.Clamp(item.portions - stack.data, 1, item.portions) : 1;

        public static float Left01(ItemDefinition item, ItemStack stack) => Shares(item) ? Left(item, stack) / (float)item.portions : 1f;

        public static string Tag(ItemDefinition item, ItemStack stack) => Shares(item) ? " (" + Left(item, stack) + " de " + item.portions + ")" : "";

        public static Mesh MeshOf(ItemDefinition item, ItemStack stack)
        {
            int eaten = Shares(item) ? item.portions - Left(item, stack) : 0;
            if (eaten <= 0 || item.portionMeshes == null || eaten > item.portionMeshes.Length) return item != null ? item.mesh : null;
            return item.portionMeshes[eaten - 1];
        }
    }
}

using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    public static partial class CharacterLook
    {
        public const int armorSteel = 12;
        public const int armorSteelDark = 13;
        public const int nadirRock = 14;
        public const int nadirRockLight = 15;
        public const int nadirCyan = 61;
        public const int nadirViolet = 62;
        public const int nadirCore = 63;

        static readonly int[] armorSlots = { armorSteel, armorSteelDark, nadirRock, nadirRockLight, nadirCyan, nadirViolet, nadirCore };

        static readonly Color32[] armorColors =
        {
            new Color32(126, 133, 147, 255),
            new Color32(84, 91, 106, 255),
            new Color32(60, 56, 74, 255),
            new Color32(112, 106, 136, 255),
            new Color32(46, 190, 255, 255),
            new Color32(104, 48, 255, 255),
            new Color32(206, 250, 255, 255)
        };

        static readonly int[] litSlots = { nadirCyan, nadirViolet, nadirCore, arcaneLume, arcaneLumeDeep, mineLamp };

        [NoAutoStaticsCleanup] static Texture2D litMap;

        public static Texture2D LitMap()
        {
            if (litMap != null) return litMap;
            const int cell = paletteSize / size;
            int width = atlasWidth / cell;
            int height = atlasHeight / cell;
            var colors = new Color32[slotCount];
            FillFixed(colors);
            var pixels = new Color32[width * height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color32(0, 0, 0, 255);
            foreach (int slot in litSlots) pixels[(paletteY / cell + slot / size) * width + paletteX / cell + slot % size] = colors[slot];
            litMap = new Texture2D(width, height, TextureFormat.RGBA32, false) { name = "RoupaAcesa", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            litMap.SetPixels32(pixels);
            litMap.Apply(false, true);
            return litMap;
        }
    }
}

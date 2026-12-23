using UnityEngine;

namespace Ilhado
{
    public enum GunTrait
    {
        Rise,
        Sway,
        Hip,
        Aimed,
        AimTime,
        Noise,
        Flash,
        Range
    }

    public static class AttachmentStats
    {
        public const int count = 8;

        static readonly string[] names = { "Coice para cima", "Puxão para os lados", "Espalha sem mirar", "Espalha mirando", "Tempo para mirar", "Barulho", "Clarão do tiro", "Alcance" };

        public static string NameOf(GunTrait trait) => names[(int)trait];

        public static bool MoreIsBetter(GunTrait trait) => trait == GunTrait.Range;

        public static float Read(WeaponDefinition weapon, GunTrait trait)
        {
            switch (trait)
            {
                case GunTrait.Rise: return Mean(weapon.recoilPattern, true);
                case GunTrait.Sway: return Mean(weapon.recoilPattern, false) + weapon.recoilJitter;
                case GunTrait.Hip: return weapon.hipSpread + weapon.moveSpread * 0.3f;
                case GunTrait.Aimed: return weapon.adsSpread;
                case GunTrait.AimTime: return weapon.adsTime;
                case GunTrait.Noise: return weapon.noise;
                case GunTrait.Flash: return weapon.flashScale;
                default: return weapon.falloffEnd;
            }
        }

        public static float Change(WeaponDefinition plain, WeaponDefinition fitted, GunTrait trait)
        {
            float before = Read(plain, trait);
            return before > 0.0001f ? Read(fitted, trait) / before - 1f : 0f;
        }

        static float Mean(Vector2[] pattern, bool vertical)
        {
            if (pattern == null || pattern.Length == 0) return 0f;
            float total = 0f;
            for (int i = 0; i < pattern.Length; i++) total += vertical ? pattern[i].y : Mathf.Abs(pattern[i].x);
            return total / pattern.Length;
        }
    }
}

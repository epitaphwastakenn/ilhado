namespace Ilhado
{
    public static partial class CharacterCatalog
    {
        const float behind = 180f;
        static readonly int[] waistsBehind = { 1, 3, 6, 7, 8, 9 };

        public static bool TrySlot(Trait trait, out CosmeticSlot slot)
        {
            slot = CosmeticSlot.Outfit;
            if (trait >= Trait.HatEffect && trait <= Trait.WaistEffect) slot = CosmeticSlot.Hat + (trait - Trait.HatEffect);
            else if (trait >= Trait.CosmeticOutfit && trait <= Trait.CosmeticWaist) slot = (CosmeticSlot)(trait - Trait.CosmeticOutfit);
            else return false;
            return true;
        }

        static void Bare(ref CharacterProfile profile)
        {
            for (Trait trait = Trait.CosmeticOutfit; trait <= Trait.CosmeticsOff; trait++) profile[trait] = 0;
        }

        static void ClearCosmetics(CatalogTab tab, ref CharacterProfile profile)
        {
            int hair = Cosmetics.Worn(profile, CosmeticSlot.Hair);
            Bare(ref profile);
            if (tab.isCosmetic && tab.main != Trait.CosmeticHair && tab.main != Trait.CosmeticOutfit) profile[Trait.CosmeticHair] = (byte)hair;
        }

        public static CharacterProfile Plain(CharacterProfile profile)
        {
            Bare(ref profile);
            return profile;
        }

        public static CharacterProfile Showcase(CharacterProfile profile)
        {
            if (Cosmetics.Any(profile)) return profile;
            profile[Trait.CosmeticsOff] = 0;
            profile[Trait.CosmeticHat] = 1;
            profile[Trait.CosmeticBack] = 1;
            return profile;
        }

        public static CharacterProfile KeepCosmetics(CharacterProfile from, CharacterProfile to)
        {
            for (Trait trait = Trait.CosmeticOutfit; trait <= Trait.CosmeticsOff; trait++) to[trait] = from[trait];
            return to;
        }

        public static PortraitFrame ThumbFor(CatalogTab tab, int option)
        {
            PortraitFrame frame = tab.thumb;
            if (tab.main == Trait.CosmeticWaist && System.Array.IndexOf(waistsBehind, option) >= 0) frame.yaw += behind;
            return frame;
        }

        public static CharacterProfile OnStage(CatalogTab tab, CharacterProfile profile)
        {
            if (tab.isCosmetic || !Cosmetics.Any(profile)) return profile;
            bool head = tab.main == Trait.Hair || tab.main == Trait.Streaks || tab.main == Trait.FaceGear || System.Array.IndexOf(tab.hidden, Trait.Hair) >= 0;
            if (head) profile = Without(Without(profile, CosmeticSlot.Hat), CosmeticSlot.Hair);
            if (tab.bare) profile = Without(Without(Without(profile, CosmeticSlot.Outfit), CosmeticSlot.Back), CosmeticSlot.Waist);
            return profile;
        }

        static CharacterProfile Without(CharacterProfile profile, CosmeticSlot slot) => Cosmetics.Worn(profile, slot) > 0 ? Cosmetics.Switched(profile, slot, false) : profile;

        static CatalogTab Special(string title, CosmeticSlot slot, PortraitFrame thumb, PortraitFrame focus)
        {
            CatalogTab tab = Tab(title, Cosmetics.TraitOf(slot), thumb, focus);
            tab.isCosmetic = true;
            if (Cosmetics.HasEffect(slot)) tab.extra = Cosmetics.EffectOf(slot);
            return tab;
        }

        static CatalogSection CosmeticSection()
        {
            CatalogTab outfits = Special("Trajes", CosmeticSlot.Outfit, Shot(22f, 0.985f, 2.12f), wholeBody);
            outfits.tall = true;
            return new CatalogSection
            {
                title = "Cosméticos",
                icon = Shot(24f, 1.5f, 1.15f),
                isCosmetic = true,
                tabs = new[]
                {
                    outfits,
                    Special("Cabelos", CosmeticSlot.Hair, Shot(26f, 1.64f, 1.16f), Shot(26f, 1.6f, 1.36f)),
                    Special("Chapéus", CosmeticSlot.Hat, Shot(24f, 1.77f, 1.14f), Shot(24f, 1.7f, 1.4f)),
                    Special("Costas", CosmeticSlot.Back, Shot(behind + 26f, 1.18f, 1.5f), Shot(behind + 26f, 1.08f, 2f)),
                    Special("Cintura", CosmeticSlot.Waist, Shot(34f, 0.92f, 0.98f), Shot(34f, 0.95f, 1.6f))
                }
            };
        }
    }
}

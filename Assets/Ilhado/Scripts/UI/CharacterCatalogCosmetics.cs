namespace Ilhado
{
    public static partial class CharacterCatalog
    {
        const float behind = 180f;
        static readonly int[] waistsBehind = { 1, 3, 6, 7, 8, 9 };

        public static bool TrySlot(Trait trait, out CosmeticSlot slot)
        {
            slot = CosmeticSlot.Top;
            if (trait >= Trait.HatEffect && trait <= Trait.WaistEffect) slot = CosmeticSlot.Hat + (trait - Trait.HatEffect);
            else if (trait >= Trait.CosmeticTop && trait <= Trait.CosmeticWaist) slot = (CosmeticSlot)(trait - Trait.CosmeticTop);
            else if (trait >= Trait.CosmeticJacket && trait <= Trait.CosmeticShoes) slot = CosmeticSlot.Jacket + (trait - Trait.CosmeticJacket);
            else if (trait == Trait.CosmeticChest || trait == Trait.ChestEffect) slot = CosmeticSlot.Chest;
            else if (trait == Trait.TopColor) slot = CosmeticSlot.Top;
            else if (trait >= Trait.JacketColor && trait <= Trait.ShoesColor) slot = CosmeticSlot.Jacket + (trait - Trait.JacketColor);
            else return false;
            return true;
        }

        public static bool IsClothColor(Trait trait) => trait >= Trait.TopColor && trait <= Trait.ShoesColor;

        static void Bare(ref CharacterProfile profile)
        {
            for (Trait trait = Trait.CosmeticTop; trait <= Trait.ChestEffect; trait++) profile[trait] = 0;
        }

        static void ClearCosmetics(CatalogTab tab, ref CharacterProfile profile)
        {
            byte dye = tab.isCosmetic && tab.colors.Length > 0 ? profile[tab.colors[0]] : (byte)0;
            Bare(ref profile);
            if (dye > 0) profile[tab.colors[0]] = dye;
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
            for (Trait trait = Trait.CosmeticTop; trait <= Trait.ChestEffect; trait++) to[trait] = from[trait];
            return to;
        }

        static bool IsBehind(int waist)
        {
            const int firstNew = 11;
            if (waist < firstNew) return System.Array.IndexOf(waistsBehind, waist) >= 0;
            return CosmeticLibrary.instance != null && CosmeticLibrary.Has(CosmeticSlot.Waist, waist) && CosmeticLibrary.instance.Piece(CosmeticSlot.Waist, waist).bounds.center.z < -0.06f;
        }

        public static PortraitFrame ThumbFor(CatalogTab tab, int option)
        {
            PortraitFrame frame = tab.thumb;
            if (tab.main == Trait.CosmeticWaist && IsBehind(option)) frame.yaw += behind;
            if (tab.main == Trait.Hair && option >= CharacterTraits.plainHairs) frame = Shot(26f, 1.64f, 1.16f);
            return frame;
        }

        public static CharacterProfile OnStage(CatalogTab tab, CharacterProfile profile)
        {
            if (tab.isCosmetic || !Cosmetics.Any(profile)) return profile;
            bool head = tab.main == Trait.Hair || tab.main == Trait.Streaks || tab.main == Trait.FaceGear || System.Array.IndexOf(tab.hidden, Trait.Hair) >= 0;
            if (head) profile = Without(profile, CosmeticSlot.Hat);
            for (int i = 0; tab.bare && i < Cosmetics.shown.Length; i++) if (Cosmetics.shown[i] != CosmeticSlot.Hat) profile = Without(profile, Cosmetics.shown[i]);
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

        static CatalogTab Cloth(string title, CosmeticSlot slot, PortraitFrame thumb, PortraitFrame focus)
        {
            CatalogTab tab = Special(title, slot, thumb, focus);
            tab.colors = new[] { Cosmetics.ColorOf(slot) };
            return tab;
        }

        static CatalogSection CosmeticSection()
        {
            CatalogTab pants = Cloth("Calças", CosmeticSlot.Pants, Shot(24f, 0.52f, 1.16f), Shot(24f, 0.6f, 1.5f));
            CatalogTab shoes = Cloth("Calçados", CosmeticSlot.Shoes, Shot(38f, 0.13f, 0.52f, 0f, 14f), Shot(34f, 0.24f, 0.85f, 0f, 8f));
            shoes.shortLegs = true;
            return new CatalogSection
            {
                title = "Cosméticos",
                icon = Shot(24f, 1.5f, 1.15f),
                isCosmetic = true,
                tabs = new[]
                {
                    Cloth("Camisas", CosmeticSlot.Top, Shot(22f, 1.08f, 0.98f), Shot(22f, 1.1f, 1.4f)),
                    Cloth("Jaquetas", CosmeticSlot.Jacket, Shot(22f, 1.02f, 1.12f), Shot(22f, 1.05f, 1.5f)),
                    pants,
                    shoes,
                    Special("Chapéus", CosmeticSlot.Hat, Shot(24f, 1.77f, 1.14f), Shot(24f, 1.7f, 1.4f)),
                    Special("Peito", CosmeticSlot.Chest, Shot(16f, 1.17f, 0.74f), Shot(16f, 1.18f, 1.1f)),
                    Special("Costas", CosmeticSlot.Back, Shot(behind + 26f, 1.18f, 1.5f), Shot(behind + 26f, 1.08f, 2f)),
                    Special("Cintura", CosmeticSlot.Waist, Shot(34f, 0.92f, 0.98f), Shot(34f, 0.95f, 1.6f))
                }
            };
        }

        public static CharacterProfile Combine(CharacterProfile profile, System.Random random)
        {
            byte[] calm = { 2, 3, 4, 14, 19, 20, 21 };
            byte accent = (byte)random.Next(1, CharacterTraits.CountOf(Trait.TopColor));
            byte Dye() => random.NextDouble() < 0.5 ? (byte)0 : random.NextDouble() < 0.45 ? accent : calm[random.Next(calm.Length)];
            foreach (CosmeticSlot slot in Cosmetics.shown)
            {
                if (!Cosmetics.IsCloth(slot)) continue;
                bool worn = slot != CosmeticSlot.Jacket || random.NextDouble() < 0.6;
                profile[Cosmetics.TraitOf(slot)] = worn ? (byte)random.Next(1, CharacterTraits.CountOf(Cosmetics.TraitOf(slot))) : (byte)0;
                profile[Cosmetics.ColorOf(slot)] = worn ? Dye() : (byte)0;
                profile = Cosmetics.Switched(profile, slot, true);
            }
            return profile;
        }
    }
}

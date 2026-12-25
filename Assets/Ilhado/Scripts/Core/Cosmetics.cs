namespace Ilhado
{
    public enum CosmeticSlot : byte
    {
        Outfit,
        Hair,
        Hat,
        Back,
        Waist
    }

    public static class Cosmetics
    {
        public const int slotCount = 5;

        public static Trait TraitOf(CosmeticSlot slot) => (Trait)((int)Trait.CosmeticOutfit + (int)slot);

        public static bool HasEffect(CosmeticSlot slot) => slot >= CosmeticSlot.Hat;

        public static Trait EffectOf(CosmeticSlot slot) => (Trait)((int)Trait.HatEffect + (int)slot - (int)CosmeticSlot.Hat);

        public static bool IsOff(in CharacterProfile profile, CosmeticSlot slot) => (profile[Trait.CosmeticsOff] & 1 << (int)slot) != 0;

        public static bool Any(in CharacterProfile profile)
        {
            for (CosmeticSlot slot = CosmeticSlot.Outfit; slot <= CosmeticSlot.Waist; slot++) if (Worn(profile, slot) > 0) return true;
            return false;
        }

        public static int Worn(in CharacterProfile profile, CosmeticSlot slot) => IsOff(profile, slot) ? 0 : profile[TraitOf(slot)];

        public static int WornEffect(in CharacterProfile profile, CosmeticSlot slot) => HasEffect(slot) && Worn(profile, slot) > 0 ? profile[EffectOf(slot)] : 0;

        public static CharacterProfile Switched(CharacterProfile profile, CosmeticSlot slot, bool on)
        {
            int bit = 1 << (int)slot;
            int mask = profile[Trait.CosmeticsOff];
            profile[Trait.CosmeticsOff] = (byte)(on ? mask & ~bit : mask | bit);
            return profile;
        }

        public static void AddOptions(TraitOptions[] list)
        {
            list[(int)Trait.CosmeticOutfit] = new TraitOptions("Traje", CosmeticOutfits.names);
            list[(int)Trait.CosmeticHair] = new TraitOptions("Cabelo especial", CosmeticHairs.names);
            list[(int)Trait.CosmeticHat] = new TraitOptions("Chapéu", CosmeticHats.names);
            list[(int)Trait.CosmeticBack] = new TraitOptions("Costas", CosmeticBacks.names);
            list[(int)Trait.CosmeticWaist] = new TraitOptions("Cintura", CosmeticWaists.names);
            list[(int)Trait.HatEffect] = new TraitOptions("Efeito", CosmeticEffects.names);
            list[(int)Trait.BackEffect] = new TraitOptions("Efeito", CosmeticEffects.names);
            list[(int)Trait.WaistEffect] = new TraitOptions("Efeito", CosmeticEffects.names);
            list[(int)Trait.CosmeticsOff] = new TraitOptions("Desligados", new string[1 << slotCount]);
        }
    }
}

using Unity.Scripting.LifecycleManagement;

namespace Ilhado
{
    public enum CosmeticSlot : byte
    {
        Top,
        Hair,
        Hat,
        Back,
        Waist,
        Jacket,
        Pants,
        Shoes,
        Chest
    }

    [NoAutoStaticsCleanup]
    public static class Cosmetics
    {
        public const int slotCount = 9;
        const int switchCount = 8;
        const int chestSwitch = 1;

        public static readonly CosmeticSlot[] shown = { CosmeticSlot.Top, CosmeticSlot.Jacket, CosmeticSlot.Pants, CosmeticSlot.Shoes, CosmeticSlot.Hat, CosmeticSlot.Chest, CosmeticSlot.Back, CosmeticSlot.Waist };
        public static readonly CosmeticSlot[] rigid = { CosmeticSlot.Hat, CosmeticSlot.Back, CosmeticSlot.Waist, CosmeticSlot.Chest };

        public static int RigidIndex(CosmeticSlot slot) => slot == CosmeticSlot.Chest ? rigid.Length - 1 : slot - CosmeticSlot.Hat;

        public static Trait TraitOf(CosmeticSlot slot)
        {
            if (slot == CosmeticSlot.Chest) return Trait.CosmeticChest;
            return slot <= CosmeticSlot.Waist ? (Trait)((int)Trait.CosmeticTop + (int)slot) : (Trait)((int)Trait.CosmeticJacket + (int)slot - (int)CosmeticSlot.Jacket);
        }

        public static bool IsCloth(CosmeticSlot slot) => slot == CosmeticSlot.Top || slot >= CosmeticSlot.Jacket && slot <= CosmeticSlot.Shoes;

        public static Trait ColorOf(CosmeticSlot slot) => slot == CosmeticSlot.Top ? Trait.TopColor : (Trait)((int)Trait.JacketColor + (int)slot - (int)CosmeticSlot.Jacket);

        public static bool HasEffect(CosmeticSlot slot) => slot >= CosmeticSlot.Hat && slot <= CosmeticSlot.Waist || slot == CosmeticSlot.Chest;

        public static Trait EffectOf(CosmeticSlot slot) => slot == CosmeticSlot.Chest ? Trait.ChestEffect : (Trait)((int)Trait.HatEffect + (int)slot - (int)CosmeticSlot.Hat);

        static int Switch(CosmeticSlot slot) => 1 << (slot == CosmeticSlot.Chest ? chestSwitch : (int)slot);

        public static bool IsOff(in CharacterProfile profile, CosmeticSlot slot) => (profile[Trait.CosmeticsOff] & Switch(slot)) != 0;

        public static bool Any(in CharacterProfile profile)
        {
            for (int i = 0; i < shown.Length; i++) if (Worn(profile, shown[i]) > 0) return true;
            return false;
        }

        public static int Worn(in CharacterProfile profile, CosmeticSlot slot) => IsOff(profile, slot) ? 0 : profile[TraitOf(slot)];

        public static int WornEffect(in CharacterProfile profile, CosmeticSlot slot) => HasEffect(slot) && Worn(profile, slot) > 0 ? profile[EffectOf(slot)] : 0;

        public static CharacterProfile Switched(CharacterProfile profile, CosmeticSlot slot, bool on)
        {
            int bit = Switch(slot);
            int mask = profile[Trait.CosmeticsOff];
            profile[Trait.CosmeticsOff] = (byte)(on ? mask & ~bit : mask | bit);
            return profile;
        }

        public static void AddOptions(TraitOptions[] list)
        {
            list[(int)Trait.CosmeticTop] = new TraitOptions("Camisa", CosmeticTops.names);
            list[(int)Trait.CosmeticJacket] = new TraitOptions("Jaqueta", CosmeticJackets.names);
            list[(int)Trait.CosmeticPants] = new TraitOptions("Calça", CosmeticPants.names);
            list[(int)Trait.CosmeticShoes] = new TraitOptions("Calçado", CosmeticShoes.names);
            for (Trait color = Trait.TopColor; color <= Trait.ShoesColor; color++) list[(int)color] = CharacterTraits.ClothColors();
            list[(int)Trait.CosmeticHair] = new TraitOptions("Aposentado", new[] { "Nenhum" });
            list[(int)Trait.CosmeticHat] = new TraitOptions("Chapéu", CosmeticHats.names);
            list[(int)Trait.CosmeticBack] = new TraitOptions("Costas", CosmeticBacks.names);
            list[(int)Trait.CosmeticWaist] = new TraitOptions("Cintura", CosmeticWaists.names);
            list[(int)Trait.CosmeticChest] = new TraitOptions("Peito", CosmeticChests.names);
            list[(int)Trait.ChestEffect] = new TraitOptions("Efeito", CosmeticEffects.names);
            list[(int)Trait.HatEffect] = new TraitOptions("Efeito", CosmeticEffects.names);
            list[(int)Trait.BackEffect] = new TraitOptions("Efeito", CosmeticEffects.names);
            list[(int)Trait.WaistEffect] = new TraitOptions("Efeito", CosmeticEffects.names);
            list[(int)Trait.CosmeticsOff] = new TraitOptions("Desligados", new string[1 << switchCount]);
        }
    }
}

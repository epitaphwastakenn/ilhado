namespace Ilhado
{
    public static partial class CharacterGarments
    {
        public const int arcanistShirt = 22;
        public const int gunnerShirt = 23;
        public const int arcanistVest = 16;
        public const int gunnerVest = 17;
        public const int arcanistPants = 19;
        public const int gunnerPants = 20;
        public const float arcanistHem = 0.42f;

        public static bool Sweeps(in CharacterWear wear) => wear.shirt == arcanistShirt && wear.pants == kilt;

        public static bool CastGlows(in CharacterWear wear) => wear.shirt == arcanistShirt || wear.vest == arcanistVest || wear.pants == arcanistPants || wear.hat >= CharacterHeadgear.firstCastHat && wear.hat <= CharacterHeadgear.firstCastHat + 1;
    }

    public static partial class CharacterHeadgear
    {
        public const int firstCastHat = 22;
    }
}

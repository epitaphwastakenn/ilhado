namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        const float shieldTop = 1.8f;
        const float shieldedHair = 0.042f;

        HatFit hatFit;
        MaskFit maskFit;
        bool chinBar;
        int hairFirst;
        int hairLast;

        bool WearHeadgear(in CharacterWear wear)
        {
            hatFit = CharacterHeadgear.Hat(wear.hat);
            maskFit = CharacterHeadgear.Mask(wear.mask);
            chinBar = hatFit.closed && wear.mask != gasMask;
            hairFirst = 0;
            hairLast = 0;
            return hatFit.hair == HairFit.Flaps;
        }

        bool Fits(ref CharacterPartGroup group, ref int variant)
        {
            const int cigarette = 15;
            const int firstEarGear = 6;
            const int lastEarGear = 7;
            switch (group)
            {
                case CharacterPartGroup.Hair:
                case CharacterPartGroup.HairUnderHat:
                case CharacterPartGroup.HairUnderFlaps:
                case CharacterPartGroup.CosmeticHair:
                case CharacterPartGroup.CosmeticHairUnderHat:
                    return hatFit.hair != HairFit.Hidden && !maskFit.hood;
                case CharacterPartGroup.Ears:
                case CharacterPartGroup.EarsUnderHat:
                case CharacterPartGroup.Earrings:
                    return (hatFit.ears || hatFit.hair == HairFit.Loose) && !maskFit.hood;
                case CharacterPartGroup.Beard:
                    if (chinBar) group = CharacterPartGroup.BeardUnderCloth;
                    return true;
                case CharacterPartGroup.BeardUnderCloth:
                    return !maskFit.hood;
                case CharacterPartGroup.Mouth:
                    if (chinBar && variant == cigarette) variant = 0;
                    return true;
                case CharacterPartGroup.FaceGear:
                    bool byEar = variant >= firstEarGear && variant <= lastEarGear;
                    return !(maskFit.hood && byEar) && !maskFit.shield;
                default:
                    return true;
            }
        }

        static bool IsHair(CharacterPartGroup group) => group == CharacterPartGroup.Hair || group == CharacterPartGroup.HairUnderHat || group == CharacterPartGroup.HairUnderFlaps || group == CharacterPartGroup.CosmeticHair || group == CharacterPartGroup.CosmeticHairUnderHat;

        void AddHeadgearExtras(in CharacterWear wear)
        {
            if (wear.hat >= 0 && wear.mask != gasMask && !maskFit.shield) Add(CharacterPartGroup.Hat, CharacterHeadgear.extraPiece + wear.hat);
            if (!maskFit.shield) return;
            if (wear.hat < 0) Add(CharacterPartGroup.Mask, CharacterHeadgear.extraPiece + wear.mask);
            PressHair(hairFirst, hairLast, shieldedHair, wear.hat < 0 ? shieldTop : 0f);
        }
    }
}

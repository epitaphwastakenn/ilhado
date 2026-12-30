namespace Ilhado
{
    public static partial class CharacterHeadgear
    {
        static bool ExtraHat(int style, out HatFit fit)
        {
            const int knightHelm = 12;
            const int nadirHelm = 13;
            switch (style)
            {
                case knightHelm:
                case nadirHelm:
                    fit = new HatFit(HairFit.Hidden, false, true, true);
                    return true;
                case firstCastHat:
                    fit = new HatFit(HairFit.Hidden, false);
                    return true;
                default:
                    fit = default;
                    return false;
            }
        }

        public static bool OnFace(CharacterPartGroup group)
        {
            switch (group)
            {
                case CharacterPartGroup.EyeRight:
                case CharacterPartGroup.EyeLeft:
                case CharacterPartGroup.Brows:
                case CharacterPartGroup.Nose:
                case CharacterPartGroup.Mouth:
                case CharacterPartGroup.Beard:
                case CharacterPartGroup.BeardUnderCloth:
                case CharacterPartGroup.BeardUnderGas:
                case CharacterPartGroup.Glasses:
                case CharacterPartGroup.Mask:
                case CharacterPartGroup.Piercing:
                case CharacterPartGroup.Earrings:
                case CharacterPartGroup.FaceGear:
                    return true;
                default:
                    return false;
            }
        }
    }
}
